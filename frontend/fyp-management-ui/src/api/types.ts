export type RoleName =
  | 'Student'
  | 'Supervisor'
  | 'FypCoordinator'
  | 'HodAdmin'
  | 'PanelEvaluator'
  | 'SystemAdmin'

export interface ApiEnvelope<T> {
  data: T
  traceId: string
}

export interface PagedResponse<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
  traceId: string
}

export interface ProblemDetails {
  type?: string
  title?: string
  status?: number
  detail?: string
  errors?: Record<string, string[]>
  errorCode?: string
  traceId?: string
}

export interface SystemInfo {
  name: string
  version: string
  phase: string
  environment: string
  utcNow: string
  roles: string[]
}

export interface StudentProfile {
  id: string
  userId: string
  studentNumber: string
  fullName: string
  email: string
  programId: string
  programCode: string
  cohort: string
  contactPhone?: string
}

export interface SupervisorProfile {
  id: string
  userId: string
  departmentId: string
  departmentName: string
  fullName: string
  email: string
  expertiseSummary: string
  maxCapacity: number
  activeProjectCount: number
}

export interface CurrentUser {
  id: string
  email: string
  fullName: string
  isActive: boolean
  roles: RoleName[]
  studentProfile?: StudentProfile | null
  supervisorProfile?: SupervisorProfile | null
}

export interface AdminUser {
  id: string
  email: string
  fullName: string
  isActive: boolean
  roles: RoleName[]
  createdAtUtc: string
}

export interface Department {
  id: string
  code: string
  name: string
  isActive: boolean
}

export interface ProjectCategory {
  id: string
  departmentId: string
  name: string
  description?: string
  isActive: boolean
}

export interface AcademicSession {
  id: string
  name: string
  startDateUtc: string
  endDateUtc: string
  isActive: boolean
}

export interface FypCycle {
  id: string
  sessionId: string
  sessionName: string
  departmentId: string
  departmentName: string
  code: string
  name: string
  minGroupSize: number
  maxGroupSize: number
  proposalOpenUtc: string
  proposalCloseUtc: string
  allowRejectedResubmission: boolean
  allowCoSupervision: boolean
  status: string
  rowVersionBase64: string
}

export interface GroupMember {
  studentId: string
  userId: string
  studentNumber: string
  fullName: string
  email: string
  isLeader: boolean
  membershipStatus: string
  joinedAtUtc: string
}

export interface GroupInvitation {
  id: string
  groupId: string
  groupCode: string
  studentId: string
  studentName: string
  studentNumber: string
  direction: string
  status: string
  message?: string
  expiresAtUtc: string
  respondedAtUtc?: string
}

export interface ProjectGroup {
  id: string
  cycleId: string
  cycleCode: string
  groupCode: string
  name: string
  leaderStudentId: string
  status: string
  members: GroupMember[]
  pendingInvitations: GroupInvitation[]
  projectId?: string
  rowVersionBase64: string
}

export interface ProposalReview {
  id: string
  reviewerUserId: string
  reviewerName: string
  decision: 'Approved' | 'Rejected' | 'RevisionRequired'
  comments: string
  decisionAtUtc: string
}

export interface ProposalVersion {
  id: string
  projectId: string
  versionNumber: number
  title: string
  abstract: string
  problemStatement: string
  objectives: string
  methodology: string
  isDraft: boolean
  submittedAtUtc?: string
  deadlineOverrideReason?: string
  reviews: ProposalReview[]
}

export interface ChangeRequest {
  id: string
  projectId: string
  requestedBy: string
  summary: string
  details: string
  status: string
  reviewedBy?: string
  decisionComments?: string
  decisionAtUtc?: string
  createdAtUtc: string
}

export interface SupervisorAllocation {
  id: string
  projectId: string
  supervisorProfileId: string
  supervisorName: string
  supervisorEmail: string
  isPrimary: boolean
  isActive: boolean
  assignedAtUtc: string
  deactivatedAtUtc?: string
  capacityOverrideReason?: string
  changeReason?: string
}

export interface DocumentItem {
  id: string
  projectId: string
  proposalVersionId?: string
  progressSubmissionId?: string
  previousDocumentId?: string
  versionNumber: number
  originalFileName: string
  contentType: string
  sizeBytes: number
  sha256Checksum: string
  uploadedBy: string
  uploadedAtUtc: string
}

