// Based on Sonarr's Components/Table/Table.tsx (GPL-3.0-or-later),
// modified for XDCCGetarr on 2026-12-19: no table options modal, no select-all.
import classNames from 'classnames';
import React from 'react';
import Scroller from 'Components/Scroller/Scroller';
import { scrollDirections } from 'Helpers/Props';
import { SortDirection } from 'Helpers/Props/sortDirections';
import Column from './Column';
import TableHeader from './TableHeader';
import TableHeaderCell from './TableHeaderCell';
import styles from './Table.module.css';

interface TableProps {
  className?: string;
  horizontalScroll?: boolean;
  columns: Column[];
  sortKey?: string;
  sortDirection?: SortDirection;
  children?: React.ReactNode;
  onSortPress?: (name: string, sortDirection?: SortDirection) => void;
}

function Table({
  className = styles.table,
  horizontalScroll = true,
  columns,
  sortKey,
  sortDirection,
  children,
  onSortPress,
}: TableProps) {
  return (
    <Scroller
      className={classNames(
        styles.tableContainer,
        horizontalScroll && styles.horizontalScroll
      )}
      scrollDirection={
        horizontalScroll ? scrollDirections.HORIZONTAL : scrollDirections.NONE
      }
      autoFocus={false}
    >
      <table className={className}>
        <TableHeader>
          {columns.map((column) => {
            if (!column.isVisible) {
              return null;
            }

            return (
              <TableHeaderCell
                key={column.name}
                {...column}
                sortKey={sortKey}
                sortDirection={sortDirection}
                onSortPress={onSortPress}
              >
                {typeof column.label === 'function'
                  ? column.label()
                  : column.label}
              </TableHeaderCell>
            );
          })}
        </TableHeader>
        {children}
      </table>
    </Scroller>
  );
}

export default Table;
