/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/grid.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ResizeService } from './../size-detector.service';
import { PagingAction } from './gridaction';
import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy, ChangeDetectorRef, ViewChild, ElementRef } from '@angular/core';
import * as Immutable from 'immutable';
import { saveAs } from 'file-saver';
import { GridService } from '../../services/grid/grid.service';
import { EventType, RowSelectionType } from '../../models/grid/grid.model';
import { EMethod } from '../../models/startup/configuration.model';
import { CellrenderComponent } from './cellrender/cellrender.component';
import { Helper } from '../../helpers/grid/helper';
import { HttpParams } from '@angular/common/http';
import { EAction } from '../../models/startup/configuration.model';
import { gridaction, Action } from '../grid/gridaction';
import pdfMake from 'pdfmake/build/pdfmake';
import pdfFonts from 'pdfmake/build/vfs_fonts';
pdfMake.vfs = pdfFonts.pdfMake.vfs;
import * as XLSX from 'xlsx';
import { BaseComponent } from '../basecomponent';
import { delay } from 'rxjs/operators';
export class GridComponent extends BaseComponent {
    /**
     * @param {?} gridService
     * @param {?} commonServiceEvent
     * @param {?} resizeService
     * @param {?} changeDetecorRef
     */
    constructor(gridService, commonServiceEvent, resizeService, changeDetecorRef) {
        super();
        this.gridService = gridService;
        this.commonServiceEvent = commonServiceEvent;
        this.resizeService = resizeService;
        this.changeDetecorRef = changeDetecorRef;
        this.page = 1;
        this.frameworkComponents = { cellRenderer: CellrenderComponent };
        this.components = { simpleCellRenderer: SimpleCellRenderer };
        this.showmenu = false;
        this.toggle = Immutable.Map({});
        this.additionalParams = { gridId: '', totalCount: -1, pageSize: 0 };
        this.checked = true;
        this.paginationActions = ['prev', 'next', 'first', 'last'];
        this.visibilitySelected = [];
        this.actionSelected = '';
        this.gridActionOptions = gridaction;
        this.gridColumnModalOpen = false;
        this.gridColumnModalVisibilityOpen = false;
        this.gridAction = Action;
        this.pdfMake = pdfMake;
        this.searchBoxWidth = 0;
        this.paginatorWidth = 350;
        this.displayPanel = true;
        this.hideGridSection = false;
        this.pagingAction = PagingAction;
        this.allowPaging = false;
        this.allowServerSideFilter = false;
        this.allowCleintSideFilter = false;
        this.allowServerSideSort = false;
        this.allowClientSideSort = false;
        this.allowRowSelection = false;
        this.rowSelection = RowSelectionType.SINGLE;
        this.width = 0;
        this.label = '';
        this.sharedParameter = '';
        this.node = '';
        // tslint:disable-next-line: no-output-rename
        this.gridEvent = new EventEmitter();
        this.inputValue = '';
        this.searchChange = (/**
         * @param {?} action
         * @return {?}
         */
        (action) => {
            switch (action) {
                case EAction.FOCUS:
                    this.calcStyle(false);
                    break;
                default:
                    break;
            }
        });
        this.openPanel = (/**
         * @return {?}
         */
        () => {
            this.calcStyle(true);
        });
        this.saveState = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const columnState = this.gridColumnApi.getColumnState();
            /** @type {?} */
            const sortState = this.gridApi.getSortModel();
            /** @type {?} */
            const originalColumnState = this.gridOptions.columnDefs;
            /** @type {?} */
            let colDef = Immutable.List([]);
            colDef = buildColumnState(originalColumnState, columnState, sortState);
            this.gridService.saveState(colDef.toArray(), this.gridId).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                console.log(response);
            }));
            this.gridColumnApi.setColumnState(colDef);
            this.gridColumnModalVisibilityOpen = false;
            this.gridColumnModalOpen = false;
        });
        this.restorestate = (/**
         * @return {?}
         */
        () => {
            this.gridService.restoreState(this.gridId).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                /** @type {?} */
                const gridContextMenu = Immutable.Map(JSON.parse(response));
                this.gridOptions.columnDefs = JSON.parse(response).columns;
                this.gridColumnApi.setColumnState(JSON.parse(response).columns);
                this.changeDetecorRef.markForCheck();
            }));
        });
        this.onHeaderChange = (/**
         * @param {?} column
         * @return {?}
         */
        (column) => {
            /** @type {?} */
            const col = this.gridOptions.columnApi.getColumn(column.colId);
            // obtain the column definition from the column
            /** @type {?} */
            const colDef = col.getColDef();
            // update the header name
            colDef.headerName = column.headerName;
            // the column is now updated. to reflect the header change, get the grid refresh the header
            this.gridOptions.api.refreshHeader();
        });
        this.pagingCall = (/**
         * @param {?} pageNumber
         * @param {?} action
         * @return {?}
         */
        (pageNumber, action) => {
            /** @type {?} */
            let recordFetchLink = {
                url: '',
                methodtype: EMethod.GET
            };
            switch (action) {
                case this.pagingAction.First:
                    recordFetchLink.url = this.links.first.href;
                    break;
                case this.pagingAction.Next:
                    recordFetchLink.url = this.links.next.href;
                    break;
                case this.pagingAction.Prev:
                    recordFetchLink.url = this.links.prev.href;
                    break;
                case this.pagingAction.Last:
                    recordFetchLink.url = this.links.last.href;
                    break;
                default:
                    break;
            }
            if (recordFetchLink.url === null) {
                return;
            }
            this.page = pageNumber;
            this.gridRequest = recordFetchLink;
            this.nextRecord(this.gridRequest);
        });
        this.searchCall = (/**
         * @param {?} searchCriteria
         * @return {?}
         */
        (searchCriteria) => {
            if (this.allowCleintSideFilter) {
                this.gridOptions.api.setFilterModel(null);
                searchCriteria.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                (col) => {
                    /** @type {?} */
                    const filterInstance = this.gridApi.getFilterInstance(col.field);
                    switch (col.type) {
                        case 'string':
                            filterInstance.setModel({ type: 'constains', filter: col.value });
                            break;
                        case 'number':
                            filterInstance.setModel({ type: 'equals', filter: col.value });
                            break;
                        default:
                            filterInstance.setModel({ type: 'constains', filter: col.value });
                            break;
                    }
                    filterInstance.applyModel();
                }));
                this.gridApi.onFilterChanged();
            }
            else if (this.allowServerSideFilter) {
                /** @type {?} */
                let filterQuery = new HttpParams();
                if (searchCriteria.length > 0) {
                    searchCriteria.forEach((/**
                     * @param {?} filter
                     * @return {?}
                     */
                    filter => {
                        filterQuery = filterQuery.append(filter.field, filter.value);
                    }));
                }
                // // const queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
                // // queryKeys.forEach((key) => {
                // //   if (key.indexOf('|^|filter') < 0) {
                // //     const value = this.gridRequest.params.get(key);
                // //     filterQuery = filterQuery.append(key, value);
                // //   }
                // // });
                this.gridRequest.params = filterQuery;
                this.gridUpdateRequestCall(this.gridRequest);
            }
        });
        this.visibilityChange = (/**
         * @param {?} fields
         * @return {?}
         */
        (fields) => {
            this.columnVisibiltyOptions.forEach((/**
             * @param {?} field
             * @return {?}
             */
            (field) => {
                this.gridColumnApi.setColumnVisible(field.value, !(fields.indexOf(field.value) < 0));
            }));
        });
        this.gridActionChange = (/**
         * @param {?} action
         * @return {?}
         */
        (action) => {
            // tslint:disable-next-line: radix
            switch (parseInt(action)) {
                case Action.SAVE:
                    this.saveState();
                    break;
                case Action.REFRESH:
                    this.gridRequestCall(this.gridRequest);
                    break;
                case Action.EXCEL:
                    // const params = { processCellCallback: exportToColumn };
                    // this.gridApi.exportDataAsCsv(params);
                    this.exportXLSX();
                    break;
                case Action.PDF:
                    ////this.generatePdf();
                    this.pdfExport();
                    break;
                case Action.RESTORE:
                    this.restorestate();
                    break;
                case Action.EDIT:
                    this.gridColumnModalOpen = true;
                    break;
                case Action.VISIBILTY:
                    this.gridColumnModalVisibilityOpen = true;
                    break;
                default:
                    break;
            }
            this.actionSelected = '';
        });
        this.exportXLSX = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const data = [
                [] // header row
            ];
            /** @type {?} */
            const rows = this.gridOptions.rowData;
            /** @type {?} */
            const sheet = {};
            /** @type {?} */
            let j = 0;
            /** @type {?} */
            const columns = this.gridOptions.columnDefs;
            /** @type {?} */
            const leftCol = [];
            /** @type {?} */
            const midCol = [];
            /** @type {?} */
            const rightCol = [];
            columns.forEach((/**
             * @param {?} col
             * @return {?}
             */
            (col) => {
                if ((col.headerName) && (col.headerName !== '')) {
                    if (col.pinnedLeft && col.pinnedLeft === true) {
                        leftCol.push(col);
                    }
                    else if (col.pinnedRight && col.pinnedRight === true) {
                        rightCol.push(col);
                    }
                    else {
                        midCol.push(col);
                    }
                }
            }));
            /** @type {?} */
            const fin = leftCol.concat(midCol).concat(rightCol);
            fin.forEach((/**
             * @param {?} col
             * @param {?} i
             * @return {?}
             */
            (col, i) => {
                // hide column header in export
                /** @type {?} */
                let showColHeader = true;
                if (col.exportToCol && col.exportToCol !== null
                    && col.exportToCol !== '' && col.exportToCol === false) {
                    showColHeader = false;
                }
                if (col.headerName) {
                    if (!col.hide && col.headerName !== '') {
                        /** @type {?} */
                        const loc = XLSX.utils.encode_cell({
                            r: 0,
                            c: j
                        });
                        if (showColHeader) {
                            sheet[loc] = {
                                v: col.headerName
                            };
                            j++;
                        }
                    }
                }
            }));
            /** @type {?} */
            let endLoc;
            rows.forEach((/**
             * @param {?} row
             * @param {?} ri
             * @return {?}
             */
            (row, ri) => {
                ri += 1;
                /** @type {?} */
                let ci = 0;
                fin.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                (col) => {
                    if (col.field !== 'selectionRowHeaderCol') {
                        // hide column from export to excel
                        /** @type {?} */
                        let showCol = true;
                        if (col.exportToCol
                            && col.exportToCol !== null &&
                            col.exportToCol !== ''
                            && col.exportToCol === false) {
                            showCol = false;
                        }
                        if (showCol && !col.hide) {
                            /** @type {?} */
                            const loc = XLSX.utils.encode_cell({
                                r: ri,
                                c: ci
                            });
                            if (col.exportToCol &&
                                col.exportToCol !== null &&
                                col.exportToCol !== '' &&
                                col.exportToCol.length > 0) {
                                /** @type {?} */
                                let val = '';
                                col.exportToCol.forEach(col.exportToCol, (/**
                                 * @param {?} item
                                 * @return {?}
                                 */
                                (item) => {
                                    // val += row.entity[item.col];
                                    val += (row.entity[item.col]
                                        && row.entity[item.col] != null) ? row.entity[item.col] + ' ' : '';
                                }));
                                sheet[loc] = {
                                    v: val,
                                    t: 's'
                                };
                            }
                            else {
                                //if (col.colDef.visible) {
                                sheet[loc] = {
                                    v: ((row[col.field])
                                        && row[col.field] != null) ?
                                        row[col.field] : '',
                                    t: 's'
                                };
                            }
                            endLoc = loc;
                            ci += 1;
                        }
                    }
                }));
            }));
            /** @type {?} */
            const aaa = 'A1';
            sheet['!ref'] = XLSX.utils.encode_range({
                s: aaa,
                e: endLoc
            });
            /** @type {?} */
            const workbook = {
                SheetNames: ['Sheet1'],
                Sheets: {
                    Sheet1: sheet
                }
            };
            /** @type {?} */
            const wopts = {};
            /** @type {?} */
            const wbout = XLSX.write(workbook, {
                bookType: 'xlsx',
                bookSST: false,
                type: 'binary'
            });
            saveAs(new Blob([s2ab(wbout)], {
                type: ''
            }), this.gridId + '.xlsx');
            /**
             * @param {?} s
             * @return {?}
             */
            function s2ab(s) {
                /** @type {?} */
                const buf = new ArrayBuffer(s.length);
                /** @type {?} */
                const view = new Uint8Array(buf);
                for (var i = 0; i != s.length; ++i)
                    view[i] = s.charCodeAt(i) & 0xFF;
                return buf;
            }
        });
        // gridColumnModalClose = () => {
        // }
        this.gridColumnModalClose = (/**
         * @return {?}
         */
        () => {
            this.gridColumnModalOpen = !this.gridColumnModalOpen;
        });
        this.gridColumnModalVisibilityClose = (/**
         * @return {?}
         */
        () => {
            this.gridColumnModalVisibilityOpen = !this.gridColumnModalVisibilityOpen;
        });
        this.pdfExport = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const exportColumnHeaders = this.getColumnHeaders();
            /** @type {?} */
            const exportData = this.getData();
            /** @type {?} */
            const docDefinition = this.prepareAsPdf(exportColumnHeaders, exportData);
            /** @type {?} */
            const isIEOrEdge = /msie\s|trident\/|edge\//i.test(window.navigator.userAgent);
            if (isIEOrEdge) {
                this.downloadPDF(this.label, docDefinition);
            }
            else {
                pdfMake.createPdf(docDefinition).open();
            }
        });
        this.downloadPDF = (/**
         * @param {?} fileName
         * @param {?} docDefinition
         * @return {?}
         */
        (fileName, docDefinition) => {
            /** @type {?} */
            const D = document;
            /** @type {?} */
            const a = D.createElement('a');
            /** @type {?} */
            const strMimeType = 'application/octet-stream;charset=utf-8';
            /** @type {?} */
            let rawFile;
            /** @type {?} */
            let ieVersion;
            ieVersion = /*@cc_on!@*/ false || !!document['documentMode'];
            /** @type {?} */
            const doc = pdfMake.createPdf(docDefinition);
            /** @type {?} */
            let blob;
            doc.getBuffer((/**
             * @param {?} buffer
             * @return {?}
             */
            (buffer) => {
                blob = new Blob([buffer]);
                // IE10+
                if (navigator.msSaveBlob) {
                    return navigator.msSaveBlob(blob, fileName);
                }
                // Previously:  && ieVersion < 10
                // ieVersion now returns a boolean for the
                // sake of sanity. We just check `msSaveBlob` first.
                if (ieVersion) {
                    /** @type {?} */
                    const frame = D.createElement('iframe');
                    document.body.appendChild(frame);
                    frame.contentWindow.document.open('text/html', 'replace');
                    frame.contentWindow.document.write(blob);
                    frame.contentWindow.document.close();
                    frame.contentWindow.focus();
                    frame.contentWindow.document.execCommand('SaveAs', true, fileName);
                    document.body.removeChild(frame);
                    return true;
                }
            }));
        });
        this.getColumnHeaders = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const headers = [];
            this.gridOptions.columnDefs.forEach((/**
             * @param {?} gridCol
             * @param {?} index
             * @return {?}
             */
            (gridCol, index) => {
                headers.push({
                    name: gridCol.field,
                    displayName: gridCol.headerName,
                    width: gridCol.width,
                    align: gridCol.type === 'number' ? 'right' : 'left'
                });
            }));
            return headers;
        });
        this.getData = (/**
         * @return {?}
         */
        () => {
            /** @type {?} */
            const data = [];
            this.gridOptions.rowData.forEach((/**
             * @param {?} row
             * @param {?} index
             * @return {?}
             */
            (row, index) => {
                if (row.exporterEnableExporting !== false) {
                    /** @type {?} */
                    const extractedRow = [];
                    this.gridOptions.columnDefs.forEach((/**
                     * @param {?} gridCol
                     * @param {?} index
                     * @return {?}
                     */
                    (gridCol, index) => {
                        if ((!gridCol.hide) &&
                            gridCol.exporterSuppressExport !== true) {
                            /** @type {?} */
                            const cellValue = row[gridCol.field];
                            /** @type {?} */
                            const extractedField = {
                                value: this.exporterFieldCallback(row, gridCol, cellValue)
                            };
                            extractedRow.push(extractedField);
                        }
                    }));
                    data.push(extractedRow);
                }
            }));
            return data;
        });
        this.formatRowAsPdf = (/**
         * @return {?}
         */
        () => {
            return (/**
             * @param {?} row
             * @return {?}
             */
            (row) => {
                return row.map(this.formatFieldAsPdfString);
            });
        });
        this.prepareAsPdf = (/**
         * @param {?} exportColumnHeaders
         * @param {?} exportData
         * @return {?}
         */
        (exportColumnHeaders, exportData) => {
            /** @type {?} */
            const headerWidths = this.calculatePdfHeaderWidths(exportColumnHeaders);
            /** @type {?} */
            const headerColumns = exportColumnHeaders.map((/**
             * @param {?} header
             * @return {?}
             */
            (header) => {
                return { text: header.headerName === undefined ? header.displayName : header.headerName, style: 'tableHeader' };
            }));
            /** @type {?} */
            const stringData = exportData.map(this.formatRowAsPdf());
            /** @type {?} */
            const allData = [headerColumns].concat(stringData);
            /** @type {?} */
            let docDefinition = {
                pageOrientation: 'landscape',
                pageSize: 'A4',
                content: [{
                        style: 'tableStyle',
                        table: {
                            headerRows: 1,
                            widths: headerWidths,
                            body: allData
                        }
                    }],
                styles: {
                    tableStyle: {
                        padding: [0, 0, 0, 0]
                    },
                    tableHeader: {
                        fontSize: 9,
                        bold: true,
                        italics: false,
                        color: 'black'
                    }
                },
                defaultStyle: {
                    fontSize: 7
                }
            };
            docDefinition.header = {
                text: this.label,
                style: 'headerStyle'
            };
            ////if (grid.options.exporterPdfFooter) {
            docDefinition.footer = {
                text: 'currentPage.toString() + pageCount.toString()',
                style: 'footerStyle'
            };
            //// }
            ////  docDefinition = () => {
            docDefinition.styles.footerStyle = {
                fontSize: 10,
                bold: true,
                margin: [40, 0, 0, 0]
            };
            docDefinition.styles.headerStyle = {
                fontSize: 10,
                bold: true,
                margin: [40, 20, 0, 0]
            };
            //// return docDefinition;
            //// };
            return docDefinition;
        });
        this.calculatePdfHeaderWidths = (/**
         * @param {?} exportHeaders
         * @return {?}
         */
        (exportHeaders) => {
            /** @type {?} */
            let baseGridWidth = 0;
            exportHeaders.forEach((/**
             * @param {?} value
             * @return {?}
             */
            (value) => {
                if (typeof (value.width) === 'number') {
                    baseGridWidth += value.width;
                }
            }));
            /** @type {?} */
            let extraColumns = 0;
            exportHeaders.forEach((/**
             * @param {?} value
             * @return {?}
             */
            (value) => {
                if (value.width === '*') {
                    extraColumns += 100;
                }
                if (typeof (value.width) === 'string' && value.width.match(/(\d)*%/)) {
                    // tslint:disable-next-line: radix
                    /** @type {?} */
                    const percent = parseInt(value.width.match(/(\d)*%/)[0]);
                    value.width = baseGridWidth * percent / 100;
                    extraColumns += value.width;
                }
            }));
            /** @type {?} */
            const gridWidth = baseGridWidth + extraColumns;
            return exportHeaders.map((/**
             * @param {?} header
             * @return {?}
             */
            (header) => {
                return header.width === '*' ? header.width : header.width *
                    675 / gridWidth;
            }));
        });
        this.exporterFieldCallback = (/**
         * @param {?} row
         * @param {?} col
         * @param {?} value
         * @return {?}
         */
        (row, col, value) => {
            if (col.exportToCol && col.exportToCol !== null
                && col.exportToCol !== '') {
                /** @type {?} */
                let val = '';
                col.exportToCol.forEach((/**
                 * @param {?} item
                 * @return {?}
                 */
                (item) => {
                    val += row[item.col] ? row[item.col] + ' ' : '';
                }));
                value = val.trim();
            }
            return value;
        });
        this.formatFieldAsPdfString = (/**
         * @param {?} field
         * @return {?}
         */
        (field) => {
            /** @type {?} */
            let returnVal;
            if (field.value == null) { // we want to catch anything null-ish, hence just == not ===
                returnVal = '';
            }
            else if (typeof (field.value) === 'number') {
                returnVal = field.value.toString();
            }
            else if (typeof (field.value) === 'boolean') {
                returnVal = (field.value ? 'TRUE' : 'FALSE');
            }
            else if (typeof (field.value) === 'string') {
                returnVal = field.value.replace(/"/g, '""');
            }
            else {
                returnVal = JSON.stringify(field.value).replace(/^"/, '').replace(/"$/, '');
            }
            if (field.alignment && typeof (field.alignment) === 'string') {
                returnVal = { text: returnVal, alignment: field.alignment };
            }
            return returnVal;
        });
        this.gridUpdateRequestCall = (/**
         * @param {?} request
         * @return {?}
         */
        (request) => {
            this.gridRequestCall(request);
        });
        this.gridRequestCall = (/**
         * @param {?} gridRequest
         * @return {?}
         */
        (gridRequest) => {
            this.watcherSubscription = this.gridService.getData(gridRequest).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                this.gridOptions.rowData = response._embedded[this.node];
                ///this.gridId = response.additionalParams['gridId'];
                this.links = response._links;
                this.gridOptions.api.setRowData(this.gridOptions.rowData);
                /// this.additionalParams = response.additionalParams;
                ///this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
                this.changeDetecorRef.markForCheck();
                this.gridApi.api.sizeColumnsToFit();
                setTimeout((/**
                 * @return {?}
                 */
                () => {
                    this.gridApi.api.resetRowHeights();
                }), 500);
                this.watcherSubscription.unsubscribe();
            }));
        });
        this.nextRecord = (/**
         * @param {?} pageRequest
         * @return {?}
         */
        (pageRequest) => {
            /** @type {?} */
            let filterQuery = new HttpParams();
            // filterQuery = filterQuery.append('PageNumber', pageNumber);
            // filterQuery = filterQuery.append('start', pageNumber);
            /** @type {?} */
            const queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            (key) => {
                if (((/** @type {?} */ (key)) !== 'start') && ((/** @type {?} */ (key)) !== 'PageNumber')) {
                    /** @type {?} */
                    const value = this.gridRequest.params.get(key);
                    filterQuery = filterQuery.append(key, value);
                }
            }));
            pageRequest.params = filterQuery;
            this.gridUpdateRequestCall(pageRequest);
        });
        this.calcStyle = (/**
         * @param {?=} displayPanelV
         * @return {?}
         */
        (displayPanelV = true) => {
            if (this.width === 0) {
                this.width = this.field.nativeElement.clientWidth;
            }
            /** @type {?} */
            const widthLeft = this.width - this.paginatorWidth;
            if (widthLeft < 400) {
                if (!displayPanelV) {
                    this.searchBoxWidth = this.width - 100;
                }
                else {
                    this.searchBoxWidth = 350;
                }
                this.displayPanel = displayPanelV;
            }
            else {
                this.searchBoxWidth = widthLeft - 40;
            }
        });
        this.gridEventCall = (/**
         * @param {?} colDef
         * @param {?} data
         * @param {?} eventType
         * @return {?}
         */
        (colDef, data, eventType) => {
            /** @type {?} */
            const arg = {
                cell: colDef,
                data,
                eventtype: EventType.CLICK
            };
            this.gridEvent.emit(arg);
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.resizeService.onResize$
            .pipe(delay(0))
            .subscribe((/**
         * @param {?} x
         * @return {?}
         */
        x => {
            if (x > 2) {
                this.hideGridSection = false;
            }
            else {
                this.hideGridSection = true;
            }
        }));
        this.gridOptions = this.commonServiceEvent.loadGridOptions(this);
        this.gridService.getState(this.gridStateRequest).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            this.gridOptions.columnDefs = JSON.parse(response).columns;
            this.columnVisibiltyOptions =
                this.processColumnVisibiltyState(this.gridOptions.columnDefs);
            if (this.gridOptions.rowData.length > 0) {
                this.gridOptions.api.setColumnDefs(this.gridOptions.columnDefs);
            }
        }));
        this.gridService.getResource(this.respourceAPI).subscribe((/**
         * @param {?} resource
         * @return {?}
         */
        (resource) => {
            this.resource = resource;
        }));
        if (this.allowRowSelection) {
            this.defaultColDef = {
                headerCheckboxSelection: isFirstColumn,
                checkboxSelection: isFirstColumn,
            };
        }
        this.gridEventSubscription = this.commonServiceEvent.gridEvent
            .subscribe((/**
         * @param {?} gridRequestEvent
         * @return {?}
         */
        (gridRequestEvent) => {
            switch (gridRequestEvent.eventtype) {
                case EventType.RELOAD:
                    this.gridRequestCall(gridRequestEvent.gridConfiguration);
                    break;
                default:
                    break;
            }
        }));
    }
    /**
     * @return {?}
     */
    onScroll() {
        console.log('scrolled!!');
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.calcStyle();
        console.log(this.field);
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        //this.gridid = '';
    }
    /**
     * @param {?} params
     * @return {?}
     */
    onGridReady(params) {
        this.gridApi = params.api;
        this.gridColumnApi = params.columnApi;
        this.gridService.getData(this.gridRequest).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            this.gridOptions.api.setColumnDefs(this.gridOptions.columnDefs);
            this.gridOptions.rowData = response._embedded[this.node];
            //// this.gridId = (response.additionalParams && response.additionalParams['gridId']) ? response.additionalParams['gridId'] : this.gridId;
            this.gridOptions.api.setRowData(this.gridOptions.rowData);
            this.additionalParams.totalCount = response.total;
            this.additionalParams.pageSize = response.count;
            this.links = response._links;
            //// this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
            this.changeDetecorRef.markForCheck();
            if (this.sharedParameter && response[this.sharedParameter]) {
                this.label = (response[this.sharedParameter].label) ?
                    response[this.sharedParameter].label : this.label;
            }
            params.api.sizeColumnsToFit();
            setTimeout((/**
             * @return {?}
             */
            () => {
                params.api.resetRowHeights();
            }), 500);
        }));
    }
    /**
     * @param {?} column
     * @return {?}
     */
    columnSelection(column) {
        this.gridColumnApi.setColumnVisible(column.field, column.hide);
        column.hide = !column.hide;
    }
    /**
     * @param {?} params
     * @return {?}
     */
    onFirstDataRendered(params) {
        params.api.sizeColumnsToFit();
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onSelectionChanged(event) {
        /** @type {?} */
        const row = event.api.getSelectedNodes();
        this.commonServiceEvent.gridSelectedRow(row);
        /** @type {?} */
        const arg = {
            eventtype: EventType.SELECTION
        };
        this.gridEvent.emit(arg);
    }
    /**
     * @param {?} column
     * @param {?} key
     * @return {?}
     */
    pinSelection(column, key) {
        this.gridColumnApi.setColumnPinned(column.field, key);
        column.pinned = key;
    }
    /**
     * @param {?} parms
     * @return {?}
     */
    onFilterChanged(parms) {
        if (!this.allowServerSideFilter) {
            return;
        }
        /** @type {?} */
        const filterManager = parms.api.filterManager.allFilters;
        /** @type {?} */
        const columns = Object.keys(filterManager);
        /** @type {?} */
        let filterQuery = new HttpParams();
        if (columns.length > 0) {
            // tslint:disable-next-line: prefer-for-of
            for (let i = 0; i < columns.length; i++) {
                /** @type {?} */
                const filterVal = filterManager[columns[i]].filterPromise.resolution.getModel();
                if (filterVal && filterVal.filter && filterVal.filter !== '') {
                    filterQuery = filterQuery.append(columns[i], filterVal.filter);
                }
            }
            // // const queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            // // queryKeys.forEach((key) => {
            // //   if (key.indexOf('|^|filter') < 0) {
            // //     const value = this.gridRequest.params.get(key);
            // //     filterQuery = filterQuery.append(key, value);
            // //   }
            // // });
            this.gridUpdateRequestCall(this.gridRequest);
        }
    }
    /**
     * @param {?} parms
     * @return {?}
     */
    onFilterModified(parms) {
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onColumnResized(event) {
        if (event.finished) {
            this.gridApi.resetRowHeights();
        }
    }
    /**
     * @param {?} parms
     * @return {?}
     */
    onSortChanged(parms) {
        if (!this.allowServerSideSort) {
            return;
        }
        /** @type {?} */
        const sortinManager = parms.api.getSortModel();
        if (sortinManager.length > 0) {
            /** @type {?} */
            let filterQuery = new HttpParams();
            filterQuery = filterQuery.append('_sort=', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
            /** @type {?} */
            const queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            (key) => {
                if (key.indexOf('_sort') < 0) {
                    /** @type {?} */
                    const value = this.gridRequest.params.get(key);
                    filterQuery = filterQuery.append(key, value);
                }
            }));
            this.gridRequest.params = filterQuery;
            this.gridUpdateRequestCall(this.gridRequest);
        }
    }
    /**
     * @param {?} colDef
     * @return {?}
     */
    processColumnVisibiltyState(colDef) {
        /** @type {?} */
        const options = [];
        colDef.forEach((/**
         * @param {?} col
         * @return {?}
         */
        (col) => {
            /** @type {?} */
            const option = { value: '' };
            option.value = col.field,
                option.label = col.headerName;
            if (!col.hide) {
                this.visibilitySelected.push(col.field);
            }
            options.push(option);
        }));
        return options;
    }
    /**
     * @return {?}
     */
    generatePdf() {
        /** @type {?} */
        let keysArray = [];
        this.gridOptions.columnDefs.forEach((/**
         * @param {?} column
         * @return {?}
         */
        (column) => {
            keysArray.push(column['field']);
        }));
        /** @type {?} */
        let documentDefinition = {
            content: [
                {
                    layout: 'lightHorizontalLines',
                    // optional
                    table: {
                        // headers are automatically repeated if the table spans over multiple pages
                        // you can declare how many rows should be treated as headers
                        headerRows: 1,
                        //  widths: [ '*', 'auto', 100, '*' ],
                        body: []
                    }
                }
            ],
            styles: {
                footerStyle: {
                    fontSize: 10,
                    bold: true,
                    margin: [40, 0, 0, 0]
                },
                header: {
                    fontSize: 20,
                    bold: true,
                    margin: [40, 20, 0, 0]
                }
            }
        };
        documentDefinition.content[0].table.body.push(keysArray);
        for (let i = 0; i < this.gridOptions.rowData.length; i++) {
            /** @type {?} */
            const row = [];
            for (let j = 0; j < keysArray.length; j++) {
                /** @type {?} */
                const key = keysArray[j];
                row.push(this.gridOptions.rowData[i][key]);
            }
            documentDefinition.content[0].table.body.push(row);
        }
        //const documentDefinition = { content: 'This is an sample PDF printed with pdfMake' };
        /** @type {?} */
        const tableLayouts = {
            exampleLayout: {
                hLineWidth: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    if (i === 0 || i === node.table.body.length) {
                        return 0;
                    }
                    return (i === node.table.headerRows) ? 2 : 1;
                }),
                vLineWidth: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    return (i === 0 || i === node.table.widths.length) ? 2 : 1;
                }),
                hLineColor: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    return (i === 0 || i === node.table.body.length) ? 'black' : 'gray';
                }),
                paddingLeft: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    return (i === 0 || i === node.table.widths.length) ? 'black' : 'gray';
                }),
                paddingRight: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                (i, node) => {
                    return (i === node.table.widths.length - 1) ? 0 : 8;
                })
            }
        };
        this.pdfMake.createPdf(documentDefinition, tableLayouts).open();
    }
}
GridComponent.decorators = [
    { type: Component, args: [{
                selector: 'assureclaims-common-grid',
                template: "<div class=\"row mb-4\">\r\n  <div class=\"col-12 mb-4\">\r\n    <div class=\"card\">\r\n      <div class=\"card-body\">\r\n        <div class=\"paginator-container\" #assuregrid>\r\n          <div className=\"test-case\" id=\"fillParent-size\" class=\"outer-div\">\r\n            <dxc-box size=\"fillParent\" margin=\"\" padding=\"\">\r\n              <!-- <dxc-box size=\"fitcontent\" margin=\"small\" shadowDepth=2 style=\"background-color: #617888 !Important;\r\n        /* width: 50%; */\r\n        display: flex;\r\n        margin-top: 5px;\r\n        margin-bottom: 5px;\r\n        margin-right: 0px;\">\r\n\r\n      </dxc-box> -->\r\n              <div [style.width.px]=\"searchBoxWidth\">\r\n                <assureclaims-common-search [widthcontent]=\"searchBoxWidth\" [filterList]=\"gridOptions?.columnDefs\"\r\n                  (resultSet)=\"searchCall($event)\" (searchEvent)=\"searchChange($event)\">\r\n                </assureclaims-common-search>\r\n              </div>\r\n              <div [style.width.px]=\"paginatorWidth\">\r\n\r\n                <assureclaims-common-paginator *ngIf=\"allowPaging && displayPanel\"\r\n                  [totalItems]=\"additionalParams.totalCount\" [itemsPerPage]=\"additionalParams.pageSize\"\r\n                  [currentPage]=\"page\" (nextFunction)=\"pagingCall($event,  pagingAction.Next)\"\r\n                  (prevFunction)=\"pagingCall($event, pagingAction.Prev)\"\r\n                  (firstFunction)=\"pagingCall($event,  pagingAction.First)\"\r\n                  (lastFunction)=\"pagingCall($event,  pagingAction.Last)\" [paginationActions]=\"paginationActions\" style=\"display: flex;\r\n      /* width: 40%; */\r\n      margin-top: 7px;\r\n      margin-bottom: 5px;\r\n      margin-right: 0px;\r\n      margin-left: 0; float: right;\">\r\n                </assureclaims-common-paginator>\r\n\r\n              </div>\r\n\r\n              <div [hidden]=\"!displayPanel\" role=\"refresh\" matTooltip=\"resource?.reload\" class=\"bar-icon\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px; position: inherit;\">\r\n                <a target=\"_self\" (click)=\"gridActionChange(gridAction.REFRESH)\">\r\n                  <img mat-button class=\"prefixElement image-icon\" src=\"../assets/images/refresh-black-18dp.svg\" />\r\n                </a>\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"setting\" class=\"bar-icon2\" matTooltip=\"resource?.setting\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px;position: inherit;\">\r\n                <a target=\"_self\" [matMenuTriggerFor]=\"gridaction\">\r\n                  <img mat-button class=\"prefixElement image-icon\" src=\"../assets/images/settings-black-18dp (1).svg\" />\r\n                </a>\r\n                <mat-menu #gridaction=\"matMenu\">\r\n                  <ng-container *ngFor=\"let action of gridActionOptions\">\r\n                    <ng-template *ngIf=\"action.triggerFor;then showBlock; else notShowBlock\">\r\n                    </ng-template>\r\n                    <ng-template #showBlock>\r\n                      <dxc-select (valueChange)=\"visibilityChange($event)\" [(value)]=\"visibilitySelected\"\r\n                        multiple=\"true\" size=\"small\" label=\"\" [options]=\"columnVisibiltyOptions\"></dxc-select>\r\n                    </ng-template>\r\n                    <ng-template #notShowBlock>\r\n                      <span mat-menu-item (click)=\"gridActionChange(action.value)\" *ngIf=\"!action.hide\">\r\n                        <mat-icon aria-hidden=\"false\" aria-label=\"action.label\">{{action.iconName}}</mat-icon>\r\n                        {{action.label}}\r\n                      </span>\r\n                    </ng-template>\r\n                  </ng-container>\r\n                </mat-menu>\r\n              </div>\r\n              <div [hidden]=\"displayPanel\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      margin-top: 20px;position: inherit;\">\r\n                <span (click)=\"openPanel()\">\r\n                  <a target=\"_self\">\r\n                    <span class=\"material-icons\">\r\n                      keyboard_backspace\r\n                    </span>\r\n                  </a>\r\n                </span>\r\n              </div>\r\n            </dxc-box>\r\n          </div>\r\n          <ag-grid-angular #agGrid style=\"width: 100%; height: 400px;\" id=\"myGrid\" class=\"ag-theme-balham\"\r\n            [gridOptions]=\"gridOptions\" (gridReady)=\"onGridReady($event)\" (columnResized)=\"onColumnResized($event)\"\r\n            (filterChanged)=\"onFilterChanged($event)\" (sortChanged)=\"onSortChanged($event)\"\r\n            (filterModified)=\"onFilterModified($event);\" [frameworkComponents]=\"frameworkComponents\"\r\n            [components]=\"components\" (selectionChanged)=\"onSelectionChanged($event)\" [rowSelection]=\"rowSelection\"\r\n            [defaultColDef]=\"defaultColDef\" (firstDataRendered)=\"onFirstDataRendered($event)\" [floatingFilter]=\"false\">\r\n          </ag-grid-angular>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n<!-- <div class=\"search-results\" infiniteScroll [infiniteScrollDistance]=\"2\" [infiniteScrollThrottle]=\"50\"\r\n  (scrolled)=\"onScroll()\">\r\n  <mat-card *ngFor=\"let row of gridOptions.rowData;\">\r\n    <mat-card-content>\r\n      <h2 class=\"example-h2\" *ngFor=\"let col of this.gridOptions.columnDefs\">{{col?.headerName}}:\r\n        {{row[col?.headerName]}}</h2>\r\n    </mat-card-content>\r\n  </mat-card>\r\n</div> -->\r\n\r\n\r\n\r\n\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalVisibilityOpen\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"gridColumnModalVisibilityClose()\">\r\n  <h3 matSubheader>{{resource?.columndisplaylabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columndisplaysave\">\r\n    <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <dxc-checkbox [(checked)]=\"!column.hide\" [label]=\"column.headerName\" labelPosition=\"after\"\r\n        (checkedChange)=\"columnSelection(column)\">\r\n      </dxc-checkbox>\r\n      <mat-label>{{column.headerName}}</mat-label>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalOpen\" isCloseVisible=\"true\" (onCloseClick)=\"gridColumnModalClose()\">\r\n  <h3 matSubheader>{{resource?.columneditlabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columneditsave\">\r\n    <!-- <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a> -->\r\n    <assureclaims-common-button iconname=\"save\" (onclick)=\"saveState()\"></assureclaims-common-button>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <mat-form-field class=\"example-full-width\">\r\n        <mat-label>{{column.headerName}}</mat-label>\r\n        <input matInput placeholder=\"column.headerName\" [(ngModel)]=\"column.headerName\" (blur)=\"onHeaderChange(column)\">\r\n      </mat-form-field>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                styles: [".outer-div{background-color:#fff!important}.box-height{height:50px}.search-box{background-color:#617888!important;margin:2px}.paginator{float:right;position:absolute;right:4%}.bar-icon{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:4%;top:3%}.bar-icon2{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:2%;top:3%}.image-icon{display:block;margin-left:18px}dxc-paginator::ng-deep .paginator-container{display:-webkit-box;display:flex;height:50px;background-color:#d1d9e0!important}dxc-paginator::ng-deep .paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}dxc-paginator::ng-deep .labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:12px}dxc-paginator::ng-deep .mat-flat-button{padding:8px;min-width:calc(100% - 22px);border-radius:4px;width:100%;line-height:14px;font-size:8px;font-weight:500;white-space:normal;letter-spacing:1px}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}.nameSearch{width:100%;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;background:0 0;outline:initial!important;border-radius:15px;line-height:1;border:1px solid #8f8f8f;color:#3a3a3a;height:initial}.card{border:initial;background:#fff;border-radius:.75rem;box-shadow:0 1px 15px rgba(0,0,0,.04),0 1px 6px rgba(0,0,0,.04)}.buttonHover{background-color:rgba(60,64,67,.08);border-radius:50%;padding:8px;outline:0}.numbers{background-color:rgba(60,64,67,.08);border-radius:4px;height:36px;min-width:80px;outline:0}"]
            }] }
];
/** @nocollapse */
GridComponent.ctorParameters = () => [
    { type: GridService },
    { type: Helper },
    { type: ResizeService },
    { type: ChangeDetectorRef }
];
GridComponent.propDecorators = {
    field: [{ type: ViewChild, args: ['assuregrid', { read: ElementRef, static: false },] }],
    gridId: [{ type: Input, args: ['gridid',] }],
    gridRequest: [{ type: Input, args: ['gridrequest',] }],
    respourceAPI: [{ type: Input, args: ['resource',] }],
    gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
    allowPaging: [{ type: Input, args: ['paging',] }],
    allowServerSideFilter: [{ type: Input, args: ['serversidefilter',] }],
    allowCleintSideFilter: [{ type: Input, args: ['clientsidefilter',] }],
    allowServerSideSort: [{ type: Input, args: ['serversidesort',] }],
    allowClientSideSort: [{ type: Input, args: ['clientsidesort',] }],
    allowRowSelection: [{ type: Input, args: ['allowrowselection',] }],
    rowSelection: [{ type: Input, args: ['rowselection',] }],
    width: [{ type: Input, args: ['width',] }],
    label: [{ type: Input, args: ['label',] }],
    sharedParameter: [{ type: Input, args: ['sharedparameter',] }],
    node: [{ type: Input }],
    gridEvent: [{ type: Output, args: ['gridEvent',] }]
};
if (false) {
    /** @type {?} */
    GridComponent.prototype.field;
    /** @type {?} */
    GridComponent.prototype.gridApi;
    /** @type {?} */
    GridComponent.prototype.gridColumnApi;
    /** @type {?} */
    GridComponent.prototype.page;
    /** @type {?} */
    GridComponent.prototype.frameworkComponents;
    /** @type {?} */
    GridComponent.prototype.components;
    /** @type {?} */
    GridComponent.prototype.showmenu;
    /** @type {?} */
    GridComponent.prototype.toggle;
    /** @type {?} */
    GridComponent.prototype.gridOptions;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.watcherSubscription;
    /** @type {?} */
    GridComponent.prototype.gridEventSubscription;
    /** @type {?} */
    GridComponent.prototype.additionalParams;
    /** @type {?} */
    GridComponent.prototype.checked;
    /** @type {?} */
    GridComponent.prototype.paginationActions;
    /** @type {?} */
    GridComponent.prototype.visibilitySelected;
    /** @type {?} */
    GridComponent.prototype.actionSelected;
    /** @type {?} */
    GridComponent.prototype.columnVisibiltyOptions;
    /** @type {?} */
    GridComponent.prototype.gridActionOptions;
    /** @type {?} */
    GridComponent.prototype.gridColumnModalOpen;
    /** @type {?} */
    GridComponent.prototype.gridColumnModalVisibilityOpen;
    /** @type {?} */
    GridComponent.prototype.gridAction;
    /** @type {?} */
    GridComponent.prototype.pdfMake;
    /** @type {?} */
    GridComponent.prototype.resource;
    /** @type {?} */
    GridComponent.prototype.searchBoxWidth;
    /** @type {?} */
    GridComponent.prototype.paginatorWidth;
    /** @type {?} */
    GridComponent.prototype.defaultColDef;
    /** @type {?} */
    GridComponent.prototype.displayPanel;
    /** @type {?} */
    GridComponent.prototype.links;
    /** @type {?} */
    GridComponent.prototype.hideGridSection;
    /** @type {?} */
    GridComponent.prototype.pagingAction;
    /** @type {?} */
    GridComponent.prototype.gridId;
    /** @type {?} */
    GridComponent.prototype.gridRequest;
    /** @type {?} */
    GridComponent.prototype.respourceAPI;
    /** @type {?} */
    GridComponent.prototype.gridStateRequest;
    /** @type {?} */
    GridComponent.prototype.allowPaging;
    /** @type {?} */
    GridComponent.prototype.allowServerSideFilter;
    /** @type {?} */
    GridComponent.prototype.allowCleintSideFilter;
    /** @type {?} */
    GridComponent.prototype.allowServerSideSort;
    /** @type {?} */
    GridComponent.prototype.allowClientSideSort;
    /** @type {?} */
    GridComponent.prototype.allowRowSelection;
    /** @type {?} */
    GridComponent.prototype.rowSelection;
    /** @type {?} */
    GridComponent.prototype.width;
    /** @type {?} */
    GridComponent.prototype.label;
    /** @type {?} */
    GridComponent.prototype.sharedParameter;
    /** @type {?} */
    GridComponent.prototype.node;
    /** @type {?} */
    GridComponent.prototype.gridEvent;
    /** @type {?} */
    GridComponent.prototype.inputValue;
    /** @type {?} */
    GridComponent.prototype.searchChange;
    /** @type {?} */
    GridComponent.prototype.openPanel;
    /** @type {?} */
    GridComponent.prototype.saveState;
    /** @type {?} */
    GridComponent.prototype.restorestate;
    /** @type {?} */
    GridComponent.prototype.onHeaderChange;
    /** @type {?} */
    GridComponent.prototype.pagingCall;
    /** @type {?} */
    GridComponent.prototype.searchCall;
    /** @type {?} */
    GridComponent.prototype.visibilityChange;
    /** @type {?} */
    GridComponent.prototype.gridActionChange;
    /** @type {?} */
    GridComponent.prototype.exportXLSX;
    /** @type {?} */
    GridComponent.prototype.gridColumnModalClose;
    /** @type {?} */
    GridComponent.prototype.gridColumnModalVisibilityClose;
    /** @type {?} */
    GridComponent.prototype.pdfExport;
    /** @type {?} */
    GridComponent.prototype.downloadPDF;
    /** @type {?} */
    GridComponent.prototype.getColumnHeaders;
    /** @type {?} */
    GridComponent.prototype.getData;
    /** @type {?} */
    GridComponent.prototype.formatRowAsPdf;
    /** @type {?} */
    GridComponent.prototype.prepareAsPdf;
    /** @type {?} */
    GridComponent.prototype.calculatePdfHeaderWidths;
    /** @type {?} */
    GridComponent.prototype.exporterFieldCallback;
    /** @type {?} */
    GridComponent.prototype.formatFieldAsPdfString;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.gridUpdateRequestCall;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.gridRequestCall;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.nextRecord;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.calcStyle;
    /** @type {?} */
    GridComponent.prototype.gridEventCall;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.gridService;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.commonServiceEvent;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.resizeService;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.changeDetecorRef;
}
/**
 * @param {?} params
 * @return {?}
 */
function SimpleCellRenderer(params) {
    /** @type {?} */
    const eDiv = document.createElement('div');
    eDiv.innerHTML = '<span class="my-css-class"><b><a class="btn-simple">' + params.data[params.colDef.field] + '</a ></b></span>';
    /** @type {?} */
    const eButton = eDiv.querySelectorAll('.btn-simple')[0];
    eButton.addEventListener('click', (/**
     * @return {?}
     */
    () => {
        params.context.componentParent.gridEventCall(params.colDef, params.data, 'click');
    }));
    return eDiv;
}
/**
 * @param {?} originalColumnState
 * @param {?} columnState
 * @param {?} sortState
 * @return {?}
 */
function buildColumnState(originalColumnState, columnState, sortState) {
    /** @type {?} */
    let colDef = Immutable.List([]);
    for (let i = 0; i < columnState.length; i++) {
        /** @type {?} */
        const column = originalColumnState.filter((/**
         * @param {?} x
         * @return {?}
         */
        x => x.field === columnState[i].colId))[0];
        if (column) {
            colDef = colDef.push({
                colId: columnState[i].colId,
                headerName: column.headerName ? column.headerName.replace(':', '') : '',
                field: columnState[i].colId,
                minWidth: column.minWidth,
                width: columnState[i].width,
                filter: column.filter,
                hide: columnState[i].hide,
                cellRenderer: column.cellRenderer,
                filterParams: column.filterParams,
                suppressFilter: column.suppressFilter,
                sortable: column.sortable,
                autoHeight: column.autoHeight,
                cellClass: column.cellClass,
                draggable: column.draggable,
                resizeable: column.resizeable,
                pinned: columnState[i].pinned
            });
        }
    }
    return colDef;
}
/**
 * @param {?} params
 * @return {?}
 */
function exportToColumn(params) {
    if (params.column.colDef.exportToCol) {
        /** @type {?} */
        let val = '';
        params.column.colDef.exportToCol.forEach((/**
         * @param {?} column
         * @return {?}
         */
        (column) => {
            val += params.node.data[column.name] ? params.node.data[column.name] : '';
        }));
        return val;
    }
    else {
        return params.value;
    }
}
/**
 * @param {?} params
 * @return {?}
 */
function isFirstColumn(params) {
    /** @type {?} */
    const displayedColumns = params.columnApi.getAllDisplayedColumns();
    /** @type {?} */
    const thisIsFirstColumn = displayedColumns[0] === params.column;
    return thisIsFirstColumn;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9ncmlkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUMzRCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sY0FBYyxDQUFDO0FBQzVDLE9BQU8sRUFDTCxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQzlDLHVCQUF1QixFQUFFLGlCQUFpQixFQUFzQixTQUFTLEVBQUUsVUFBVSxFQUN0RixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEtBQUssU0FBUyxNQUFNLFdBQVcsQ0FBQztBQUV2QyxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sWUFBWSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxrQ0FBa0MsQ0FBQztBQUMvRCxPQUFPLEVBQ1UsU0FBUyxFQUNiLGdCQUFnQixFQUM1QixNQUFNLDhCQUE4QixDQUFDO0FBQ3RDLE9BQU8sRUFBWSxPQUFPLEVBQWdDLE1BQU0sMENBQTBDLENBQUM7QUFDM0csT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDeEUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBRW5ELE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUVsRCxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFDbkUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUsTUFBTSxvQkFBb0IsQ0FBQztBQUN4RCxPQUFPLE9BQU8sTUFBTSx1QkFBdUIsQ0FBQztBQUM1QyxPQUFPLFFBQVEsTUFBTSx5QkFBeUIsQ0FBQztBQUMvQyxPQUFPLENBQUMsR0FBRyxHQUFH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QUFNLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxXQUFXLENBQUMsT0FBTzs7OztRQUFDLENBQUMsTUFBTSxFQUFFLEVBQUU7WUFDbEQsR0FBRyxJQUFJLE1BQU0sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsQ0FBQyxFQUFFLENBQUM7UUFDNUUsQ0FBQyxFQUFDLENBQUM7UUFDSCxPQUFPLEdBQUcsQ0FBQztLQUNaO1NBQU07UUFDTCxPQUFPLE1BQU0sQ0FBQyxLQUFLLENBQUM7S0FDckI7QUFDSCxDQUFDOzs7OztBQUVELFNBQVMsYUFBYSxDQUFDLE1BQU07O1VBQ3JCLGdCQUFnQixHQUFHLE1BQU0sQ0FBQyxTQUFTLENBQUMsc0JBQXNCLEVBQUU7O1VBQzVELGlCQUFpQixHQUFHLGdCQUFnQixDQUFDLENBQUMsQ0FBQyxLQUFLLE1BQU0sQ0FBQyxNQUFNO0lBQy9ELE9BQU8saUJBQWlCLENBQUM7QUFDM0IsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IFJlc2l6ZVNlcnZpY2UgfSBmcm9tICcuLy4uL3NpemUtZGV0ZWN0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IFBhZ2luZ0FjdGlvbiB9IGZyb20gJy4vZ3JpZGFjdGlvbic7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlcixcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSwgQ2hhbmdlRGV0ZWN0b3JSZWYsIE9uQ2hhbmdlcywgRG9DaGVjaywgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBBZnRlclZpZXdJbml0XHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCAqIGFzIEltbXV0YWJsZSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBTdWJzY3JpcHRpb24gfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgc2F2ZUFzIH0gZnJvbSAnZmlsZS1zYXZlcic7XHJcbmltcG9ydCB7IEdyaWRTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UnO1xyXG5pbXBvcnQge1xyXG4gIElFdmVudFJlcXVlc3QsIEV2ZW50VHlwZSwgSUV2ZW50UmVzcG9uc2UsXHJcbiAgSVJlc291cmNlLCBSb3dTZWxlY3Rpb25UeXBlXHJcbn0gZnJvbSAnLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kLCBJUmVzcG9uc2UsIElBZGRpdGlvbmFsUGFyYW1zIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENlbGxyZW5kZXJDb21wb25lbnQgfSBmcm9tICcuL2NlbGxyZW5kZXIvY2VsbHJlbmRlci5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcclxuaW1wb3J0IHsgR3JpZE9wdGlvbnMsIENvbERlZiwgTW9kdWxlIH0gZnJvbSAnYWctZ3JpZC1jb21tdW5pdHknO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJRmlsdGVyIH0gZnJvbSAnLi4vc2VhcmNoL3NlYXJjaC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBFQWN0aW9uIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IGdyaWRhY3Rpb24sIEFjdGlvbiB9IGZyb20gJy4uL2dyaWQvZ3JpZGFjdGlvbic7XHJcbmltcG9ydCBwZGZNYWtlIGZyb20gJ3BkZm1ha2UvYnVpbGQvcGRmbWFrZSc7XHJcbmltcG9ydCBwZGZGb250cyBmcm9tICdwZGZtYWtlL2J1aWxkL3Zmc19mb250cyc7XHJcbnBkZk1ha2UudmZzID0gcGRmRm9udHMucGRmTWFrZS52ZnM7XHJcbmltcG9ydCAqIGFzIFhMU1ggZnJvbSAneGxzeCc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgZGVsYXkgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tZ3JpZCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2dyaWQuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2dyaWQuY29tcG9uZW50LnNjc3MnXSxcclxuICBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5Lk9uUHVzaFxyXG59KVxyXG5leHBvcnQgY2xhc3MgR3JpZENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50cyBBZnRlclZpZXdJbml0IHtcclxuICBAVmlld0NoaWxkKCdhc3N1cmVncmlkJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGZpZWxkOiBFbGVtZW50UmVmO1xyXG5cclxuICBncmlkQXBpO1xyXG4gIGdyaWRDb2x1bW5BcGk7XHJcbiAgcGFnZSA9IDE7XHJcbiAgZnJhbWV3b3JrQ29tcG9uZW50cyA9IHsgY2VsbFJlbmRlcmVyOiBDZWxscmVuZGVyQ29tcG9uZW50IH07XHJcbiAgY29tcG9uZW50cyA9IHsgc2ltcGxlQ2VsbFJlbmRlcmVyOiBTaW1wbGVDZWxsUmVuZGVyZXIgfTtcclxuICBzaG93bWVudSA9IGZhbHNlO1xyXG4gIHRvZ2dsZSA9IEltbXV0YWJsZS5NYXAoe30pO1xyXG4gIGdyaWRPcHRpb25zOiBHcmlkT3B0aW9ucztcclxuICBwcml2YXRlIHdhdGNoZXJTdWJzY3JpcHRpb247XHJcbiAgZ3JpZEV2ZW50U3Vic2NyaXB0aW9uOiBTdWJzY3JpcHRpb247XHJcbiAgYWRkaXRpb25hbFBhcmFtczogSUFkZGl0aW9uYWxQYXJhbXMgPSB7IGdyaWRJZDogJycsIHRvdGFsQ291bnQ6IC0xLCBwYWdlU2l6ZTogMCB9O1xyXG4gIGNoZWNrZWQgPSB0cnVlO1xyXG4gIHBhZ2luYXRpb25BY3Rpb25zOiBBcnJheTxzdHJpbmc+ID0gWydwcmV2JywgJ25leHQnLCAnZmlyc3QnLCAnbGFzdCddO1xyXG4gIHZpc2liaWxpdHlTZWxlY3RlZCA9IFtdO1xyXG4gIGFjdGlvblNlbGVjdGVkID0gJyc7XHJcbiAgY29sdW1uVmlzaWJpbHR5T3B0aW9uczogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9W107XHJcbiAgZ3JpZEFjdGlvbk9wdGlvbnMgPSBncmlkYWN0aW9uO1xyXG4gIGdyaWRDb2x1bW5Nb2RhbE9wZW4gPSBmYWxzZTtcclxuICBncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbiA9IGZhbHNlO1xyXG4gIGdyaWRBY3Rpb24gPSBBY3Rpb247XHJcbiAgcGRmTWFrZSA9IHBkZk1ha2U7XHJcbiAgcmVzb3VyY2U6IElSZXNvdXJjZTtcclxuICBzZWFyY2hCb3hXaWR0aCA9IDA7XHJcbiAgcGFnaW5hdG9yV2lkdGggPSAzNTA7XHJcbiAgZGVmYXVsdENvbERlZjtcclxuICBkaXNwbGF5UGFuZWwgPSB0cnVlO1xyXG4gIGxpbmtzOiBhbnk7XHJcbiAgaGlkZUdyaWRTZWN0aW9uID0gZmFsc2U7XHJcbiAgcGFnaW5nQWN0aW9uID0gUGFnaW5nQWN0aW9uO1xyXG4gIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8taW5wdXQtcmVuYW1lXHJcbiAgQElucHV0KCdncmlkaWQnKSBncmlkSWQ6IHN0cmluZztcclxuICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLWlucHV0LXJlbmFtZVxyXG4gIEBJbnB1dCgnZ3JpZHJlcXVlc3QnKSBncmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZScpIHJlc3BvdXJjZUFQSTogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdncmlkc3RhdGVyZXF1ZXN0JykgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdwYWdpbmcnKSBhbGxvd1BhZ2luZyA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnc2VydmVyc2lkZWZpbHRlcicpIGFsbG93U2VydmVyU2lkZUZpbHRlciA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnY2xpZW50c2lkZWZpbHRlcicpIGFsbG93Q2xlaW50U2lkZUZpbHRlciA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnc2VydmVyc2lkZXNvcnQnKSBhbGxvd1NlcnZlclNpZGVTb3J0ID0gZmFsc2U7XHJcbiAgQElucHV0KCdjbGllbnRzaWRlc29ydCcpIGFsbG93Q2xpZW50U2lkZVNvcnQgPSBmYWxzZTtcclxuICBASW5wdXQoJ2FsbG93cm93c2VsZWN0aW9uJykgYWxsb3dSb3dTZWxlY3Rpb24gPSBmYWxzZTtcclxuICBASW5wdXQoJ3Jvd3NlbGVjdGlvbicpIHJvd1NlbGVjdGlvbiA9IFJvd1NlbGVjdGlvblR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnd2lkdGgnKSB3aWR0aCA9IDA7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsID0gJyc7XHJcbiAgQElucHV0KCdzaGFyZWRwYXJhbWV0ZXInKSBzaGFyZWRQYXJhbWV0ZXIgPSAnJztcclxuICBASW5wdXQoKSBub2RlID0gJyc7XHJcbiAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1vdXRwdXQtcmVuYW1lXHJcbiAgQE91dHB1dCgnZ3JpZEV2ZW50JykgZ3JpZEV2ZW50OiBFdmVudEVtaXR0ZXI8SUV2ZW50UmVzcG9uc2U+ID0gbmV3IEV2ZW50RW1pdHRlcjxJRXZlbnRSZXNwb25zZT4oKTtcclxuICBpbnB1dFZhbHVlID0gJyc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSBncmlkU2VydmljZTogR3JpZFNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbW1vblNlcnZpY2VFdmVudDogSGVscGVyLFxyXG4gICAgcHJpdmF0ZSByZXNpemVTZXJ2aWNlOiBSZXNpemVTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjaGFuZ2VEZXRlY29yUmVmOiBDaGFuZ2VEZXRlY3RvclJlZikge1xyXG4gICAgc3VwZXIoKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZXNpemVTZXJ2aWNlLm9uUmVzaXplJFxyXG4gICAgICAucGlwZShkZWxheSgwKSlcclxuICAgICAgLnN1YnNjcmliZSh4ID0+IHtcclxuICAgICAgICBpZiAoeCA+IDIpIHtcclxuICAgICAgICAgIHRoaXMuaGlkZUdyaWRTZWN0aW9uID0gZmFsc2U7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuaGlkZUdyaWRTZWN0aW9uID0gdHJ1ZTtcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucyA9IHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmxvYWRHcmlkT3B0aW9ucyh0aGlzKTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0U3RhdGUodGhpcy5ncmlkU3RhdGVSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyA9IEpTT04ucGFyc2UocmVzcG9uc2UpLmNvbHVtbnM7XHJcbiAgICAgIHRoaXMuY29sdW1uVmlzaWJpbHR5T3B0aW9ucyA9XHJcbiAgICAgICAgdGhpcy5wcm9jZXNzQ29sdW1uVmlzaWJpbHR5U3RhdGUodGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzKTtcclxuICAgICAgaWYgKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YS5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Q29sdW1uRGVmcyh0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuXHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLmdldFJlc291cmNlKHRoaXMucmVzcG91cmNlQVBJKS5zdWJzY3JpYmUoKHJlc291cmNlOiBJUmVzb3VyY2UpID0+IHtcclxuICAgICAgdGhpcy5yZXNvdXJjZSA9IHJlc291cmNlO1xyXG4gICAgfSk7XHJcblxyXG4gICAgaWYgKHRoaXMuYWxsb3dSb3dTZWxlY3Rpb24pIHtcclxuICAgICAgdGhpcy5kZWZhdWx0Q29sRGVmID0ge1xyXG4gICAgICAgIGhlYWRlckNoZWNrYm94U2VsZWN0aW9uOiBpc0ZpcnN0Q29sdW1uLFxyXG4gICAgICAgIGNoZWNrYm94U2VsZWN0aW9uOiBpc0ZpcnN0Q29sdW1uLFxyXG4gICAgICB9O1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuZ3JpZEV2ZW50U3Vic2NyaXB0aW9uID0gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZEV2ZW50XHJcbiAgICAgIC5zdWJzY3JpYmUoKGdyaWRSZXF1ZXN0RXZlbnQ6IElFdmVudFJlcXVlc3QpID0+IHtcclxuICAgICAgICBzd2l0Y2ggKGdyaWRSZXF1ZXN0RXZlbnQuZXZlbnR0eXBlKSB7XHJcbiAgICAgICAgICBjYXNlIEV2ZW50VHlwZS5SRUxPQUQ6XHJcbiAgICAgICAgICAgIHRoaXMuZ3JpZFJlcXVlc3RDYWxsKGdyaWRSZXF1ZXN0RXZlbnQuZ3JpZENvbmZpZ3VyYXRpb24pO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgfVxyXG5cclxuICBvblNjcm9sbCgpIHtcclxuICAgIGNvbnNvbGUubG9nKCdzY3JvbGxlZCEhJyk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgY29uc29sZS5sb2codGhpcy5maWVsZCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcygpOiB2b2lkIHtcclxuICAgIC8vdGhpcy5ncmlkaWQgPSAnJztcclxuICB9XHJcbiAgc2VhcmNoQ2hhbmdlID0gKGFjdGlvbikgPT4ge1xyXG4gICAgc3dpdGNoIChhY3Rpb24pIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLkZPQ1VTOlxyXG4gICAgICAgIHRoaXMuY2FsY1N0eWxlKGZhbHNlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9wZW5QYW5lbCA9ICgpID0+IHtcclxuICAgIHRoaXMuY2FsY1N0eWxlKHRydWUpO1xyXG4gIH1cclxuXHJcbiAgb25HcmlkUmVhZHkocGFyYW1zKSB7XHJcbiAgICB0aGlzLmdyaWRBcGkgPSBwYXJhbXMuYXBpO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpID0gcGFyYW1zLmNvbHVtbkFwaTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0RGF0YSh0aGlzLmdyaWRSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldENvbHVtbkRlZnModGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzKTtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhID0gcmVzcG9uc2UuX2VtYmVkZGVkW3RoaXMubm9kZV07XHJcbiAgICAgIC8vLy8gdGhpcy5ncmlkSWQgPSAocmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcyAmJiByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zWydncmlkSWQnXSkgPyByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zWydncmlkSWQnXSA6IHRoaXMuZ3JpZElkO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRSb3dEYXRhKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSk7XHJcbiAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy50b3RhbENvdW50ID0gcmVzcG9uc2UudG90YWw7XHJcbiAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLmNvdW50O1xyXG4gICAgICB0aGlzLmxpbmtzID0gcmVzcG9uc2UuX2xpbmtzO1xyXG4gICAgICAvLy8vIHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRBZGRpdG9uYWxQYXJhbXModGhpcy5ncmlkSWQsIHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXMpO1xyXG4gICAgICB0aGlzLmNoYW5nZURldGVjb3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICAgIGlmICh0aGlzLnNoYXJlZFBhcmFtZXRlciAmJiByZXNwb25zZVt0aGlzLnNoYXJlZFBhcmFtZXRlcl0pIHtcclxuICAgICAgICB0aGlzLmxhYmVsID0gKHJlc3BvbnNlW3RoaXMuc2hhcmVkUGFyYW1ldGVyXS5sYWJlbCkgP1xyXG4gICAgICAgICAgcmVzcG9uc2VbdGhpcy5zaGFyZWRQYXJhbWV0ZXJdLmxhYmVsIDogdGhpcy5sYWJlbDtcclxuICAgICAgfVxyXG4gICAgICBwYXJhbXMuYXBpLnNpemVDb2x1bW5zVG9GaXQoKTtcclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgcGFyYW1zLmFwaS5yZXNldFJvd0hlaWdodHMoKTtcclxuICAgICAgfSwgNTAwKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcblxyXG4gIGNvbHVtblNlbGVjdGlvbihjb2x1bW46IGFueSkge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblZpc2libGUoY29sdW1uLmZpZWxkLCBjb2x1bW4uaGlkZSk7XHJcbiAgICBjb2x1bW4uaGlkZSA9ICFjb2x1bW4uaGlkZTtcclxuICB9XHJcblxyXG4gIHNhdmVTdGF0ZSA9ICgpID0+IHtcclxuICAgIGNvbnN0IGNvbHVtblN0YXRlID0gdGhpcy5ncmlkQ29sdW1uQXBpLmdldENvbHVtblN0YXRlKCk7XHJcbiAgICBjb25zdCBzb3J0U3RhdGUgPSB0aGlzLmdyaWRBcGkuZ2V0U29ydE1vZGVsKCk7XHJcbiAgICBjb25zdCBvcmlnaW5hbENvbHVtblN0YXRlID0gdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzO1xyXG5cclxuICAgIGxldCBjb2xEZWYgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgICBjb2xEZWYgPSBidWlsZENvbHVtblN0YXRlKG9yaWdpbmFsQ29sdW1uU3RhdGUsIGNvbHVtblN0YXRlLCBzb3J0U3RhdGUpO1xyXG4gICAgdGhpcy5ncmlkU2VydmljZS5zYXZlU3RhdGUoY29sRGVmLnRvQXJyYXkoKSwgdGhpcy5ncmlkSWQpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgY29uc29sZS5sb2cocmVzcG9uc2UpO1xyXG4gICAgfSk7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uU3RhdGUoY29sRGVmKTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSBmYWxzZTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgb25GaXJzdERhdGFSZW5kZXJlZChwYXJhbXMpIHtcclxuICAgIHBhcmFtcy5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCgpO1xyXG4gIH1cclxuICBvblNlbGVjdGlvbkNoYW5nZWQoZXZlbnQpIHtcclxuICAgIGNvbnN0IHJvdyA9IGV2ZW50LmFwaS5nZXRTZWxlY3RlZE5vZGVzKCk7XHJcbiAgICB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3cocm93KTtcclxuICAgIGNvbnN0IGFyZyA9IHtcclxuICAgICAgZXZlbnR0eXBlOiBFdmVudFR5cGUuU0VMRUNUSU9OXHJcbiAgICB9O1xyXG4gICAgdGhpcy5ncmlkRXZlbnQuZW1pdChhcmcpO1xyXG4gIH1cclxuXHJcbiAgcmVzdG9yZXN0YXRlID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU2VydmljZS5yZXN0b3JlU3RhdGUodGhpcy5ncmlkSWQpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgY29uc3QgZ3JpZENvbnRleHRNZW51ID0gSW1tdXRhYmxlLk1hcChKU09OLnBhcnNlKHJlc3BvbnNlKSk7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyA9IEpTT04ucGFyc2UocmVzcG9uc2UpLmNvbHVtbnM7XHJcbiAgICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5TdGF0ZShKU09OLnBhcnNlKHJlc3BvbnNlKS5jb2x1bW5zKTtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBwaW5TZWxlY3Rpb24oY29sdW1uOiBhbnksIGtleSkge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblBpbm5lZChjb2x1bW4uZmllbGQsIGtleSk7XHJcbiAgICBjb2x1bW4ucGlubmVkID0ga2V5O1xyXG4gIH1cclxuXHJcbiAgb25IZWFkZXJDaGFuZ2UgPSAoY29sdW1uOiBhbnkpID0+IHtcclxuICAgIGNvbnN0IGNvbCA9IHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uQXBpLmdldENvbHVtbihjb2x1bW4uY29sSWQpO1xyXG5cclxuICAgIC8vIG9idGFpbiB0aGUgY29sdW1uIGRlZmluaXRpb24gZnJvbSB0aGUgY29sdW1uXHJcbiAgICBjb25zdCBjb2xEZWYgPSBjb2wuZ2V0Q29sRGVmKCk7XHJcblxyXG4gICAgLy8gdXBkYXRlIHRoZSBoZWFkZXIgbmFtZVxyXG4gICAgY29sRGVmLmhlYWRlck5hbWUgPSBjb2x1bW4uaGVhZGVyTmFtZTtcclxuXHJcbiAgICAvLyB0aGUgY29sdW1uIGlzIG5vdyB1cGRhdGVkLiB0byByZWZsZWN0IHRoZSBoZWFkZXIgY2hhbmdlLCBnZXQgdGhlIGdyaWQgcmVmcmVzaCB0aGUgaGVhZGVyXHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5yZWZyZXNoSGVhZGVyKCk7XHJcbiAgfVxyXG5cclxuICBvbkZpbHRlckNoYW5nZWQocGFybXMpIHtcclxuICAgIGlmICghdGhpcy5hbGxvd1NlcnZlclNpZGVGaWx0ZXIpIHtcclxuICAgICAgcmV0dXJuO1xyXG4gICAgfVxyXG4gICAgY29uc3QgZmlsdGVyTWFuYWdlciA9IHBhcm1zLmFwaS5maWx0ZXJNYW5hZ2VyLmFsbEZpbHRlcnM7XHJcbiAgICBjb25zdCBjb2x1bW5zOiBBcnJheTxzdHJpbmc+ID0gT2JqZWN0LmtleXMoZmlsdGVyTWFuYWdlcik7XHJcbiAgICBsZXQgZmlsdGVyUXVlcnkgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgaWYgKGNvbHVtbnMubGVuZ3RoID4gMCkge1xyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBjb2x1bW5zLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY29uc3QgZmlsdGVyVmFsID0gZmlsdGVyTWFuYWdlcltjb2x1bW5zW2ldXS5maWx0ZXJQcm9taXNlLnJlc29sdXRpb24uZ2V0TW9kZWwoKTtcclxuICAgICAgICBpZiAoZmlsdGVyVmFsICYmIGZpbHRlclZhbC5maWx0ZXIgJiYgZmlsdGVyVmFsLmZpbHRlciAhPT0gJycpIHtcclxuICAgICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKGNvbHVtbnNbaV0sIGZpbHRlclZhbC5maWx0ZXIpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgLy8gLy8gY29uc3QgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgICAgLy8gLy8gcXVlcnlLZXlzLmZvckVhY2goKGtleSkgPT4ge1xyXG4gICAgICAvLyAvLyAgIGlmIChrZXkuaW5kZXhPZignfF58ZmlsdGVyJykgPCAwKSB7XHJcbiAgICAgIC8vIC8vICAgICBjb25zdCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpO1xyXG4gICAgICAvLyAvLyAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgIC8vIC8vICAgfVxyXG4gICAgICAvLyAvLyB9KTtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvbkZpbHRlck1vZGlmaWVkKHBhcm1zKSB7XHJcbiAgfVxyXG5cclxuICBvbkNvbHVtblJlc2l6ZWQoZXZlbnQpIHtcclxuICAgIGlmIChldmVudC5maW5pc2hlZCkge1xyXG4gICAgICB0aGlzLmdyaWRBcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvblNvcnRDaGFuZ2VkKHBhcm1zKSB7XHJcbiAgICBpZiAoIXRoaXMuYWxsb3dTZXJ2ZXJTaWRlU29ydCkge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcbiAgICBjb25zdCBzb3J0aW5NYW5hZ2VyID0gcGFybXMuYXBpLmdldFNvcnRNb2RlbCgpO1xyXG4gICAgaWYgKHNvcnRpbk1hbmFnZXIubGVuZ3RoID4gMCkge1xyXG4gICAgICBsZXQgZmlsdGVyUXVlcnkgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZCgnX3NvcnQ9JywgKHNvcnRpbk1hbmFnZXJbMF0uc29ydCA9PT0gJ2Rlc2MnID8gJy0nIDogJycpICsgc29ydGluTWFuYWdlclswXS5jb2xJZCk7XHJcbiAgICAgIGNvbnN0IHF1ZXJ5S2V5cyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMua2V5cygpIDogW107XHJcbiAgICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgICBpZiAoa2V5LmluZGV4T2YoJ19zb3J0JykgPCAwKSB7XHJcbiAgICAgICAgICBjb25zdCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpO1xyXG4gICAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPSBmaWx0ZXJRdWVyeTtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwYWdpbmdDYWxsID0gKHBhZ2VOdW1iZXI6IG51bWJlciwgYWN0aW9uOiBQYWdpbmdBY3Rpb24pID0+IHtcclxuICAgIGxldCByZWNvcmRGZXRjaExpbms6IElSZXF1ZXN0ID0ge1xyXG4gICAgICB1cmw6ICcnLFxyXG4gICAgICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG4gICAgfVxyXG4gICAgc3dpdGNoIChhY3Rpb24pIHtcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5GaXJzdDpcclxuICAgICAgICByZWNvcmRGZXRjaExpbmsudXJsID0gdGhpcy5saW5rcy5maXJzdC5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLk5leHQ6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MubmV4dC5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLlByZXY6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MucHJldi5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLkxhc3Q6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MubGFzdC5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChyZWNvcmRGZXRjaExpbmsudXJsID09PSBudWxsKSB7XHJcbiAgICAgIHJldHVybjtcclxuICAgIH1cclxuICAgIHRoaXMucGFnZSA9IHBhZ2VOdW1iZXI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gcmVjb3JkRmV0Y2hMaW5rO1xyXG4gICAgdGhpcy5uZXh0UmVjb3JkKHRoaXMuZ3JpZFJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoQ2FsbCA9IChzZWFyY2hDcml0ZXJpYTogQXJyYXk8SUZpbHRlcj4pID0+IHtcclxuICAgIGlmICh0aGlzLmFsbG93Q2xlaW50U2lkZUZpbHRlcikge1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRGaWx0ZXJNb2RlbChudWxsKTtcclxuICAgICAgc2VhcmNoQ3JpdGVyaWEuZm9yRWFjaCgoY29sOiBJRmlsdGVyKSA9PiB7XHJcbiAgICAgICAgY29uc3QgZmlsdGVySW5zdGFuY2UgPSB0aGlzLmdyaWRBcGkuZ2V0RmlsdGVySW5zdGFuY2UoY29sLmZpZWxkKTtcclxuICAgICAgICBzd2l0Y2ggKGNvbC50eXBlKSB7XHJcbiAgICAgICAgICBjYXNlICdzdHJpbmcnOlxyXG4gICAgICAgICAgICBmaWx0ZXJJbnN0YW5jZS5zZXRNb2RlbCh7IHR5cGU6ICdjb25zdGFpbnMnLCBmaWx0ZXI6IGNvbC52YWx1ZSB9KTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICdudW1iZXInOlxyXG4gICAgICAgICAgICBmaWx0ZXJJbnN0YW5jZS5zZXRNb2RlbCh7IHR5cGU6ICdlcXVhbHMnLCBmaWx0ZXI6IGNvbC52YWx1ZSB9KTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgICBmaWx0ZXJJbnN0YW5jZS5zZXRNb2RlbCh7IHR5cGU6ICdjb25zdGFpbnMnLCBmaWx0ZXI6IGNvbC52YWx1ZSB9KTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGZpbHRlckluc3RhbmNlLmFwcGx5TW9kZWwoKTtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZ3JpZEFwaS5vbkZpbHRlckNoYW5nZWQoKTtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5hbGxvd1NlcnZlclNpZGVGaWx0ZXIpIHtcclxuICAgICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgICAgaWYgKHNlYXJjaENyaXRlcmlhLmxlbmd0aCA+IDApIHtcclxuICAgICAgICBzZWFyY2hDcml0ZXJpYS5mb3JFYWNoKGZpbHRlciA9PiB7XHJcbiAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChmaWx0ZXIuZmllbGQsIGZpbHRlci52YWx1ZSk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgICAgLy8gLy8gY29uc3QgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgICAgLy8gLy8gcXVlcnlLZXlzLmZvckVhY2goKGtleSkgPT4ge1xyXG4gICAgICAvLyAvLyAgIGlmIChrZXkuaW5kZXhPZignfF58ZmlsdGVyJykgPCAwKSB7XHJcbiAgICAgIC8vIC8vICAgICBjb25zdCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpO1xyXG4gICAgICAvLyAvLyAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgIC8vIC8vICAgfVxyXG4gICAgICAvLyAvLyB9KTtcclxuXHJcbiAgICAgIHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID0gZmlsdGVyUXVlcnk7XHJcbiAgICAgIHRoaXMuZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsKHRoaXMuZ3JpZFJlcXVlc3QpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG4gIHZpc2liaWxpdHlDaGFuZ2UgPSAoZmllbGRzOiBBcnJheTxzdHJpbmc+KSA9PiB7XHJcbiAgICB0aGlzLmNvbHVtblZpc2liaWx0eU9wdGlvbnMuZm9yRWFjaCgoZmllbGQpID0+IHtcclxuICAgICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblZpc2libGUoZmllbGQudmFsdWUsICEoZmllbGRzLmluZGV4T2YoZmllbGQudmFsdWUpIDwgMCkpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBncmlkQWN0aW9uQ2hhbmdlID0gKGFjdGlvbikgPT4ge1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgc3dpdGNoIChwYXJzZUludChhY3Rpb24pKSB7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlNBVkU6XHJcbiAgICAgICAgdGhpcy5zYXZlU3RhdGUoKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uUkVGUkVTSDpcclxuICAgICAgICB0aGlzLmdyaWRSZXF1ZXN0Q2FsbCh0aGlzLmdyaWRSZXF1ZXN0KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uRVhDRUw6XHJcbiAgICAgICAgLy8gY29uc3QgcGFyYW1zID0geyBwcm9jZXNzQ2VsbENhbGxiYWNrOiBleHBvcnRUb0NvbHVtbiB9O1xyXG4gICAgICAgIC8vIHRoaXMuZ3JpZEFwaS5leHBvcnREYXRhQXNDc3YocGFyYW1zKTtcclxuICAgICAgICB0aGlzLmV4cG9ydFhMU1goKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uUERGOlxyXG4gICAgICAgIC8vLy90aGlzLmdlbmVyYXRlUGRmKCk7XHJcbiAgICAgICAgdGhpcy5wZGZFeHBvcnQoKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uUkVTVE9SRTpcclxuICAgICAgICB0aGlzLnJlc3RvcmVzdGF0ZSgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5FRElUOlxyXG4gICAgICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbiA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlZJU0lCSUxUWTpcclxuICAgICAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuID0gdHJ1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHRoaXMuYWN0aW9uU2VsZWN0ZWQgPSAnJztcclxuICB9XHJcblxyXG4gIHByb2Nlc3NDb2x1bW5WaXNpYmlsdHlTdGF0ZShjb2xEZWY6IEFycmF5PENvbERlZj4pIHtcclxuICAgIGNvbnN0IG9wdGlvbnM6IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfVtdID0gW107XHJcbiAgICBjb2xEZWYuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgIGNvbnN0IG9wdGlvbjogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9ID0geyB2YWx1ZTogJycgfTtcclxuICAgICAgb3B0aW9uLnZhbHVlID0gY29sLmZpZWxkLFxyXG4gICAgICAgIG9wdGlvbi5sYWJlbCA9IGNvbC5oZWFkZXJOYW1lO1xyXG4gICAgICBpZiAoIWNvbC5oaWRlKSB7XHJcbiAgICAgICAgdGhpcy52aXNpYmlsaXR5U2VsZWN0ZWQucHVzaChjb2wuZmllbGQpO1xyXG4gICAgICB9XHJcbiAgICAgIG9wdGlvbnMucHVzaChvcHRpb24pO1xyXG4gICAgfVxyXG4gICAgKTtcclxuICAgIHJldHVybiBvcHRpb25zO1xyXG4gIH1cclxuXHJcblxyXG4gIGV4cG9ydFhMU1ggPSAoKSA9PiB7XHJcbiAgICBjb25zdCBkYXRhID0gW1xyXG4gICAgICBbXSAvLyBoZWFkZXIgcm93XHJcbiAgICBdO1xyXG4gICAgY29uc3Qgcm93cyA9IHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YTtcclxuICAgIGNvbnN0IHNoZWV0ID0ge307XHJcbiAgICBsZXQgaiA9IDA7XHJcbiAgICBjb25zdCBjb2x1bW5zID0gdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzO1xyXG4gICAgY29uc3QgbGVmdENvbCA9IFtdO1xyXG4gICAgY29uc3QgbWlkQ29sID0gW107XHJcbiAgICBjb25zdCByaWdodENvbCA9IFtdO1xyXG4gICAgY29sdW1ucy5mb3JFYWNoKChjb2w6IGFueSkgPT4ge1xyXG4gICAgICBpZiAoKGNvbC5oZWFkZXJOYW1lKSAmJiAoY29sLmhlYWRlck5hbWUgIT09ICcnKSkge1xyXG4gICAgICAgIGlmIChjb2wucGlubmVkTGVmdCAmJiBjb2wucGlubmVkTGVmdCA9PT0gdHJ1ZSkge1xyXG4gICAgICAgICAgbGVmdENvbC5wdXNoKGNvbCk7XHJcbiAgICAgICAgfSBlbHNlIGlmIChjb2wucGlubmVkUmlnaHQgJiYgY29sLnBpbm5lZFJpZ2h0ID09PSB0cnVlKSB7XHJcbiAgICAgICAgICByaWdodENvbC5wdXNoKGNvbCk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIG1pZENvbC5wdXNoKGNvbCk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9KTtcclxuXHJcbiAgICBjb25zdCBmaW4gPSBsZWZ0Q29sLmNvbmNhdChtaWRDb2wpLmNvbmNhdChyaWdodENvbCk7XHJcblxyXG4gICAgZmluLmZvckVhY2goKGNvbCwgaSkgPT4ge1xyXG4gICAgICAvLyBoaWRlIGNvbHVtbiBoZWFkZXIgaW4gZXhwb3J0XHJcbiAgICAgIGxldCBzaG93Q29sSGVhZGVyID0gdHJ1ZTtcclxuICAgICAgaWYgKGNvbC5leHBvcnRUb0NvbCAmJiBjb2wuZXhwb3J0VG9Db2wgIT09IG51bGxcclxuICAgICAgICAmJiBjb2wuZXhwb3J0VG9Db2wgIT09ICcnICYmIGNvbC5leHBvcnRUb0NvbCA9PT0gZmFsc2UpIHtcclxuICAgICAgICBzaG93Q29sSGVhZGVyID0gZmFsc2U7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGlmIChjb2wuaGVhZGVyTmFtZSkge1xyXG4gICAgICAgIGlmICghY29sLmhpZGUgJiYgY29sLmhlYWRlck5hbWUgIT09ICcnKSB7XHJcbiAgICAgICAgICBjb25zdCBsb2MgPSBYTFNYLnV0aWxzLmVuY29kZV9jZWxsKHtcclxuICAgICAgICAgICAgcjogMCxcclxuICAgICAgICAgICAgYzogalxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgICBpZiAoc2hvd0NvbEhlYWRlcikge1xyXG4gICAgICAgICAgICBzaGVldFtsb2NdID0ge1xyXG4gICAgICAgICAgICAgIHY6IGNvbC5oZWFkZXJOYW1lXHJcbiAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgIGorKztcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIGxldCBlbmRMb2M7XHJcbiAgICByb3dzLmZvckVhY2goKHJvdywgcmkpID0+IHtcclxuXHJcbiAgICAgIHJpICs9IDE7XHJcblxyXG4gICAgICBsZXQgY2kgPSAwO1xyXG4gICAgICBmaW4uZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgaWYgKGNvbC5maWVsZCAhPT0gJ3NlbGVjdGlvblJvd0hlYWRlckNvbCcpIHtcclxuXHJcbiAgICAgICAgICAvLyBoaWRlIGNvbHVtbiBmcm9tIGV4cG9ydCB0byBleGNlbFxyXG4gICAgICAgICAgbGV0IHNob3dDb2wgPSB0cnVlO1xyXG4gICAgICAgICAgaWYgKGNvbC5leHBvcnRUb0NvbFxyXG4gICAgICAgICAgICAmJiBjb2wuZXhwb3J0VG9Db2wgIT09IG51bGwgJiZcclxuICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sICE9PSAnJ1xyXG4gICAgICAgICAgICAmJiBjb2wuZXhwb3J0VG9Db2wgPT09IGZhbHNlKSB7XHJcbiAgICAgICAgICAgIHNob3dDb2wgPSBmYWxzZTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChzaG93Q29sICYmICFjb2wuaGlkZSkge1xyXG4gICAgICAgICAgICBjb25zdCBsb2MgPSBYTFNYLnV0aWxzLmVuY29kZV9jZWxsKHtcclxuICAgICAgICAgICAgICByOiByaSxcclxuICAgICAgICAgICAgICBjOiBjaVxyXG4gICAgICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgICAgIGlmIChjb2wuZXhwb3J0VG9Db2wgJiZcclxuICAgICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wgIT09IG51bGwgJiZcclxuICAgICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wgIT09ICcnICYmXHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sLmxlbmd0aCA+IDApIHtcclxuXHJcbiAgICAgICAgICAgICAgbGV0IHZhbCA9ICcnO1xyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbC5mb3JFYWNoKGNvbC5leHBvcnRUb0NvbCwgKGl0ZW0pID0+IHtcclxuICAgICAgICAgICAgICAgIC8vIHZhbCArPSByb3cuZW50aXR5W2l0ZW0uY29sXTtcclxuICAgICAgICAgICAgICAgIHZhbCArPSAocm93LmVudGl0eVtpdGVtLmNvbF1cclxuICAgICAgICAgICAgICAgICAgJiYgcm93LmVudGl0eVtpdGVtLmNvbF0gIT0gbnVsbCkgPyByb3cuZW50aXR5W2l0ZW0uY29sXSArICcgJyA6ICcnO1xyXG4gICAgICAgICAgICAgIH0pO1xyXG5cclxuICAgICAgICAgICAgICBzaGVldFtsb2NdID0ge1xyXG4gICAgICAgICAgICAgICAgdjogdmFsLFxyXG4gICAgICAgICAgICAgICAgdDogJ3MnXHJcbiAgICAgICAgICAgICAgfTtcclxuXHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcblxyXG4gICAgICAgICAgICAgIC8vaWYgKGNvbC5jb2xEZWYudmlzaWJsZSkge1xyXG4gICAgICAgICAgICAgIHNoZWV0W2xvY10gPSB7XHJcbiAgICAgICAgICAgICAgICB2OiAoKHJvd1tjb2wuZmllbGRdKVxyXG4gICAgICAgICAgICAgICAgICAmJiByb3dbY29sLmZpZWxkXSAhPSBudWxsKSA/XHJcbiAgICAgICAgICAgICAgICAgIHJvd1tjb2wuZmllbGRdIDogJycsXHJcbiAgICAgICAgICAgICAgICB0OiAncydcclxuICAgICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIGVuZExvYyA9IGxvYztcclxuICAgICAgICAgICAgY2kgKz0gMTtcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgfSk7XHJcbiAgICB9KTtcclxuICAgIGNvbnN0IGFhYTogYW55ID0gJ0ExJztcclxuICAgIHNoZWV0WychcmVmJ10gPSBYTFNYLnV0aWxzLmVuY29kZV9yYW5nZSh7XHJcbiAgICAgIHM6IGFhYSxcclxuICAgICAgZTogZW5kTG9jXHJcbiAgICB9KTtcclxuICAgIGNvbnN0IHdvcmtib29rID0ge1xyXG4gICAgICBTaGVldE5hbWVzOiBbJ1NoZWV0MSddLFxyXG4gICAgICBTaGVldHM6IHtcclxuICAgICAgICBTaGVldDE6IHNoZWV0XHJcbiAgICAgIH1cclxuICAgIH07XHJcbiAgICBjb25zdCB3b3B0cyA9IHtcclxuICAgIH07XHJcbiAgICBjb25zdCB3Ym91dCA9IFhMU1gud3JpdGUod29ya2Jvb2ssIHtcclxuICAgICAgYm9va1R5cGU6ICd4bHN4JyxcclxuICAgICAgYm9va1NTVDogZmFsc2UsXHJcbiAgICAgIHR5cGU6ICdiaW5hcnknXHJcbiAgICB9KTtcclxuXHJcbiAgICBzYXZlQXMobmV3IEJsb2IoW3MyYWIod2JvdXQpXSwge1xyXG4gICAgICB0eXBlOiAnJ1xyXG4gICAgfSksIHRoaXMuZ3JpZElkICsgJy54bHN4Jyk7XHJcblxyXG4gICAgZnVuY3Rpb24gczJhYihzKSB7XHJcbiAgICAgIGNvbnN0IGJ1ZiA9IG5ldyBBcnJheUJ1ZmZlcihzLmxlbmd0aCk7XHJcbiAgICAgIGNvbnN0IHZpZXcgPSBuZXcgVWludDhBcnJheShidWYpO1xyXG4gICAgICBmb3IgKHZhciBpID0gMDsgaSAhPSBzLmxlbmd0aDsgKytpKSB2aWV3W2ldID0gcy5jaGFyQ29kZUF0KGkpICYgMHhGRjtcclxuICAgICAgcmV0dXJuIGJ1ZjtcclxuICAgIH1cclxuICB9XHJcbiAgLy8gZ3JpZENvbHVtbk1vZGFsQ2xvc2UgPSAoKSA9PiB7XHJcblxyXG4gIC8vIH1cclxuXHJcbiAgZ3JpZENvbHVtbk1vZGFsQ2xvc2UgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW4gPSAhdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuO1xyXG4gIH1cclxuXHJcbiAgZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eUNsb3NlID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbiA9ICF0aGlzLmdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuO1xyXG4gIH1cclxuXHJcbiAgZ2VuZXJhdGVQZGYoKSB7XHJcbiAgICBsZXQga2V5c0FycmF5ID0gW107Ly9PYmplY3Qua2V5cyh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGFbMF0pO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzLmZvckVhY2goKGNvbHVtbikgPT4ge1xyXG4gICAgICBrZXlzQXJyYXkucHVzaChjb2x1bW5bJ2ZpZWxkJ10pO1xyXG4gICAgfSk7XHJcbiAgICBsZXQgZG9jdW1lbnREZWZpbml0aW9uID0ge1xyXG4gICAgICBjb250ZW50OiBbXHJcbiAgICAgICAge1xyXG4gICAgICAgICAgbGF5b3V0OiAnbGlnaHRIb3Jpem9udGFsTGluZXMnLCAvLyBvcHRpb25hbFxyXG4gICAgICAgICAgdGFibGU6IHtcclxuICAgICAgICAgICAgLy8gaGVhZGVycyBhcmUgYXV0b21hdGljYWxseSByZXBlYXRlZCBpZiB0aGUgdGFibGUgc3BhbnMgb3ZlciBtdWx0aXBsZSBwYWdlc1xyXG4gICAgICAgICAgICAvLyB5b3UgY2FuIGRlY2xhcmUgaG93IG1hbnkgcm93cyBzaG91bGQgYmUgdHJlYXRlZCBhcyBoZWFkZXJzXHJcbiAgICAgICAgICAgIGhlYWRlclJvd3M6IDEsXHJcbiAgICAgICAgICAgIC8vICB3aWR0aHM6IFsgJyonLCAnYXV0bycsIDEwMCwgJyonIF0sXHJcblxyXG4gICAgICAgICAgICBib2R5OiBbXHJcbiAgICAgICAgICAgIF1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIF0sXHJcbiAgICAgIHN0eWxlczoge1xyXG4gICAgICAgIGZvb3RlclN0eWxlOiB7XHJcbiAgICAgICAgICBmb250U2l6ZTogMTAsXHJcbiAgICAgICAgICBib2xkOiB0cnVlLFxyXG4gICAgICAgICAgbWFyZ2luOiBbNDAsIDAsIDAsIDBdXHJcbiAgICAgICAgfSxcclxuICAgICAgICBoZWFkZXI6IHtcclxuICAgICAgICAgIGZvbnRTaXplOiAyMCxcclxuICAgICAgICAgIGJvbGQ6IHRydWUsXHJcbiAgICAgICAgICBtYXJnaW46IFs0MCwgMjAsIDAsIDBdXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gICAgZG9jdW1lbnREZWZpbml0aW9uLmNvbnRlbnRbMF0udGFibGUuYm9keS5wdXNoKGtleXNBcnJheSk7XHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YS5sZW5ndGg7IGkrKykge1xyXG4gICAgICBjb25zdCByb3cgPSBbXTtcclxuICAgICAgZm9yIChsZXQgaiA9IDA7IGogPCBrZXlzQXJyYXkubGVuZ3RoOyBqKyspIHtcclxuICAgICAgICBjb25zdCBrZXkgPSBrZXlzQXJyYXlbal07XHJcbiAgICAgICAgcm93LnB1c2godGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhW2ldW2tleV0pO1xyXG4gICAgICB9XHJcbiAgICAgIGRvY3VtZW50RGVmaW5pdGlvbi5jb250ZW50WzBdLnRhYmxlLmJvZHkucHVzaChyb3cpO1xyXG4gICAgfVxyXG4gICAgLy9jb25zdCBkb2N1bWVudERlZmluaXRpb24gPSB7IGNvbnRlbnQ6ICdUaGlzIGlzIGFuIHNhbXBsZSBQREYgcHJpbnRlZCB3aXRoIHBkZk1ha2UnIH07XHJcbiAgICBjb25zdCB0YWJsZUxheW91dHMgPSB7XHJcbiAgICAgIGV4YW1wbGVMYXlvdXQ6IHtcclxuICAgICAgICBoTGluZVdpZHRoOiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgaWYgKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS5ib2R5Lmxlbmd0aCkge1xyXG4gICAgICAgICAgICByZXR1cm4gMDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gbm9kZS50YWJsZS5oZWFkZXJSb3dzKSA/IDIgOiAxO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgdkxpbmVXaWR0aDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLndpZHRocy5sZW5ndGgpID8gMiA6IDE7XHJcbiAgICAgICAgfSxcclxuICAgICAgICBoTGluZUNvbG9yOiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUuYm9keS5sZW5ndGgpID8gJ2JsYWNrJyA6ICdncmF5JztcclxuICAgICAgICB9LFxyXG4gICAgICAgIHBhZGRpbmdMZWZ0OiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUud2lkdGhzLmxlbmd0aCkgPyAnYmxhY2snIDogJ2dyYXknO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgcGFkZGluZ1JpZ2h0OiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIChpID09PSBub2RlLnRhYmxlLndpZHRocy5sZW5ndGggLSAxKSA/IDAgOiA4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfTtcclxuICAgIHRoaXMucGRmTWFrZS5jcmVhdGVQZGYoZG9jdW1lbnREZWZpbml0aW9uLCB0YWJsZUxheW91dHMpLm9wZW4oKTtcclxuICB9XHJcblxyXG4gIHBkZkV4cG9ydCA9ICgpID0+IHtcclxuICAgIGNvbnN0IGV4cG9ydENvbHVtbkhlYWRlcnMgPSB0aGlzLmdldENvbHVtbkhlYWRlcnMoKTtcclxuICAgIGNvbnN0IGV4cG9ydERhdGEgPSB0aGlzLmdldERhdGEoKTtcclxuICAgIGNvbnN0IGRvY0RlZmluaXRpb24gPSB0aGlzLnByZXBhcmVBc1BkZihleHBvcnRDb2x1bW5IZWFkZXJzLCBleHBvcnREYXRhKTtcclxuICAgIGNvbnN0IGlzSUVPckVkZ2UgPSAvbXNpZVxcc3x0cmlkZW50XFwvfGVkZ2VcXC8vaS50ZXN0KHdpbmRvdy5uYXZpZ2F0b3IudXNlckFnZW50KVxyXG5cclxuICAgIGlmIChpc0lFT3JFZGdlKSB7XHJcbiAgICAgIHRoaXMuZG93bmxvYWRQREYodGhpcy5sYWJlbCwgZG9jRGVmaW5pdGlvbik7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICBwZGZNYWtlLmNyZWF0ZVBkZihkb2NEZWZpbml0aW9uKS5vcGVuKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBkb3dubG9hZFBERiA9IChmaWxlTmFtZSwgZG9jRGVmaW5pdGlvbikgPT4ge1xyXG4gICAgY29uc3QgRCA9IGRvY3VtZW50O1xyXG4gICAgY29uc3QgYSA9IEQuY3JlYXRlRWxlbWVudCgnYScpO1xyXG4gICAgY29uc3Qgc3RyTWltZVR5cGUgPSAnYXBwbGljYXRpb24vb2N0ZXQtc3RyZWFtO2NoYXJzZXQ9dXRmLTgnO1xyXG4gICAgbGV0IHJhd0ZpbGU7XHJcbiAgICBsZXQgaWVWZXJzaW9uO1xyXG5cclxuICAgIGllVmVyc2lvbiA9IC8qQGNjX29uIUAqL2ZhbHNlIHx8ICEhZG9jdW1lbnRbJ2RvY3VtZW50TW9kZSddO1xyXG5cclxuICAgIGNvbnN0IGRvYyA9IHBkZk1ha2UuY3JlYXRlUGRmKGRvY0RlZmluaXRpb24pO1xyXG4gICAgbGV0IGJsb2I7XHJcblxyXG4gICAgZG9jLmdldEJ1ZmZlcigoYnVmZmVyKSA9PiB7XHJcbiAgICAgIGJsb2IgPSBuZXcgQmxvYihbYnVmZmVyXSk7XHJcblxyXG4gICAgICAvLyBJRTEwK1xyXG4gICAgICBpZiAobmF2aWdhdG9yLm1zU2F2ZUJsb2IpIHtcclxuICAgICAgICByZXR1cm4gbmF2aWdhdG9yLm1zU2F2ZUJsb2IoXHJcbiAgICAgICAgICBibG9iLCBmaWxlTmFtZVxyXG4gICAgICAgICk7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC8vIFByZXZpb3VzbHk6ICAmJiBpZVZlcnNpb24gPCAxMFxyXG4gICAgICAvLyBpZVZlcnNpb24gbm93IHJldHVybnMgYSBib29sZWFuIGZvciB0aGVcclxuICAgICAgLy8gc2FrZSBvZiBzYW5pdHkuIFdlIGp1c3QgY2hlY2sgYG1zU2F2ZUJsb2JgIGZpcnN0LlxyXG4gICAgICBpZiAoaWVWZXJzaW9uKSB7XHJcbiAgICAgICAgY29uc3QgZnJhbWUgPSBELmNyZWF0ZUVsZW1lbnQoJ2lmcmFtZScpO1xyXG4gICAgICAgIGRvY3VtZW50LmJvZHkuYXBwZW5kQ2hpbGQoZnJhbWUpO1xyXG5cclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50Lm9wZW4oJ3RleHQvaHRtbCcsICdyZXBsYWNlJyk7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5kb2N1bWVudC53cml0ZShibG9iKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50LmNsb3NlKCk7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5mb2N1cygpO1xyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQuZXhlY0NvbW1hbmQoJ1NhdmVBcycsIHRydWUsIGZpbGVOYW1lKTtcclxuXHJcbiAgICAgICAgZG9jdW1lbnQuYm9keS5yZW1vdmVDaGlsZChmcmFtZSk7XHJcbiAgICAgICAgcmV0dXJuIHRydWU7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ2V0Q29sdW1uSGVhZGVycyA9ICgpID0+IHtcclxuICAgIGNvbnN0IGhlYWRlcnMgPSBbXTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcbiAgICAgIGhlYWRlcnMucHVzaCh7XHJcbiAgICAgICAgbmFtZTogZ3JpZENvbC5maWVsZCxcclxuICAgICAgICBkaXNwbGF5TmFtZTogZ3JpZENvbC5oZWFkZXJOYW1lLFxyXG4gICAgICAgIHdpZHRoOiBncmlkQ29sLndpZHRoLFxyXG4gICAgICAgIGFsaWduOiBncmlkQ29sLnR5cGUgPT09ICdudW1iZXInID8gJ3JpZ2h0JyA6ICdsZWZ0J1xyXG4gICAgICB9KTtcclxuICAgIH0pO1xyXG4gICAgcmV0dXJuIGhlYWRlcnM7XHJcbiAgfVxyXG5cclxuICBnZXREYXRhID0gKCkgPT4ge1xyXG4gICAgY29uc3QgZGF0YSA9IFtdO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhLmZvckVhY2goKHJvdywgaW5kZXgpID0+IHtcclxuICAgICAgaWYgKHJvdy5leHBvcnRlckVuYWJsZUV4cG9ydGluZyAhPT0gZmFsc2UpIHtcclxuICAgICAgICBjb25zdCBleHRyYWN0ZWRSb3cgPSBbXTtcclxuICAgICAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMuZm9yRWFjaCgoZ3JpZENvbDogYW55LCBpbmRleCkgPT4ge1xyXG4gICAgICAgICAgaWYgKCghZ3JpZENvbC5oaWRlKSAmJlxyXG4gICAgICAgICAgICBncmlkQ29sLmV4cG9ydGVyU3VwcHJlc3NFeHBvcnQgIT09IHRydWUpIHtcclxuICAgICAgICAgICAgY29uc3QgY2VsbFZhbHVlID0gcm93W2dyaWRDb2wuZmllbGRdO1xyXG4gICAgICAgICAgICBjb25zdCBleHRyYWN0ZWRGaWVsZCA9IHtcclxuICAgICAgICAgICAgICB2YWx1ZTpcclxuICAgICAgICAgICAgICAgIHRoaXMuZXhwb3J0ZXJGaWVsZENhbGxiYWNrKHJvdywgZ3JpZENvbCwgY2VsbFZhbHVlKVxyXG4gICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICBleHRyYWN0ZWRSb3cucHVzaChleHRyYWN0ZWRGaWVsZCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSk7XHJcblxyXG4gICAgICAgIGRhdGEucHVzaChleHRyYWN0ZWRSb3cpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIHJldHVybiBkYXRhO1xyXG4gIH1cclxuXHJcbiAgZm9ybWF0Um93QXNQZGYgPSAoKSA9PiB7XHJcbiAgICByZXR1cm4gKHJvdykgPT4ge1xyXG4gICAgICByZXR1cm4gcm93Lm1hcCh0aGlzLmZvcm1hdEZpZWxkQXNQZGZTdHJpbmcpO1xyXG4gICAgfTtcclxuICB9XHJcblxyXG4gIHByZXBhcmVBc1BkZiA9IChleHBvcnRDb2x1bW5IZWFkZXJzLCBleHBvcnREYXRhKSA9PiB7XHJcbiAgICBjb25zdCBoZWFkZXJXaWR0aHMgPSB0aGlzLmNhbGN1bGF0ZVBkZkhlYWRlcldpZHRocyhleHBvcnRDb2x1bW5IZWFkZXJzKTtcclxuXHJcbiAgICBjb25zdCBoZWFkZXJDb2x1bW5zID0gZXhwb3J0Q29sdW1uSGVhZGVycy5tYXAoKGhlYWRlcikgPT4ge1xyXG4gICAgICByZXR1cm4geyB0ZXh0OiBoZWFkZXIuaGVhZGVyTmFtZSA9PT0gdW5kZWZpbmVkID8gaGVhZGVyLmRpc3BsYXlOYW1lIDogaGVhZGVyLmhlYWRlck5hbWUsIHN0eWxlOiAndGFibGVIZWFkZXInIH07XHJcbiAgICB9KTtcclxuXHJcbiAgICBjb25zdCBzdHJpbmdEYXRhID0gZXhwb3J0RGF0YS5tYXAodGhpcy5mb3JtYXRSb3dBc1BkZigpKTtcclxuXHJcbiAgICBjb25zdCBhbGxEYXRhID0gW2hlYWRlckNvbHVtbnNdLmNvbmNhdChzdHJpbmdEYXRhKTtcclxuXHJcbiAgICBsZXQgZG9jRGVmaW5pdGlvbjogYW55ID0ge1xyXG4gICAgICBwYWdlT3JpZW50YXRpb246ICdsYW5kc2NhcGUnLFxyXG4gICAgICBwYWdlU2l6ZTogJ0E0JyxcclxuICAgICAgY29udGVudDogW3tcclxuICAgICAgICBzdHlsZTogJ3RhYmxlU3R5bGUnLFxyXG4gICAgICAgIHRhYmxlOiB7XHJcbiAgICAgICAgICBoZWFkZXJSb3dzOiAxLFxyXG4gICAgICAgICAgd2lkdGhzOiBoZWFkZXJXaWR0aHMsXHJcbiAgICAgICAgICBib2R5OiBhbGxEYXRhXHJcbiAgICAgICAgfVxyXG4gICAgICB9XSxcclxuICAgICAgc3R5bGVzOiB7XHJcbiAgICAgICAgdGFibGVTdHlsZToge1xyXG4gICAgICAgICAgcGFkZGluZzogWzAsIDAsIDAsIDBdXHJcbiAgICAgICAgfSxcclxuICAgICAgICB0YWJsZUhlYWRlcjoge1xyXG4gICAgICAgICAgZm9udFNpemU6IDksXHJcbiAgICAgICAgICBib2xkOiB0cnVlLFxyXG4gICAgICAgICAgaXRhbGljczogZmFsc2UsXHJcbiAgICAgICAgICBjb2xvcjogJ2JsYWNrJ1xyXG4gICAgICAgIH1cclxuICAgICAgfSxcclxuICAgICAgZGVmYXVsdFN0eWxlOiB7XHJcbiAgICAgICAgZm9udFNpemU6IDdcclxuICAgICAgfVxyXG4gICAgfTtcclxuXHJcblxyXG5cclxuICAgIGRvY0RlZmluaXRpb24uaGVhZGVyID0ge1xyXG4gICAgICB0ZXh0OiB0aGlzLmxhYmVsLFxyXG4gICAgICBzdHlsZTogJ2hlYWRlclN0eWxlJ1xyXG4gICAgfTtcclxuXHJcbiAgICAvLy8vaWYgKGdyaWQub3B0aW9ucy5leHBvcnRlclBkZkZvb3Rlcikge1xyXG4gICAgZG9jRGVmaW5pdGlvbi5mb290ZXIgPSB7XHJcbiAgICAgIHRleHQ6ICdjdXJyZW50UGFnZS50b1N0cmluZygpICsgcGFnZUNvdW50LnRvU3RyaW5nKCknLFxyXG4gICAgICBzdHlsZTogJ2Zvb3RlclN0eWxlJ1xyXG4gICAgfTtcclxuICAgIC8vLy8gfVxyXG5cclxuICAgIC8vLy8gIGRvY0RlZmluaXRpb24gPSAoKSA9PiB7XHJcbiAgICBkb2NEZWZpbml0aW9uLnN0eWxlcy5mb290ZXJTdHlsZSA9IHtcclxuICAgICAgZm9udFNpemU6IDEwLFxyXG4gICAgICBib2xkOiB0cnVlLFxyXG4gICAgICBtYXJnaW46IFs0MCwgMCwgMCwgMF1cclxuICAgIH07XHJcbiAgICBkb2NEZWZpbml0aW9uLnN0eWxlcy5oZWFkZXJTdHlsZSA9IHtcclxuICAgICAgZm9udFNpemU6IDEwLFxyXG4gICAgICBib2xkOiB0cnVlLFxyXG4gICAgICBtYXJnaW46IFs0MCwgMjAsIDAsIDBdXHJcbiAgICB9O1xyXG4gICAgLy8vLyByZXR1cm4gZG9jRGVmaW5pdGlvbjtcclxuICAgIC8vLy8gfTtcclxuICAgIHJldHVybiBkb2NEZWZpbml0aW9uO1xyXG5cclxuICB9XHJcblxyXG5cclxuICBjYWxjdWxhdGVQZGZIZWFkZXJXaWR0aHMgPSAoZXhwb3J0SGVhZGVycykgPT4ge1xyXG4gICAgbGV0IGJhc2VHcmlkV2lkdGggPSAwO1xyXG4gICAgZXhwb3J0SGVhZGVycy5mb3JFYWNoKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodHlwZW9mICh2YWx1ZS53aWR0aCkgPT09ICdudW1iZXInKSB7XHJcbiAgICAgICAgYmFzZUdyaWRXaWR0aCArPSB2YWx1ZS53aWR0aDtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgbGV0IGV4dHJhQ29sdW1ucyA9IDA7XHJcbiAgICBleHBvcnRIZWFkZXJzLmZvckVhY2goKHZhbHVlKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZS53aWR0aCA9PT0gJyonKSB7XHJcbiAgICAgICAgZXh0cmFDb2x1bW5zICs9IDEwMDtcclxuICAgICAgfVxyXG4gICAgICBpZiAodHlwZW9mICh2YWx1ZS53aWR0aCkgPT09ICdzdHJpbmcnICYmIHZhbHVlLndpZHRoLm1hdGNoKC8oXFxkKSolLykpIHtcclxuICAgICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHJhZGl4XHJcbiAgICAgICAgY29uc3QgcGVyY2VudCA9IHBhcnNlSW50KHZhbHVlLndpZHRoLm1hdGNoKC8oXFxkKSolLylbMF0pO1xyXG5cclxuICAgICAgICB2YWx1ZS53aWR0aCA9IGJhc2VHcmlkV2lkdGggKiBwZXJjZW50IC8gMTAwO1xyXG4gICAgICAgIGV4dHJhQ29sdW1ucyArPSB2YWx1ZS53aWR0aDtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3QgZ3JpZFdpZHRoID0gYmFzZUdyaWRXaWR0aCArIGV4dHJhQ29sdW1ucztcclxuXHJcbiAgICByZXR1cm4gZXhwb3J0SGVhZGVycy5tYXAoKGhlYWRlcikgPT4ge1xyXG4gICAgICByZXR1cm4gaGVhZGVyLndpZHRoID09PSAnKicgPyBoZWFkZXIud2lkdGggOiBoZWFkZXIud2lkdGggKlxyXG4gICAgICAgIDY3NSAvIGdyaWRXaWR0aDtcclxuICAgIH0pO1xyXG5cclxuICB9XHJcblxyXG4gIGV4cG9ydGVyRmllbGRDYWxsYmFjayA9IChyb3csIGNvbCwgdmFsdWUpID0+IHtcclxuICAgIGlmIChjb2wuZXhwb3J0VG9Db2wgJiYgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsXHJcbiAgICAgICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gJycpIHtcclxuICAgICAgbGV0IHZhbCA9ICcnO1xyXG5cclxuICAgICAgY29sLmV4cG9ydFRvQ29sLmZvckVhY2goKGl0ZW0pID0+IHtcclxuICAgICAgICB2YWwgKz0gcm93W2l0ZW0uY29sXSA/IHJvd1tpdGVtLmNvbF0gKyAnICcgOiAnJztcclxuICAgICAgfSk7XHJcbiAgICAgIHZhbHVlID0gdmFsLnRyaW0oKTtcclxuICAgIH1cclxuICAgIHJldHVybiB2YWx1ZTtcclxuICB9XHJcbiAgZm9ybWF0RmllbGRBc1BkZlN0cmluZyA9IChmaWVsZCkgPT4ge1xyXG4gICAgbGV0IHJldHVyblZhbDtcclxuICAgIGlmIChmaWVsZC52YWx1ZSA9PSBudWxsKSB7IC8vIHdlIHdhbnQgdG8gY2F0Y2ggYW55dGhpbmcgbnVsbC1pc2gsIGhlbmNlIGp1c3QgPT0gbm90ID09PVxyXG4gICAgICByZXR1cm5WYWwgPSAnJztcclxuICAgIH0gZWxzZSBpZiAodHlwZW9mIChmaWVsZC52YWx1ZSkgPT09ICdudW1iZXInKSB7XHJcbiAgICAgIHJldHVyblZhbCA9IGZpZWxkLnZhbHVlLnRvU3RyaW5nKCk7XHJcbiAgICB9IGVsc2UgaWYgKHR5cGVvZiAoZmllbGQudmFsdWUpID09PSAnYm9vbGVhbicpIHtcclxuICAgICAgcmV0dXJuVmFsID0gKGZpZWxkLnZhbHVlID8gJ1RSVUUnIDogJ0ZBTFNFJyk7XHJcbiAgICB9IGVsc2UgaWYgKHR5cGVvZiAoZmllbGQudmFsdWUpID09PSAnc3RyaW5nJykge1xyXG4gICAgICByZXR1cm5WYWwgPSBmaWVsZC52YWx1ZS5yZXBsYWNlKC9cIi9nLCAnXCJcIicpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuVmFsID0gSlNPTi5zdHJpbmdpZnkoZmllbGQudmFsdWUpLnJlcGxhY2UoL15cIi8sICcnKS5yZXBsYWNlKC9cIiQvLCAnJyk7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKGZpZWxkLmFsaWdubWVudCAmJiB0eXBlb2YgKGZpZWxkLmFsaWdubWVudCkgPT09ICdzdHJpbmcnKSB7XHJcbiAgICAgIHJldHVyblZhbCA9IHsgdGV4dDogcmV0dXJuVmFsLCBhbGlnbm1lbnQ6IGZpZWxkLmFsaWdubWVudCB9O1xyXG4gICAgfVxyXG5cclxuICAgIHJldHVybiByZXR1cm5WYWw7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdyaWRVcGRhdGVSZXF1ZXN0Q2FsbCA9IChyZXF1ZXN0OiBJUmVxdWVzdCk6IGFueSA9PiB7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0Q2FsbChyZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ3JpZFJlcXVlc3RDYWxsID0gKGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCkgPT4ge1xyXG4gICAgdGhpcy53YXRjaGVyU3Vic2NyaXB0aW9uID0gdGhpcy5ncmlkU2VydmljZS5nZXREYXRhKGdyaWRSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdO1xyXG4gICAgICAvLy90aGlzLmdyaWRJZCA9IHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXNbJ2dyaWRJZCddO1xyXG4gICAgICB0aGlzLmxpbmtzID0gcmVzcG9uc2UuX2xpbmtzO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRSb3dEYXRhKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSk7XHJcbiAgICAgIC8vLyB0aGlzLmFkZGl0aW9uYWxQYXJhbXMgPSByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zO1xyXG4gICAgICAvLy90aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkQWRkaXRvbmFsUGFyYW1zKHRoaXMuZ3JpZElkLCByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zKTtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICB0aGlzLmdyaWRBcGkuYXBpLnNpemVDb2x1bW5zVG9GaXQoKTtcclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgdGhpcy5ncmlkQXBpLmFwaS5yZXNldFJvd0hlaWdodHMoKTtcclxuICAgICAgfSwgNTAwKTtcclxuICAgICAgdGhpcy53YXRjaGVyU3Vic2NyaXB0aW9uLnVuc3Vic2NyaWJlKCk7XHJcbiAgICB9KTtcclxuICB9XHJcbiAgcHJpdmF0ZSBuZXh0UmVjb3JkID0gKHBhZ2VSZXF1ZXN0OiBJUmVxdWVzdCkgPT4ge1xyXG4gICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIC8vIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKCdQYWdlTnVtYmVyJywgcGFnZU51bWJlcik7XHJcbiAgICAvLyBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZCgnc3RhcnQnLCBwYWdlTnVtYmVyKTtcclxuICAgIGNvbnN0IHF1ZXJ5S2V5cyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMua2V5cygpIDogW107XHJcblxyXG4gICAgcXVlcnlLZXlzLmZvckVhY2goKGtleSkgPT4ge1xyXG4gICAgICBpZiAoKGtleSBhcyBzdHJpbmcgIT09ICdzdGFydCcpICYmIChrZXkgYXMgc3RyaW5nICE9PSAnUGFnZU51bWJlcicpKSB7XHJcbiAgICAgICAgY29uc3QgdmFsdWUgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5nZXQoa2V5KTtcclxuICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChrZXksIHZhbHVlKTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBwYWdlUmVxdWVzdC5wYXJhbXMgPSBmaWx0ZXJRdWVyeTtcclxuICAgIHRoaXMuZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsKHBhZ2VSZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY1N0eWxlID0gKGRpc3BsYXlQYW5lbFY6IGJvb2xlYW4gPSB0cnVlKSA9PiB7XHJcbiAgICBpZiAodGhpcy53aWR0aCA9PT0gMCkge1xyXG4gICAgICB0aGlzLndpZHRoID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LmNsaWVudFdpZHRoO1xyXG4gICAgfVxyXG4gICAgY29uc3Qgd2lkdGhMZWZ0ID0gdGhpcy53aWR0aCAtIHRoaXMucGFnaW5hdG9yV2lkdGg7XHJcbiAgICBpZiAod2lkdGhMZWZ0IDwgNDAwKSB7XHJcbiAgICAgIGlmICghZGlzcGxheVBhbmVsVikge1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSB0aGlzLndpZHRoIC0gMTAwO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSAzNTA7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5kaXNwbGF5UGFuZWwgPSBkaXNwbGF5UGFuZWxWO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zZWFyY2hCb3hXaWR0aCA9IHdpZHRoTGVmdCAtIDQwO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50Q2FsbCA9IChjb2xEZWY6IGFueSwgZGF0YTogYW55LCBldmVudFR5cGU6IGFueSkgPT4ge1xyXG4gICAgY29uc3QgYXJnID0ge1xyXG4gICAgICBjZWxsOiBjb2xEZWYsXHJcbiAgICAgIGRhdGEsXHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLkNMSUNLXHJcbiAgICB9O1xyXG4gICAgdGhpcy5ncmlkRXZlbnQuZW1pdChhcmcpO1xyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gU2ltcGxlQ2VsbFJlbmRlcmVyKHBhcmFtcykge1xyXG4gIGNvbnN0IGVEaXYgPSBkb2N1bWVudC5jcmVhdGVFbGVtZW50KCdkaXYnKTtcclxuICBlRGl2LmlubmVySFRNTCA9ICc8c3BhbiBjbGFzcz1cIm15LWNzcy1jbGFzc1wiPjxiPjxhIGNsYXNzPVwiYnRuLXNpbXBsZVwiPicgKyBwYXJhbXMuZGF0YVtwYXJhbXMuY29sRGVmLmZpZWxkXSArICc8L2EgPjwvYj48L3NwYW4+JztcclxuICBjb25zdCBlQnV0dG9uID0gZURpdi5xdWVyeVNlbGVjdG9yQWxsKCcuYnRuLXNpbXBsZScpWzBdO1xyXG5cclxuICBlQnV0dG9uLmFkZEV2ZW50TGlzdGVuZXIoJ2NsaWNrJywgKCkgPT4ge1xyXG4gICAgcGFyYW1zLmNvbnRleHQuY29tcG9uZW50UGFyZW50LmdyaWRFdmVudENhbGwocGFyYW1zLmNvbERlZiwgcGFyYW1zLmRhdGEsICdjbGljaycpXHJcbiAgfSk7XHJcblxyXG4gIHJldHVybiBlRGl2O1xyXG59XHJcblxyXG5cclxuXHJcbmZ1bmN0aW9uIGJ1aWxkQ29sdW1uU3RhdGUob3JpZ2luYWxDb2x1bW5TdGF0ZSwgY29sdW1uU3RhdGUsIHNvcnRTdGF0ZSkge1xyXG4gIGxldCBjb2xEZWYgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgZm9yIChsZXQgaSA9IDA7IGkgPCBjb2x1bW5TdGF0ZS5sZW5ndGg7IGkrKykge1xyXG4gICAgY29uc3QgY29sdW1uID0gb3JpZ2luYWxDb2x1bW5TdGF0ZS5maWx0ZXIoeCA9PiB4LmZpZWxkID09PSBjb2x1bW5TdGF0ZVtpXS5jb2xJZClbMF07XHJcbiAgICBpZiAoY29sdW1uKSB7XHJcbiAgICAgIGNvbERlZiA9IGNvbERlZi5wdXNoKHtcclxuICAgICAgICBjb2xJZDogY29sdW1uU3RhdGVbaV0uY29sSWQsXHJcbiAgICAgICAgaGVhZGVyTmFtZTogY29sdW1uLmhlYWRlck5hbWUgPyBjb2x1bW4uaGVhZGVyTmFtZS5yZXBsYWNlKCc6JywgJycpIDogJycsXHJcbiAgICAgICAgZmllbGQ6IGNvbHVtblN0YXRlW2ldLmNvbElkLFxyXG4gICAgICAgIG1pbldpZHRoOiBjb2x1bW4ubWluV2lkdGgsXHJcbiAgICAgICAgd2lkdGg6IGNvbHVtblN0YXRlW2ldLndpZHRoLFxyXG4gICAgICAgIGZpbHRlcjogY29sdW1uLmZpbHRlcixcclxuICAgICAgICBoaWRlOiBjb2x1bW5TdGF0ZVtpXS5oaWRlLFxyXG4gICAgICAgIGNlbGxSZW5kZXJlcjogY29sdW1uLmNlbGxSZW5kZXJlcixcclxuICAgICAgICBmaWx0ZXJQYXJhbXM6IGNvbHVtbi5maWx0ZXJQYXJhbXMsXHJcbiAgICAgICAgc3VwcHJlc3NGaWx0ZXI6IGNvbHVtbi5zdXBwcmVzc0ZpbHRlcixcclxuICAgICAgICBzb3J0YWJsZTogY29sdW1uLnNvcnRhYmxlLFxyXG4gICAgICAgIGF1dG9IZWlnaHQ6IGNvbHVtbi5hdXRvSGVpZ2h0LFxyXG4gICAgICAgIGNlbGxDbGFzczogY29sdW1uLmNlbGxDbGFzcyxcclxuICAgICAgICBkcmFnZ2FibGU6IGNvbHVtbi5kcmFnZ2FibGUsXHJcbiAgICAgICAgcmVzaXplYWJsZTogY29sdW1uLnJlc2l6ZWFibGUsXHJcbiAgICAgICAgcGlubmVkOiBjb2x1bW5TdGF0ZVtpXS5waW5uZWRcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZXR1cm4gY29sRGVmO1xyXG59XHJcblxyXG5mdW5jdGlvbiBleHBvcnRUb0NvbHVtbihwYXJhbXMpIHtcclxuICBpZiAocGFyYW1zLmNvbHVtbi5jb2xEZWYuZXhwb3J0VG9Db2wpIHtcclxuICAgIGxldCB2YWwgPSAnJztcclxuICAgIHBhcmFtcy5jb2x1bW4uY29sRGVmLmV4cG9ydFRvQ29sLmZvckVhY2goKGNvbHVtbikgPT4ge1xyXG4gICAgICB2YWwgKz0gcGFyYW1zLm5vZGUuZGF0YVtjb2x1bW4ubmFtZV0gPyBwYXJhbXMubm9kZS5kYXRhW2NvbHVtbi5uYW1lXSA6ICcnO1xyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gdmFsO1xyXG4gIH0gZWxzZSB7XHJcbiAgICByZXR1cm4gcGFyYW1zLnZhbHVlO1xyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gaXNGaXJzdENvbHVtbihwYXJhbXMpIHtcclxuICBjb25zdCBkaXNwbGF5ZWRDb2x1bW5zID0gcGFyYW1zLmNvbHVtbkFwaS5nZXRBbGxEaXNwbGF5ZWRDb2x1bW5zKCk7XHJcbiAgY29uc3QgdGhpc0lzRmlyc3RDb2x1bW4gPSBkaXNwbGF5ZWRDb2x1bW5zWzBdID09PSBwYXJhbXMuY29sdW1uO1xyXG4gIHJldHVybiB0aGlzSXNGaXJzdENvbHVtbjtcclxufVxyXG4iXX0=