import { IRequest } from '../../models/startup/configuration.model';
import * as Immutable from 'immutable';
import { GridOptions } from 'ag-grid-community';
export declare class GridHelper {
    private gridEventCall;
    private gridApi;
    private gridColumnApi;
    gridEvent: import("rxjs").Observable<unknown>;
    gridMap: any;
    gridSelectedRows: Immutable.List<any[]>;
    gridEventRequest(eventType: string, gridRequest: IRequest): void;
    gridSelectedRow(rows?: any): any;
    clearGridSelectedRow(): void;
    gridAdditonalParams(gridId: string, additionalParams?: any): any;
    loadGridOptions(option: any): GridOptions;
    onGridReady(params: any): void;
}