export interface ProjectSummary {
  id: string
  projectCode: string
  title: string
  groupId: string
  groupCode: string
  cycleId: string
  cycleCode: string
  categoryId: string
  categoryName: string
  status: string
  primarySupervisorName?: string
  proposalVersionCount: number
  memberCount: number
  updatedAtUtc: string
}

export interface ProjectDetail {
  id: string
  projectCode: string
  title: string
  summary: string
  groupId: string
  groupCode: string
  cycleId: string
  cycleCode: string
  categoryId: string
  categoryName: string
  status: string
  members: GroupMember[]
  allocations: SupervisorAllocation[]
  proposalVersions: ProposalVersion[]
  changeRequests: ChangeRequest[]
  documents: DocumentItem[]
  rowVersionBase64: string
}

export interface ProgressSubmission {
  id: string
  projectMilestoneId: string
  submittedBy: string
  submittedByName: string
  notes: string
  submittedAtUtc: string
  reviewStatus: string
  reviewedBy?: string
  feedback?: string
  reviewedAtUtc?: string
}

export interface ProjectMilestone {
  id: string
  projectId: string
  templateId?: string
  name: string
  description: string
  sequenceOrder: number
  weight: number
  status: string
  isOverdue: boolean
  dueDateUtc: string
  submittedAtUtc?: string
  completedAtUtc?: string
  submissions: ProgressSubmission[]
}

export interface RubricCriterion {
  id: string
  name: string
  description: string
  maxScore: number
  weight: number
  guidance?: string
  sequenceOrder: number
}

export interface EvaluationAssignment {
  id: string
  projectId: string
  projectCode: string
  projectTitle: string
  evaluatorUserId: string
  evaluatorName: string
  assignedAtUtc: string
}

export interface EvaluationEvent {
  id: string
  cycleId: string
  cycleCode: string
  title: string
  description?: string
  eventDateUtc: string
  status: string
  aggregationPolicy: string
  publishedAtUtc?: string
  criteria: RubricCriterion[]
  assignments: EvaluationAssignment[]
}

export interface ProjectEvaluationResult {
  evaluationEventId: string
  eventTitle: string
  eventStatus: string
  isPublished: boolean
  publishedAtUtc?: string
  finalScoreOutOf100: number
  criteriaBreakdown: {
    criterionId: string
    criterionName: string
    maxScore: number
    weight: number
    averageScore: number
    weightedPercentage: number
  }[]
  evaluatorScores: {
    scoreId: string
    rubricCriterionId: string
    evaluatorUserId: string
    evaluatorName: string
    score: number
    comments?: string
    moderationStatus: string
    moderationComments?: string
    submittedAtUtc: string
  }[]
}

export interface NotificationItem {
  id: string
  type: string
  title: string
  message: string
  relatedEntityType?: string
  relatedEntityId?: string
  createdAtUtc: string
  readAtUtc?: string
}

export interface AnnouncementItem {
  id: string
  cycleId?: string
  departmentId?: string
  title: string
  body: string
  publishedAtUtc: string
  expiresAtUtc?: string
}

export interface ProjectStatusCount {
  status: string
  count: number
}

export interface SupervisorWorkloadRow {
  supervisorProfileId: string
  fullName: string
  departmentName: string
  activeProjects: number
  maxCapacity: number
  isOverCapacity: boolean
}

export interface EvaluationReportRow {
  eventTitle: string
  projectCode: string
  projectTitle: string
  eventStatus: string
  finalScoreOutOf100: number
  publishedAtUtc?: string
}

export interface AuditLogItem {
  id: string
  actorUserId?: string
  action: string
  entityType: string
  entityId: string
  outcome: string
  correlationId: string
  safeChangeSummary: string
  occurredAtUtc: string
}

export interface DashboardSummary {
  primaryRole: string
  totalProjects: number
  pendingProposalReviews: number
  overdueMilestones: number
  activeSupervisionCount: number
  pendingEvaluationAssignments: number
  unreadNotifications: number
  recentAnnouncements: AnnouncementItem[]
  projectsByStatus: ProjectStatusCount[]
}
