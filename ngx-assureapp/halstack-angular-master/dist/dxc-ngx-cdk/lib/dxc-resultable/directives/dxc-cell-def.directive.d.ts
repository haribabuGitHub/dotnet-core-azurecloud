import { TemplateRef } from "@angular/core";
export interface CellDef {
    template: TemplateRef<any>;
}
/**
 * Cell definition for a CDK table.
 * Captures the template of a column's data row cell as well as cell-specific properties.
 */
export declare class DxcCellDef implements CellDef {
    template: TemplateRef<any>;
    constructor(template: TemplateRef<any>);
}
