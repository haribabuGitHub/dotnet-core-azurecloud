export interface TemplateMapping {
    title: string;
    templateId: number;
    externalId: string;
    parentname: string;
    mapping: GridMapping[];
}

export interface GridMapping {
    selectedValue: any;
    rowId: number;
    fieldId: number;
    isSupplemental: boolean;
    useDefault: boolean;
}