import { DxcCellDef } from './dxc-cell-def.directive';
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
    name: string;
    _name: string;
    isSortable: boolean;
    _isSortable: boolean;
    /** @docs-private */
    cell: DxcCellDef;
    constructor(_table?: any);
}
export {};
