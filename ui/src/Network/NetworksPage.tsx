import React from 'react';
import { useServers, useSetServerEnabled } from 'Api/hooks';
import { Server } from 'Api/types';
import Icon from 'Components/Icon';
import IconButton from 'Components/Link/IconButton';
import LoadingIndicator from 'Components/Loading/LoadingIndicator';
import PageContent from 'Components/Page/PageContent';
import PageContentBody from 'Components/Page/PageContentBody';
import Column from 'Components/Table/Column';
import Table from 'Components/Table/Table';
import TableBody from 'Components/Table/TableBody';
import TableRow from 'Components/Table/TableRow';
import TableRowCell from 'Components/Table/Cells/TableRowCell';
import { icons, kinds } from 'Helpers/Props';

const columns: Column[] = [
  { name: 'status', label: '', isVisible: true },
  { name: 'name', label: 'Server', isVisible: true },
  { name: 'port', label: 'Port', isVisible: true },
  { name: 'channelCount', label: 'Channels', isVisible: true },
  { name: 'actions', label: '', isVisible: true },
];

function ServerRow({ server }: { server: Server }) {
  const setEnabled = useSetServerEnabled();

  return (
    <TableRow>
      <TableRowCell>
        <Icon
          name={server.connected ? icons.CHECK_CIRCLE : icons.CIRCLE}
          kind={server.connected ? kinds.SUCCESS : kinds.DEFAULT}
          title={server.connected ? 'Connected' : 'Not connected'}
        />
      </TableRowCell>
      <TableRowCell>{server.name}</TableRowCell>
      <TableRowCell>{server.port}</TableRowCell>
      <TableRowCell>{server.channelCount}</TableRowCell>
      <TableRowCell>
        <IconButton
          name={server.enabled ? icons.UNMONITORED : icons.MONITORED}
          title={server.enabled ? 'Disable' : 'Enable'}
          isDisabled={setEnabled.isPending}
          onPress={() =>
            setEnabled.mutate({ guid: server.guid, enabled: !server.enabled })
          }
        />
      </TableRowCell>
    </TableRow>
  );
}

function NetworksPage() {
  const { data, isLoading, error } = useServers();

  return (
    <PageContent title="Networks">
      <PageContentBody>
        {isLoading ? <LoadingIndicator /> : null}
        {error ? <div>Could not load the servers: {error.message}</div> : null}
        {data ? (
          <Table columns={columns}>
            <TableBody>
              {data.map((server) => (
                <ServerRow key={server.guid} server={server} />
              ))}
            </TableBody>
          </Table>
        ) : null}
      </PageContentBody>
    </PageContent>
  );
}

export default NetworksPage;
