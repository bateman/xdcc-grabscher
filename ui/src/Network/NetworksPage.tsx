import React from 'react';
import { useServers, useSetServerEnabled } from 'Api/hooks';
import { Server } from 'Api/types';
import Icon, { IconKind, IconName } from 'Components/Icon';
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

export function serverStatus(server: Server): {
  name: IconName;
  kind: IconKind;
  title: string;
} {
  if (!server.enabled) {
    return { name: icons.SUBTRACT, kind: kinds.DEFAULT, title: 'Disabled' };
  }

  if (server.connected) {
    return { name: icons.CHECK_CIRCLE, kind: kinds.SUCCESS, title: 'Connected' };
  }

  return {
    name: icons.WARNING,
    kind: kinds.WARNING,
    title: server.errorCode
      ? `Not connected: ${server.errorCode}`
      : 'Not connected',
  };
}

function ServerRow({ server }: { server: Server }) {
  const setEnabled = useSetServerEnabled();
  const status = serverStatus(server);

  return (
    <TableRow>
      <TableRowCell>
        <Icon name={status.name} kind={status.kind} title={status.title} />
      </TableRowCell>
      <TableRowCell>{server.name}</TableRowCell>
      <TableRowCell>{server.port}</TableRowCell>
      <TableRowCell>{server.channelCount}</TableRowCell>
      <TableRowCell>
        <IconButton
          name={server.enabled ? icons.CHECK_SQUARE : icons.SQUARE}
          title={
            server.enabled
              ? 'Enabled: click to disable'
              : 'Disabled: click to enable'
          }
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
