// Based on Sonarr's Components/Page/Page.tsx (GPL-3.0-or-later),
// modified for XDCCGetarr on 2026-12-19: no app store, update or connection modals.
import React, { useCallback, useState } from 'react';
import PageHeader from './Header/PageHeader';
import { MAIN_CONTENT_ID } from './PageContent';
import PageSidebar from './Sidebar/PageSidebar';
import styles from './Page.module.css';

interface PageProps {
  children: React.ReactNode;
}

const isSmallScreen = () => window.innerWidth <= 768;

function Page({ children }: PageProps) {
  const [isSidebarVisible, setIsSidebarVisible] = useState(!isSmallScreen());

  const handleSidebarToggle = useCallback(() => {
    setIsSidebarVisible((visible) => !visible);
  }, []);

  const handleItemPress = useCallback(() => {
    if (isSmallScreen()) {
      setIsSidebarVisible(false);
    }
  }, []);

  return (
    <div className={styles.page}>
      <a className={styles.skipLink} href={`#${MAIN_CONTENT_ID}`}>
        Skip to main content
      </a>

      <PageHeader onSidebarToggle={handleSidebarToggle} />

      <div className={styles.main}>
        <PageSidebar
          isVisible={isSidebarVisible}
          onItemPress={handleItemPress}
        />

        {children}
      </div>
    </div>
  );
}

export default Page;
