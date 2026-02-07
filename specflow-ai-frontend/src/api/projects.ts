import api from './client';

export interface ProjectDto {
  id: string;
  name: string;
  description: string;
  status: string;
  createdAt: string;
  updatedAt: string;
}

export interface CreateProjectRequest {
  name: string;
  description: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export const projectsApi = {
  list: (page = 1, pageSize = 10) =>
    api.get<PagedResult<ProjectDto>>('/projects', { params: { page, pageSize } }),
  get: (id: string) => api.get<ProjectDto>(`/projects/${id}`),
  create: (data: CreateProjectRequest) => api.post<ProjectDto>('/projects', data),
  update: (id: string, data: Partial<CreateProjectRequest>) =>
    api.put<ProjectDto>(`/projects/${id}`, data),
  delete: (id: string) => api.delete(`/projects/${id}`),
};
