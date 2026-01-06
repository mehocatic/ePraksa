import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export interface InternshipDto {
    id: number;
    name: string;
    description: string;
    durationMonths: number;
    location: string;
    datePosted: string;
    dateEnd: string | null;
    isActive: boolean;
    companyId: number;
    companyName: string;
    technologyNames: string[];
}

export class GetAllInternshipsQuery extends BasePagedQuery {
    companyId?: number | null;
    searchTerm?: string | null;
    onlyActive: boolean = false;
    location?: string;
    durationMin?: number;
}

export type GetAllInternshipsResponse = PageResult<InternshipDto>;

export interface CreateInternshipCommand {
    name: string;
    description: string;
    durationMonths: number;
    location: string;
    isActive: boolean;
    companyId: number;
}

export interface UpdateInternshipCommand {
    id: number;
    name: string;
    description: string;
    durationMonths: number;
    location: string;
    isActive: boolean;
    companyId: number;
}
