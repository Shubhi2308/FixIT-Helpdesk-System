import * as signalR from '@microsoft/signalr';

let connection: signalR.HubConnection | null = null;

function buildConnection(): signalR.HubConnection {
  const token = localStorage.getItem('accessToken') ?? '';
  return new signalR.HubConnectionBuilder()
    .withUrl(`/hubs/ticket?access_token=${encodeURIComponent(token)}`, {
      withCredentials: true,
    })
    .withAutomaticReconnect([0, 2000, 5000, 10000])
    .configureLogging(signalR.LogLevel.Warning)
    .build();
}

export function getHubConnection(): signalR.HubConnection {
  if (!connection) {
    connection = buildConnection();
  }
  return connection;
}

export async function startHubConnection(): Promise<void> {
  const conn = getHubConnection();
  if (conn.state === signalR.HubConnectionState.Disconnected) {
    await conn.start();
  }
}

export async function stopHubConnection(): Promise<void> {
  if (connection && connection.state !== signalR.HubConnectionState.Disconnected) {
    await connection.stop();
  }
  connection = null;
}

export async function joinTicketGroup(ticketId: number): Promise<void> {
  const conn = getHubConnection();
  if (conn.state === signalR.HubConnectionState.Connected) {
    await conn.invoke('JoinTicketGroup', ticketId);
  }
}

export async function leaveTicketGroup(ticketId: number): Promise<void> {
  const conn = getHubConnection();
  if (conn.state === signalR.HubConnectionState.Connected) {
    await conn.invoke('LeaveTicketGroup', ticketId);
  }
}

export function onHubEvent<T>(event: string, handler: (data: T) => void): () => void {
  const conn = getHubConnection();
  conn.on(event, handler);
  return () => conn.off(event, handler);
}
