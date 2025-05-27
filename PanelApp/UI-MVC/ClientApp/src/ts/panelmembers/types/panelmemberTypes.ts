export interface PanelMember {
    id: number;
    name: string;
    characteristics: string[];
}

export interface DrawnPanelResponse {
    success: boolean;
    data?: PanelMember[];
    error?: string;
}