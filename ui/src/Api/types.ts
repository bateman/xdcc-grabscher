// The resources of XDCCGetarr's /api/v1 (README, "Web API v1").
export interface Paged<T> {
  page: number;
  pageSize: number;
  sortKey?: string;
  sortDirection?: 'ascending' | 'descending';
  totalRecords: number;
  records: T[];
}

export interface SystemStatus {
  version: string;
  startTime: string;
  uptimeSeconds: number;
  runtime?: string;
}

export interface Server {
  guid: string;
  name: string;
  port: number;
  enabled: boolean;
  connected: boolean;
  errorCode?: string;
  channelCount: number;
}

export interface Channel {
  guid: string;
  serverGuid: string;
  name: string;
  enabled: boolean;
  connected: boolean;
  userCount: number;
  topic?: string;
  errorCode?: string;
  botCount: number;
  askForVersion: boolean;
}

export interface Packet {
  guid: string;
  botGuid: string;
  botName: string;
  channelName: string;
  serverName: string;
  id: number;
  name: string;
  size: number;
  enabled: boolean;
  connected: boolean;
  lastUpdated?: string;
  lastMentioned?: string;
  downloading: boolean;
  progress?: number;
}

export interface Release {
  guid: string;
  title: string;
  size: number;
  botName: string;
  channelName: string;
  serverName: string;
  packetId: number;
  age?: number;
}

export interface ArrJob {
  nzoId: string;
  category: string;
  client?: string;
}

export interface XgFile {
  guid: string;
  name: string;
  size: number;
  currentSize: number;
  speed: number;
  timeMissing: number;
  packetGuid?: string;
  botName?: string;
  state: string;
  arrJob?: ArrJob | null;
}
