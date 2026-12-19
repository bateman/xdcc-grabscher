// Based on Sonarr's Components/Page/Sidebar/PageSidebar.tsx (GPL-3.0-or-later),
// modified for XDCCGetarr on 2026-12-19: XG's pages, no overlay mode, no messages.
import classNames from 'classnames';
import React, { Fragment } from 'react';
import { useLocation } from 'react-router-dom';
import { IconName } from 'Components/Icon';
import Scroller from 'Components/Scroller/Scroller';
import { icons } from 'Helpers/Props';
import PageSidebarItem from './PageSidebarItem';
import styles from './PageSidebar.module.css';

interface SidebarItem {
  iconName: IconName;
  title: string;
  to: string;
  children?: { title: string; to: string }[];
}

interface SidebarGroup {
  label?: string;
  items: SidebarItem[];
}

export const GROUPS: SidebarGroup[] = [
  {
    label: 'XDCC',
    items: [
      { iconName: icons.SEARCH, title: 'Search', to: '/' },
      { iconName: icons.NETWORK, title: 'Networks', to: '/networks' },
    ],
  },
  {
    label: 'Activity',
    items: [
      { iconName: icons.DOWNLOAD, title: 'Queue', to: '/activity/queue' },
      { iconName: icons.HISTORY, title: 'History', to: '/activity/history' },
    ],
  },
  {
    items: [
      {
        iconName: icons.SETTINGS,
        title: 'Settings',
        to: '/settings',
        children: [
          { title: 'General', to: '/settings/general' },
          { title: 'API Keys', to: '/settings/apikeys' },
        ],
      },
      {
        iconName: icons.SYSTEM,
        title: 'System',
        to: '/system/status',
        children: [
          { title: 'Status', to: '/system/status' },
          { title: 'Events', to: '/system/events' },
        ],
      },
    ],
  },
];

function activeParentOf(pathname: string) {
  for (const group of GROUPS) {
    for (const item of group.items) {
      if (item.children?.some((child) => child.to === pathname)) {
        return item.to;
      }

      if (item.to !== '/' && pathname.startsWith(item.to)) {
        return item.to;
      }
    }
  }

  return '/';
}

interface PageSidebarProps {
  isVisible: boolean;
  onItemPress: () => void;
}

function PageSidebar({ isVisible, onItemPress }: PageSidebarProps) {
  const { pathname } = useLocation();
  const activeParent = activeParentOf(pathname);

  return (
    <nav
      className={classNames(
        styles.sidebarContainer,
        !isVisible && styles.isCollapsed
      )}
      aria-label="Main navigation"
    >
      <Scroller className={styles.sidebar} scrollDirection="vertical">
        <div>
          {GROUPS.map((group, groupIndex) => (
            <Fragment key={`group-${groupIndex}`}>
              {!group.label && groupIndex > 0 ? (
                <div className={styles.divider} aria-hidden="true" />
              ) : null}

              {group.label ? (
                <span className={styles.groupLabel}>{group.label}</span>
              ) : null}

              {group.items.map((item) => {
                const hasActiveChild = !!item.children?.some(
                  (child) => child.to === pathname
                );

                return (
                  <PageSidebarItem
                    key={item.to}
                    iconName={item.iconName}
                    title={item.title}
                    to={item.to}
                    isActive={pathname === item.to && !hasActiveChild}
                    isActiveParent={activeParent === item.to}
                    isParentItem={!!item.children}
                    onPress={onItemPress}
                  >
                    {item.children && activeParent === item.to
                      ? item.children.map((child) => (
                          <PageSidebarItem
                            key={child.to}
                            title={child.title}
                            to={child.to}
                            isActive={pathname === child.to}
                            isChildItem={true}
                            onPress={onItemPress}
                          />
                        ))
                      : null}
                  </PageSidebarItem>
                );
              })}
            </Fragment>
          ))}
        </div>
      </Scroller>
    </nav>
  );
}

export default PageSidebar;
