import { ICodes } from '@dxc-technology/halstack-angular';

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
    label: string;
    mappingType: ICodes
}
export interface MappingStep {
    title: string;
    type: string;
    instruction: string;
    isShown: boolean;
    _embedded: any;
    subType: string;
    fieldName: string;
}
export interface Contact {
    title: string;
}

export interface Template {
    name: string;
    externalId: string;
    contacts: Contact[];
    steps: MappingStep[];
    location: string[];
}

export interface DxcField {
    fieldId: number;
    isSupplemental: boolean;
    displayName: string;
    controlType: string;
    required: boolean;
    codeTable: string;
    childObject: boolean;
}
