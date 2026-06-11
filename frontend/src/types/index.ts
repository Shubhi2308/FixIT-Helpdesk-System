export type UserRole = 'Employee' | 'Agent' | 'Supervisor';

export type TicketStatus = 'Open' | 'InProgress' | 'Pending' | 'Resolved' | 'Closed';

export type TicketPriority = 'Low' | 'Medium' | 'High' | 'Critical';

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface User {
  id: string;
  fullName: string;
  email: string;
  department: string;
  roles: UserRole[];
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: User;
}

export interface Category {
  categoryId: number;
  categoryName: string;
}

export interface Ticket {
  ticketId: number;
  ticketNumber: string;
  title: string;
  description: string;
  priority: TicketPriority;
  status: TicketStatus;
  categoryId: number;
  categoryName?: string;
  createdByUserId: string;
  createdByName?: string;
  assignedToUserId?: string;
  assignedToName?: string;
  createdAt: string;
  updatedAt: string;
  dueDate: string;
  escalated: boolean;
  escalatedAt?: string;
  resolvedAt?: string;
  closedAt?: string;
}

export interface TicketDetail extends Ticket {
  auditHistory: AuditLog[];
}

export interface Comment {
  commentId: number;
  ticketId: number;
  userId: string;
  userName?: string;
  message: string;
  createdAt: string;
  isInternal: boolean;
}

export interface Notification {
  notificationId: number;
  userId: string;
  message: string;
  type?: string;
  ticketId?: number;
  isRead: boolean;
  createdAt: string;
}

export interface AuditLog {
  logId: number;
  ticketId: number;
  oldStatus?: TicketStatus;
  newStatus?: TicketStatus;
  action?: string;
  details?: string;
  changedBy: string;
  changedByName?: string;
  changedAt: string;
}

export interface Attachment {
  attachmentId: number;
  ticketId: number;
  fileName: string;
  contentType: string;
  fileSizeBytes: number;
  uploadedByUserId: string;
  uploadedByName: string;
  uploadedAt: string;
  downloadUrl: string;
}
