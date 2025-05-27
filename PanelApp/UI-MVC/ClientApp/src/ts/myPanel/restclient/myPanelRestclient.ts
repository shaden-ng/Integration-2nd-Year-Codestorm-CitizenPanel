import { SubmunicipalityBasic, IdealModelApiResponse } from "../types/myPanelTypes";

const API_BASE_URL = "/api/MyPanels";

export const fetchSubmunicipalities = async (
    municipalityCode: string
): Promise<SubmunicipalityBasic[]> => {
    const response = await fetch(`${API_BASE_URL}/GetSubmunicipalities?municipalityCode=${encodeURIComponent(municipalityCode)}`);
    if (!response.ok) throw new Error("Failed to fetch submunicipalities");
    return await response.json();
};

export const fetchSubmunicipalityDetails = async (
    codes: string[]
): Promise<IdealModelApiResponse> => {
    const parameters = codes.map(code => `municipalityCodes=${encodeURIComponent(code)}`).join("&");
    const response = await fetch(`${API_BASE_URL}/GetSubmunicipalityDetails?${parameters}`);
    if (!response.ok) throw new Error("Failed to fetch submunicipality details");
    return await response.json();
};