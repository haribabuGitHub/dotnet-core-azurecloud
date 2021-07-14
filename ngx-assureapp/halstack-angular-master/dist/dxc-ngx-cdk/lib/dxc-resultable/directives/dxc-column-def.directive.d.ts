import { DxcCellDef } from "./dxc-cell-def.directive";
/** Base interface for a cell definition. Captures a column's cell template definition. */
/** @docs-private */
declare class DxcColumnDefBase {
}
declare const _DxcColumnDefBase: typeof DxcColumnDefBase;
/**
 * Column definition for the CDK table.
 * Defines a set of cells available for a table column.
 */
export declare class DxcColumnDef extends _DxcColumnDefBase {
    _table?: any;
    /** Unique name for this column. */
    get name(): string;
    set name(name: string);
    _name: string;
    sortable: {
        isSortable: boolean;
        propertyName: string;
    };
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    /** @docs-private */
    cell: DxcCellDef;
    constructor(_table?: any);
}
export {};
