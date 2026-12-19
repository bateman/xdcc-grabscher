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
