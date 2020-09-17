import { ICellEditorComp } from 'ag-grid-community';
export declare class SimplecellclickComponent implements ICellEditorComp {
    constructor();
    params: any;
    private cellValue;
    agInit(params: any): void;
    getValue(): any;
    getGui(): HTMLElement;
    destroy?(): void;
}
