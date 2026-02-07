import api from './client';

export interface SpecGenerationRequest {
  idea: string;
  projectId: string;
}

export interface SpecGenerationResponse {
  prd: string;
  epics: string[];
  stories: string[];
  acceptanceCriteria: string[];
  technicalDesignDraft: string;
}

export interface EpicDto {
  id: string;
  projectId: string;
  title: string;
  description: string;
}

export interface StoryDto {
  id: string;
  epicId: string;
  title: string;
  description: string;
  storyPoints: number;
}

export interface AcceptanceCriteriaDto {
  id: string;
  storyId: string;
  description: string;
  isSatisfied: boolean;
}

export interface PrdDto {
  id: string;
  projectId: string;
  content: string;
  createdAt: string;
}

export interface AgentOutputDto {
  id: string;
  projectId: string;
  agentType: string;
  output: string;
  createdAt: string;
}

export interface DecisionLogDto {
  id: string;
  projectId: string;
  agentType: string;
  decision: string;
  reasoning: string;
  createdAt: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export const specsApi = {
  generate: (data: SpecGenerationRequest) =>
    api.post<SpecGenerationResponse>('/spec/generate', data),
  getEpics: (projectId: string) =>
    api.get<PagedResult<EpicDto>>(`/epics/project/${projectId}`),
  getStories: (epicId: string) =>
    api.get<PagedResult<StoryDto>>(`/stories/epic/${epicId}`),
  getAcceptanceCriteria: (storyId: string) =>
    api.get<AcceptanceCriteriaDto[]>(`/acceptancecriteria/story/${storyId}`),
  getPrds: (projectId: string) =>
    api.get<PrdDto[]>(`/prds/project/${projectId}`),
  getAgentOutputs: (projectId: string) =>
    api.get<PagedResult<AgentOutputDto>>(`/agentoutputs/project/${projectId}`, { params: { pageSize: 50 } }),
  getDecisionLogs: (projectId: string) =>
    api.get<PagedResult<DecisionLogDto>>(`/decisionlogs/project/${projectId}`, { params: { pageSize: 50 } }),
};
