import React from 'react';
import { useSystemStatus } from 'Api/hooks';
import FieldSet from 'Components/FieldSet';
import LoadingIndicator from 'Components/Loading/LoadingIndicator';
import PageContent from 'Components/Page/PageContent';
import PageContentBody from 'Components/Page/PageContentBody';
import styles from './StatusPage.module.css';

export function formatUptime(seconds: number) {
  const days = Math.floor(seconds / 86400);
  const hours = Math.floor((seconds % 86400) / 3600);
  const minutes = Math.floor((seconds % 3600) / 60);

  return days > 0 ? `${days}d ${hours}h ${minutes}m` : `${hours}h ${minutes}m`;
}

function StatusPage() {
  const { data, isLoading, error } = useSystemStatus();

  return (
    <PageContent title="Status">
      <PageContentBody>
        {isLoading ? <LoadingIndicator /> : null}
        {error ? <div>Could not load the status: {error.message}</div> : null}
        {data ? (
          <FieldSet legend="About">
            <dl className={styles.list}>
              <dt>Version</dt>
              <dd>{data.version}</dd>
              {data.runtime ? (
                <>
                  <dt>Runtime</dt>
                  <dd>{data.runtime}</dd>
                </>
              ) : null}
              <dt>Started</dt>
              <dd>{new Date(data.startTime).toLocaleString()}</dd>
              <dt>Uptime</dt>
              <dd>{formatUptime(data.uptimeSeconds)}</dd>
            </dl>
          </FieldSet>
        ) : null}
      </PageContentBody>
    </PageContent>
  );
}

export default StatusPage;
