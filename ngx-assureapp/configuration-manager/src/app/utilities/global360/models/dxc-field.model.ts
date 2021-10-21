export interface DxcField {
    fieldId: number;
    isSupplemental: boolean;
    displayName: string;
    controlType: string;
    required: boolean;
    codeTable: string;
    childObject: boolean;
}