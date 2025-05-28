export interface SubmunicipalityBasic {
    code: string;
    name: string;
}

export interface SubmunicipalityDetail {
    name: string;
    male?: number;
    woman?: number;
    young?: number;
}

export interface IdealModelApiResponse {
    total: number;
    subs: SubmunicipalityDetail[];
}

export interface GroupedStat {
    label: string;
    percentage: number;
}

export interface GroupedSubmunicipalityData {
    name: string;
    stats: GroupedStat[];
}