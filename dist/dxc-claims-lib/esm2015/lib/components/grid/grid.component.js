/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/grid.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { SearchComponent } from './../search/search.component';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { ResizeService } from './../size-detector.service';
import { PagingAction } from './gridaction';
import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy, ChangeDetectorRef, ViewChild, ElementRef } from '@angular/core';
import * as Immutable from 'immutable';
import { saveAs } from 'file-saver';
import { GridService } from '../../services/grid/grid.service';
import { EventType, RowSelectionType } from '../../models/grid/grid.model';
import { EMethod } from '../../models/startup/configuration.model';
import { CellrenderComponent } from './cellrender/cellrender.component';
import { SimplecellclickComponent } from './simplecellclickrenderer/simplecellclick.component';
import { GridHelper } from '../../helpers/grid/helper';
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
     * @param {?} config
     * @param {?} changeDetecorRef
     */
    constructor(gridService, commonServiceEvent, resizeService, config, changeDetecorRef) {
        super();
        this.gridService = gridService;
        this.commonServiceEvent = commonServiceEvent;
        this.resizeService = resizeService;
        this.config = config;
        this.changeDetecorRef = changeDetecorRef;
        this.page = 1;
        this.frameworkComponents = { cellRenderer: CellrenderComponent, simplecellClickRenderer: SimplecellclickComponent };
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
        this.searchCriteria = new Array();
        this.gridReqURL = '';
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
            this.nextRecord(recordFetchLink, pageNumber);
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
                this.searchCriteria = [...searchCriteria];
                /** @type {?} */
                let parmsQueryReq = new HttpParams();
                /** @type {?} */
                const initialQueryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
                initialQueryKeys.forEach((/**
                 * @param {?} key
                 * @return {?}
                 */
                (key) => {
                    if (key.indexOf('_sort') < 0) {
                        parmsQueryReq = parmsQueryReq.append(key, this.gridRequest.params.get(key));
                    }
                }));
                if (searchCriteria.length > 0) {
                    searchCriteria.forEach((/**
                     * @param {?} filter
                     * @return {?}
                     */
                    filter => {
                        if (parmsQueryReq.has(filter.field)) {
                            parmsQueryReq = parmsQueryReq.delete(filter.field);
                        }
                        parmsQueryReq = parmsQueryReq.set(filter.field, filter.value);
                    }));
                }
                /** @type {?} */
                const sortinManager = this.gridApi.getSortModel();
                if (sortinManager !== null && sortinManager.length > 0) {
                    if (parmsQueryReq.has('_sort')) {
                        parmsQueryReq.delete('_sort');
                    }
                    parmsQueryReq = parmsQueryReq.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
                }
                if (parmsQueryReq.has('_start')) {
                    parmsQueryReq.delete('_start');
                }
                parmsQueryReq = parmsQueryReq.set('_start', '1');
                this.page = 1;
                this.gridRequest.url = this.gridReqURL;
                this.gridUpdateRequestCall(this.gridRequest, parmsQueryReq);
                this.searchCriteria = [...searchCriteria];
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
                    this.gridApi.setSortModel(null);
                    this.searchCriteria = new Array();
                    this.searchComp.removeAll();
                    this.filterQuery = new HttpParams();
                    /** @type {?} */
                    const queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
                    if (queryKeys.length > 0) {
                        queryKeys.forEach((/**
                         * @param {?} key
                         * @return {?}
                         */
                        key => {
                            /** @type {?} */
                            let value = this.gridRequest.params ? this.gridRequest.params.get(key) : null;
                            this.filterQuery = this.filterQuery.set(key, value);
                        }));
                    }
                    this.filterQuery = this.filterQuery.set('_start', '1');
                    this.page = 1;
                    this.gridRequestCall(this.gridRequest, this.filterQuery);
                    /** @type {?} */
                    const arg = {
                        eventtype: EventType.RELOAD
                    };
                    this.gridEvent.emit(arg);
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
                if (col.exportToCol != null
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
                        if (col.exportToCol != null &&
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
                            if (col.exportToCol != null &&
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
            const exportData = this.getData(exportColumnHeaders);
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
            let headers = [];
            this.gridOptions.columnDefs.forEach((/**
             * @param {?} gridCol
             * @param {?} index
             * @return {?}
             */
            (gridCol, index) => {
                if ((!gridCol.hide) &&
                    gridCol.exporterSuppressExport !== true) {
                    headers.push({
                        name: gridCol.field,
                        displayName: gridCol.headerName,
                        width: gridCol.width,
                        exportToCol: gridCol.gridCol,
                        align: gridCol.type === 'number' ? 'right' : 'left'
                    });
                }
            }));
            headers = headers.slice(0, 11);
            return headers;
        });
        this.getData = (/**
         * @param {?} columnHeader
         * @return {?}
         */
        (columnHeader) => {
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
                    columnHeader.forEach((/**
                     * @param {?} gridCol
                     * @param {?} index
                     * @return {?}
                     */
                    (gridCol, index) => {
                        /** @type {?} */
                        const cellValue = row[gridCol.name];
                        /** @type {?} */
                        const extractedField = {
                            value: this.exporterFieldCallback(row, gridCol, cellValue)
                        };
                        extractedRow.push(extractedField);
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
            docDefinition.footer = (/**
             * @param {?} currentPage
             * @param {?} pageCount
             * @return {?}
             */
            function (currentPage, pageCount) {
                return {
                    text: currentPage.toString() + ' of ' + pageCount.toString(),
                    style: 'footerStyle'
                };
            });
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
         * @param {?=} filterQuery
         * @return {?}
         */
        (request, filterQuery) => {
            this.gridRequestCall(request, filterQuery);
        });
        this.gridRequestCall = (/**
         * @param {?} gridRequest
         * @param {?} filterQuery
         * @return {?}
         */
        (gridRequest, filterQuery) => {
            this.watcherSubscription = this.gridService.getData(gridRequest, filterQuery, this.gridRequest.headers).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                this.gridOptions.rowData = response._embedded[this.node];
                ///this.gridId = response.additionalParams['gridId'];
                if (response._links !== null &&
                    response._links !== undefined &&
                    response._links.self !== null &&
                    response._links.self !== undefined) {
                    /** @type {?} */
                    const parmValue = getURLParameter(response._links.self.href, '_num');
                    this.additionalParams.pageSize = parseInt(parmValue);
                    /** @type {?} */
                    const parmValueTotal = getURLParameter(response._links.self.href, '_count');
                    this.additionalParams.totalCount = parseInt(parmValueTotal);
                }
                else {
                    this.additionalParams.pageSize = response.count;
                }
                this.links = response._links;
                this.gridOptions.api.setRowData(this.gridOptions.rowData);
                /// this.additionalParams = response.additionalParams;
                ///this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
                this.changeDetecorRef.markForCheck();
                if (this.gridApi.api && this.gridApi.api.sizeColumnsToFit) {
                    this.gridApi.api.sizeColumnsToFit();
                }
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
         * @param {?} pageNumber
         * @return {?}
         */
        (pageRequest, pageNumber) => {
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
        this.gridReqURL = this.gridRequest.url;
        // this.gridReqParams = this.gridRequest.params;
        this.globalResource = this.config.configservice.Resource;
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
        this.defaultColDef = {
            sortable: true,
            filter: false,
            resizable: true
        };
        if (this.allowRowSelection) {
            this.defaultColDef.checkboxSelection = isFirstColumn;
        }
        ;
        if (this.allowRowSelection && this.rowSelection == RowSelectionType.MULTI) {
            this.defaultColDef.headerCheckboxSelection = isFirstColumn;
        }
        ;
        this.gridEventSubscription = this.commonServiceEvent.gridEvent
            .subscribe((/**
         * @param {?} gridRequestEvent
         * @return {?}
         */
        (gridRequestEvent) => {
            switch (gridRequestEvent.eventtype) {
                case EventType.RELOAD:
                    this.gridRequestCall(gridRequestEvent.gridConfiguration, gridRequestEvent.gridConfiguration.params);
                    break;
                default:
                    break;
            }
        }));
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this.filterQuery = null;
        this.gridRequest = null;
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
     * @param {?} params
     * @return {?}
     */
    onGridReady(params) {
        this.gridApi = params.api;
        this.gridColumnApi = params.columnApi;
        this.gridService.getData(this.gridRequest, this.gridRequest.params, this.gridRequest.headers).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            this.commonServiceEvent.gridSelectedRows = Immutable.List([]);
            this.gridOptions.api.setColumnDefs(this.gridOptions.columnDefs);
            this.gridOptions.rowData = response._embedded[this.node];
            this.gridOptions.api.setRowData(this.gridOptions.rowData);
            if (response._links !== null &&
                response._links !== undefined &&
                response._links.self !== null &&
                response._links.self !== undefined) {
                /** @type {?} */
                const parmValue = getURLParameter(response._links.self.href, '_num');
                this.additionalParams.pageSize = parseInt(parmValue);
                /** @type {?} */
                const parmValueTotal = getURLParameter(response._links.self.href, '_count');
                this.additionalParams.totalCount = parseInt(parmValueTotal);
            }
            else {
                this.additionalParams.pageSize = response.count;
            }
            this.links = response._links;
            //// this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
            this.changeDetecorRef.markForCheck();
            if (this.sharedParameter && response[this.sharedParameter]) {
                this.label = (response[this.sharedParameter].label) ?
                    response[this.sharedParameter].label : this.label;
            }
            if (params.api && params.api.sizeColumnsToFit) {
                params.api.sizeColumnsToFit();
            }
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
        if (params.api && params.api.sizeColumnsToFit) {
            params.api.sizeColumnsToFit();
        }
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
            /** @type {?} */
            const queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            (key) => {
                /** @type {?} */
                let value = this.gridRequest.params ? this.gridRequest.params.get(key) : null;
                if (value === undefined || value == null) {
                    value = this.filterQuery.get(key);
                }
                filterQuery = filterQuery.append(key, value);
            }));
            for (let i = 0; i < columns.length; i++) {
                /** @type {?} */
                const filterVal = filterManager[columns[i]].filterPromise.resolution.getModel();
                if (filterVal && filterVal.filter && filterVal.filter !== '') {
                    filterQuery = filterQuery.append(columns[i], filterVal.filter);
                }
            }
            this.gridUpdateRequestCall(this.gridRequest, this.gridRequest.params);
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
            let parmsQueryReq = new HttpParams();
            parmsQueryReq = parmsQueryReq.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
            /** @type {?} */
            const initialQueryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            // // const filterQueryKeys = this.filterQuery ? this.filterQuery.keys() : [];
            initialQueryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            (key) => {
                if (key.indexOf('_sort') < 0) {
                    parmsQueryReq = parmsQueryReq.append(key, this.gridRequest.params.get(key));
                }
            }));
            if (this.searchCriteria.length > 0) {
                this.searchCriteria.forEach((/**
                 * @param {?} filter
                 * @return {?}
                 */
                filter => {
                    if (parmsQueryReq.has(filter.field)) {
                        parmsQueryReq = parmsQueryReq.delete(filter.field);
                    }
                    parmsQueryReq = parmsQueryReq.set(filter.field, filter.value);
                }));
            }
            if (parmsQueryReq.has('_start')) {
                parmsQueryReq.delete('_start');
            }
            parmsQueryReq = parmsQueryReq.set('_start', (((this.page - 1) * this.additionalParams.pageSize) + 1).toString());
            this.gridUpdateRequestCall(this.gridRequest, parmsQueryReq);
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
                selector: 'dxc-claims-grid',
                template: "<div class=\"row mb-4 grid-margin\">\r\n  <div class=\"col-12 mb-4\">\r\n    <div class=\"card\">\r\n      <div class=\"card-body grid-card-body\">\r\n        <div class=\"paginator-container\" #assuregrid>\r\n          <div className=\"test-case\" id=\"fillParent-size\" class=\"outer-div\">\r\n            <dxc-box size=\"fillParent\" margin=\"\" padding=\"\">\r\n              <div class=\"w-50 pt-1 pb-1 ml-1\">\r\n                <dxc-claims-search #searchcomp [widthcontent]=\"searchBoxWidth\" [filterList]=\"gridOptions?.columnDefs\"\r\n                  (resultSet)=\"searchCall($event)\" (searchEvent)=\"searchChange($event)\">\r\n                </dxc-claims-search>\r\n              </div>\r\n              <div class=\"w-50 pt-2 pb-2\">\r\n                <dxc-claims-paginator *ngIf=\"allowPaging && displayPanel\" [totalItems]=\"additionalParams.totalCount\"\r\n                  [itemsPerPage]=\"additionalParams.pageSize\" [currentPage]=\"page\"\r\n                  (nextFunction)=\"pagingCall($event,  pagingAction.Next)\"\r\n                  (prevFunction)=\"pagingCall($event, pagingAction.Prev)\"\r\n                  (firstFunction)=\"pagingCall($event,  pagingAction.First)\"\r\n                  (lastFunction)=\"pagingCall($event,  pagingAction.Last)\" [paginationActions]=\"paginationActions\" class=\"float-right pt-2\">\r\n                </dxc-claims-paginator>\r\n\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"refresh\" class=\"pt-3 pb-3\">\r\n                <dxc-claims-button id=\"gridrefresh\" [title]=\"globalResource.tltrefresh\" iconname=\"refresh\"\r\n                  [border]=\"false\" (onclick)=\"gridActionChange(gridAction.REFRESH)\"></dxc-claims-button>\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"setting\" class=\"pt-3 pb-3\">\r\n                <dxc-claims-button id=\"gridsetting\" [title]=\"globalResource['uxmdimenu.gridconfig']\"\r\n                  [matMenuTriggerFor]=\"gridaction\" iconname=\"settings\" [border]=\"false\"></dxc-claims-button>\r\n                <mat-menu #gridaction=\"matMenu\">\r\n                  <ng-container *ngFor=\"let action of gridActionOptions\">\r\n                    <ng-template *ngIf=\"action.triggerFor;then showBlock; else notShowBlock\">\r\n                    </ng-template>\r\n                    <ng-template #showBlock>\r\n                      <dxc-select (valueChange)=\"visibilityChange($event)\" [(value)]=\"visibilitySelected\"\r\n                        multiple=\"true\" size=\"small\" label=\"\" [options]=\"columnVisibiltyOptions\"></dxc-select>\r\n                    </ng-template>\r\n                    <ng-template #notShowBlock>\r\n                      <a href=\"javascript:void(0);\" target=\"_self\" mat-menu-item\r\n                        (click)=\"gridActionChange(action.value)\" *ngIf=\"!action.hide\" [attr.label]=\"globalResource[action.name]\r\n                      && globalResource[action.name] !== '' ?\r\n                      globalResource[action.name]: action.label\">\r\n                        <mat-icon aria-hidden=\"false\" aria-label=\"action.label\">{{action.iconName}}</mat-icon>\r\n                        <ng-container\r\n                          *ngIf=\"globalResource[action.name] && globalResource[action.name] !== ''; else noresource\">\r\n                          {{globalResource[action.name]}}\r\n                        </ng-container>\r\n                        <ng-template #noresource>\r\n                          {{action.label}}\r\n                        </ng-template>\r\n                      </a>\r\n                    </ng-template>\r\n                  </ng-container>\r\n                </mat-menu>\r\n              </div>\r\n              <div [hidden]=\"displayPanel\" class=\"btn-refresh-grid\">\r\n                <span (click)=\"openPanel()\">\r\n                  <a target=\"_self\">\r\n                    <span class=\"material-icons\">\r\n                      keyboard_backspace\r\n                    </span>\r\n                  </a>\r\n                </span>\r\n              </div>\r\n            </dxc-box>\r\n          </div>\r\n          <ag-grid-angular #agGrid style=\"max-height: calc(100vh - 370px); min-height: 200px; height: 240px;\"\r\n            id=\"myGrid\" class=\"ag-theme-balham ag-grid\" [gridOptions]=\"gridOptions\" (gridReady)=\"onGridReady($event)\"\r\n            (columnResized)=\"onColumnResized($event)\" (filterChanged)=\"onFilterChanged($event)\"\r\n            (sortChanged)=\"onSortChanged($event)\" (filterModified)=\"onFilterModified($event);\"\r\n            [frameworkComponents]=\"frameworkComponents\" [components]=\"components\"\r\n            (selectionChanged)=\"onSelectionChanged($event)\" [rowSelection]=\"rowSelection\"\r\n            [suppressRowClickSelection]=\"true\" [defaultColDef]=\"defaultColDef\"\r\n            (firstDataRendered)=\"onFirstDataRendered($event)\" [floatingFilter]=\"false\">\r\n          </ag-grid-angular>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalVisibilityOpen\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"gridColumnModalVisibilityClose()\">\r\n  <h3 matSubheader>{{resource?.columndisplaylabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columndisplaysave\">\r\n    <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <dxc-checkbox [(checked)]=\"!column.hide\" [label]=\"column.headerName\" labelPosition=\"after\"\r\n        (checkedChange)=\"columnSelection(column)\">\r\n      </dxc-checkbox>\r\n      <mat-label>{{column.headerName}}</mat-label>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalOpen\" isCloseVisible=\"true\" (onCloseClick)=\"gridColumnModalClose()\">\r\n  <h3 matSubheader>{{resource?.columneditlabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columneditsave\">\r\n    <!-- <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a> -->\r\n    <dxc-claims-button iconname=\"save\" (onclick)=\"saveState()\"></dxc-claims-button>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <mat-form-field class=\"example-full-width\">\r\n        <mat-label>{{column.headerName}}</mat-label>\r\n        <input matInput placeholder=\"column.headerName\" [(ngModel)]=\"column.headerName\" (blur)=\"onHeaderChange(column)\">\r\n      </mat-form-field>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                styles: [".outer-div{background-color:#fff!important}.box-height{height:50px}.search-box{background-color:#617888!important;margin:2px}.paginator{float:right;position:absolute;right:4%}.bar-icon{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:4%;top:3%}.bar-icon2{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:2%;top:3%}.image-icon{display:block;margin-left:18px}dxc-paginator::ng-deep .paginator-container{display:-webkit-box;display:flex;height:50px;background-color:#d1d9e0!important}dxc-paginator::ng-deep .paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}dxc-paginator::ng-deep .labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:12px}dxc-paginator::ng-deep .mat-flat-button{padding:8px;min-width:calc(100% - 22px);border-radius:4px;width:100%;line-height:14px;font-size:8px;font-weight:500;white-space:normal;letter-spacing:1px}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}.nameSearch{width:100%;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;background:0 0;outline:initial!important;border-radius:15px;line-height:1;border:1px solid #8f8f8f;color:#3a3a3a;height:initial}.card{border:initial;background:#fff;border-radius:.75rem;box-shadow:0 1px 15px rgba(0,0,0,.04),0 1px 6px rgba(0,0,0,.04)}.buttonHover{background-color:rgba(60,64,67,.08);border-radius:50%;padding:8px;outline:0}.numbers{background-color:rgba(60,64,67,.08);border-radius:4px;height:36px;min-width:80px;outline:0}.grid-card-body{padding:0!important}.grid-margin{margin:0!important}.refreshicon{display:-webkit-box;display:flex;text-align:center;right:0;float:right;margin-top:10px;position:inherit}.settingicon{display:-webkit-box;display:flex;text-align:center;margin-right:15px;right:0;float:right;margin-top:10px;position:inherit}.btn-refresh-grid{display:-webkit-box;display:flex;text-align:center;margin-right:15px;margin-top:20px;position:inherit;z-index:999}"]
            }] }
];
/** @nocollapse */
GridComponent.ctorParameters = () => [
    { type: GridService },
    { type: GridHelper },
    { type: ResizeService },
    { type: ConfigurationsetupService },
    { type: ChangeDetectorRef }
];
GridComponent.propDecorators = {
    field: [{ type: ViewChild, args: ['assuregrid', { read: ElementRef, static: false },] }],
    searchComp: [{ type: ViewChild, args: ['searchcomp', { static: false },] }],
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
    GridComponent.prototype.searchComp;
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
    GridComponent.prototype.filterQuery;
    /** @type {?} */
    GridComponent.prototype.hideGridSection;
    /** @type {?} */
    GridComponent.prototype.pagingAction;
    /** @type {?} */
    GridComponent.prototype.searchCriteria;
    /** @type {?} */
    GridComponent.prototype.globalResource;
    /**
     * @type {?}
     * @private
     */
    GridComponent.prototype.gridReqURL;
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
    GridComponent.prototype.config;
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
/**
 * @param {?} url
 * @param {?} parameter
 * @return {?}
 */
function removeURLParameter(url, parameter) {
    //prefer to use l.search if you have a location/link object
    /** @type {?} */
    var urlparts = url.split('?');
    if (urlparts.length >= 2) {
        /** @type {?} */
        var prefix = encodeURIComponent(parameter) + '=';
        /** @type {?} */
        var pars = urlparts[1].split(/[&;]/g);
        //reverse iteration as may be destructive
        for (var i = pars.length; i-- > 0;) {
            //idiom for string.startsWith
            if (pars[i].lastIndexOf(prefix, 0) !== -1) {
                pars.splice(i, 1);
            }
        }
        url = urlparts[0] + '?' + pars.join('&');
        return url;
    }
    else {
        return url;
    }
}
/**
 * @param {?} url
 * @param {?} parameter
 * @return {?}
 */
function getURLParameter(url, parameter) {
    /** @type {?} */
    let value = '';
    /** @type {?} */
    const urlparts = url.split('?');
    if (urlparts.length >= 2) {
        /** @type {?} */
        const prefix = encodeURIComponent(parameter) + '=';
        /** @type {?} */
        const pars = urlparts[1].split(/[&;]/g);
        for (let i = pars.length; i-- > 0;) {
            if (pars[i].lastIndexOf(prefix, 0) !== -1) {
                value = pars[i].split('=')[1];
                break;
            }
        }
        return value;
    }
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2dyaWQvZ3JpZC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsZUFBZSxFQUFXLE1BQU0sOEJBQThCLENBQUM7QUFDeEUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDRCQUE0QixDQUFDO0FBQzNELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxjQUFjLENBQUM7QUFDNUMsT0FBTyxFQUNMLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFDOUMsdUJBQXVCLEVBQUUsaUJBQWlCLEVBQzFDLFNBQVMsRUFBRSxVQUFVLEVBQ3RCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sS0FBSyxTQUFTLE1BQU0sV0FBVyxDQUFDO0FBRXZDLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxZQUFZLENBQUM7QUFDcEMsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGtDQUFrQyxDQUFDO0FBQy9ELE9BQU8sRUFDVSxTQUFTLEVBQ2IsZ0JBQWdCLEVBQzVCLE1BQU0sOEJBQThCLENBQUM7QUFDdEMsT0FBTyxFQUFZLE9BQU8sRUFBZ0MsTUFBTSwwQ0FBMEMsQ0FBQztBQUMzRyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsd0JBQXdCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUMvRixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFFdkQsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUNuRSxPQUFPLEVBQUUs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QVcsQ0FBQyxNQUFNLEVBQUUsQ0FBQyxDQUFDLEtBQUssQ0FBQyxDQUFDLEVBQUU7Z0JBQ3pDLEtBQUssR0FBRyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDO2dCQUM5QixNQUFNO2FBQ1A7U0FDRjtRQUNELE9BQU8sS0FBSyxDQUFDO0tBQ2Q7QUFDSCxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgU2VhcmNoQ29tcG9uZW50LCBJRmlsdGVyIH0gZnJvbSAnLi8uLi9zZWFyY2gvc2VhcmNoLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBSZXNpemVTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zaXplLWRldGVjdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBQYWdpbmdBY3Rpb24gfSBmcm9tICcuL2dyaWRhY3Rpb24nO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsXHJcbiAgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksIENoYW5nZURldGVjdG9yUmVmLCBPbkNoYW5nZXMsIERvQ2hlY2ssXHJcbiAgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBBZnRlclZpZXdJbml0LCBPbkRlc3Ryb3lcclxufSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0ICogYXMgSW1tdXRhYmxlIGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IFN1YnNjcmlwdGlvbiB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBzYXZlQXMgfSBmcm9tICdmaWxlLXNhdmVyJztcclxuaW1wb3J0IHsgR3JpZFNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9ncmlkL2dyaWQuc2VydmljZSc7XHJcbmltcG9ydCB7XHJcbiAgSUV2ZW50UmVxdWVzdCwgRXZlbnRUeXBlLCBJRXZlbnRSZXNwb25zZSxcclxuICBJUmVzb3VyY2UsIFJvd1NlbGVjdGlvblR5cGVcclxufSBmcm9tICcuLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QsIElSZXNwb25zZSwgSUFkZGl0aW9uYWxQYXJhbXMgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgQ2VsbHJlbmRlckNvbXBvbmVudCB9IGZyb20gJy4vY2VsbHJlbmRlci9jZWxscmVuZGVyLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IFNpbXBsZWNlbGxjbGlja0NvbXBvbmVudCB9IGZyb20gJy4vc2ltcGxlY2VsbGNsaWNrcmVuZGVyZXIvc2ltcGxlY2VsbGNsaWNrLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEdyaWRIZWxwZXIgfSBmcm9tICcuLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcclxuaW1wb3J0IHsgR3JpZE9wdGlvbnMsIENvbERlZiwgTW9kdWxlIH0gZnJvbSAnYWctZ3JpZC1jb21tdW5pdHknO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBFQWN0aW9uIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IGdyaWRhY3Rpb24sIEFjdGlvbiB9IGZyb20gJy4uL2dyaWQvZ3JpZGFjdGlvbic7XHJcbmltcG9ydCBwZGZNYWtlIGZyb20gJ3BkZm1ha2UvYnVpbGQvcGRmbWFrZSc7XHJcbmltcG9ydCBwZGZGb250cyBmcm9tICdwZGZtYWtlL2J1aWxkL3Zmc19mb250cyc7XHJcbnBkZk1ha2UudmZzID0gcGRmRm9udHMucGRmTWFrZS52ZnM7XHJcbmltcG9ydCAqIGFzIFhMU1ggZnJvbSAneGxzeCc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgZGVsYXksIGZpbHRlciB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWdyaWQnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9ncmlkLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9ncmlkLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2hcclxufSlcclxuZXhwb3J0IGNsYXNzIEdyaWRDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHMgQWZ0ZXJWaWV3SW5pdCwgT25EZXN0cm95IHtcclxuICBAVmlld0NoaWxkKCdhc3N1cmVncmlkJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGZpZWxkOiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ3NlYXJjaGNvbXAnLCB7IHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoQ29tcDogU2VhcmNoQ29tcG9uZW50O1xyXG5cclxuICBncmlkQXBpO1xyXG4gIGdyaWRDb2x1bW5BcGk7XHJcbiAgcGFnZSA9IDE7XHJcbiAgZnJhbWV3b3JrQ29tcG9uZW50cyA9IHsgY2VsbFJlbmRlcmVyOiBDZWxscmVuZGVyQ29tcG9uZW50LCBzaW1wbGVjZWxsQ2xpY2tSZW5kZXJlcjogU2ltcGxlY2VsbGNsaWNrQ29tcG9uZW50IH07XHJcbiAgY29tcG9uZW50cyA9IHsgc2ltcGxlQ2VsbFJlbmRlcmVyOiBTaW1wbGVDZWxsUmVuZGVyZXIgfTtcclxuICBzaG93bWVudSA9IGZhbHNlO1xyXG4gIHRvZ2dsZSA9IEltbXV0YWJsZS5NYXAoe30pO1xyXG4gIGdyaWRPcHRpb25zOiBHcmlkT3B0aW9ucztcclxuICBwcml2YXRlIHdhdGNoZXJTdWJzY3JpcHRpb247XHJcbiAgZ3JpZEV2ZW50U3Vic2NyaXB0aW9uOiBTdWJzY3JpcHRpb247XHJcbiAgYWRkaXRpb25hbFBhcmFtczogSUFkZGl0aW9uYWxQYXJhbXMgPSB7IGdyaWRJZDogJycsIHRvdGFsQ291bnQ6IC0xLCBwYWdlU2l6ZTogMCB9O1xyXG4gIGNoZWNrZWQgPSB0cnVlO1xyXG4gIHBhZ2luYXRpb25BY3Rpb25zOiBBcnJheTxzdHJpbmc+ID0gWydwcmV2JywgJ25leHQnLCAnZmlyc3QnLCAnbGFzdCddO1xyXG4gIHZpc2liaWxpdHlTZWxlY3RlZCA9IFtdO1xyXG4gIGFjdGlvblNlbGVjdGVkID0gJyc7XHJcbiAgY29sdW1uVmlzaWJpbHR5T3B0aW9uczogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9W107XHJcbiAgZ3JpZEFjdGlvbk9wdGlvbnMgPSBncmlkYWN0aW9uO1xyXG4gIGdyaWRDb2x1bW5Nb2RhbE9wZW4gPSBmYWxzZTtcclxuICBncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbiA9IGZhbHNlO1xyXG4gIGdyaWRBY3Rpb24gPSBBY3Rpb247XHJcbiAgcGRmTWFrZSA9IHBkZk1ha2U7XHJcbiAgcmVzb3VyY2U6IElSZXNvdXJjZTtcclxuICBzZWFyY2hCb3hXaWR0aCA9IDA7XHJcbiAgcGFnaW5hdG9yV2lkdGggPSAzNTA7XHJcbiAgZGVmYXVsdENvbERlZjtcclxuICBkaXNwbGF5UGFuZWwgPSB0cnVlO1xyXG4gIGxpbmtzOiBhbnk7XHJcbiAgZmlsdGVyUXVlcnk6IEh0dHBQYXJhbXM7XHJcbiAgaGlkZUdyaWRTZWN0aW9uID0gZmFsc2U7XHJcbiAgcGFnaW5nQWN0aW9uID0gUGFnaW5nQWN0aW9uO1xyXG4gIHNlYXJjaENyaXRlcmlhOiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIGdsb2JhbFJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIHByaXZhdGUgZ3JpZFJlcVVSTCA9ICcnO1xyXG4gIC8vIHByaXZhdGUgZ3JpZFJlcVBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1pbnB1dC1yZW5hbWVcclxuICBASW5wdXQoJ2dyaWRpZCcpIGdyaWRJZDogc3RyaW5nO1xyXG4gIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8taW5wdXQtcmVuYW1lXHJcbiAgQElucHV0KCdncmlkcmVxdWVzdCcpIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlJykgcmVzcG91cmNlQVBJOiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2dyaWRzdGF0ZXJlcXVlc3QnKSBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3BhZ2luZycpIGFsbG93UGFnaW5nID0gZmFsc2U7XHJcbiAgQElucHV0KCdzZXJ2ZXJzaWRlZmlsdGVyJykgYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyID0gZmFsc2U7XHJcbiAgQElucHV0KCdjbGllbnRzaWRlZmlsdGVyJykgYWxsb3dDbGVpbnRTaWRlRmlsdGVyID0gZmFsc2U7XHJcbiAgQElucHV0KCdzZXJ2ZXJzaWRlc29ydCcpIGFsbG93U2VydmVyU2lkZVNvcnQgPSBmYWxzZTtcclxuICBASW5wdXQoJ2NsaWVudHNpZGVzb3J0JykgYWxsb3dDbGllbnRTaWRlU29ydCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnYWxsb3dyb3dzZWxlY3Rpb24nKSBhbGxvd1Jvd1NlbGVjdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgncm93c2VsZWN0aW9uJykgcm93U2VsZWN0aW9uID0gUm93U2VsZWN0aW9uVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCd3aWR0aCcpIHdpZHRoID0gMDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWwgPSAnJztcclxuICBASW5wdXQoJ3NoYXJlZHBhcmFtZXRlcicpIHNoYXJlZFBhcmFtZXRlciA9ICcnO1xyXG4gIEBJbnB1dCgpIG5vZGUgPSAnJztcclxuICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLW91dHB1dC1yZW5hbWVcclxuICBAT3V0cHV0KCdncmlkRXZlbnQnKSBncmlkRXZlbnQ6IEV2ZW50RW1pdHRlcjxJRXZlbnRSZXNwb25zZT4gPSBuZXcgRXZlbnRFbWl0dGVyPElFdmVudFJlc3BvbnNlPigpO1xyXG4gIGlucHV0VmFsdWUgPSAnJztcclxuXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGdyaWRTZXJ2aWNlOiBHcmlkU2VydmljZSxcclxuICAgIHByaXZhdGUgY29tbW9uU2VydmljZUV2ZW50OiBHcmlkSGVscGVyLFxyXG4gICAgcHJpdmF0ZSByZXNpemVTZXJ2aWNlOiBSZXNpemVTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNoYW5nZURldGVjb3JSZWY6IENoYW5nZURldGVjdG9yUmVmKSB7XHJcbiAgICBzdXBlcigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmdyaWRSZXFVUkwgPSB0aGlzLmdyaWRSZXF1ZXN0LnVybDtcclxuICAgIC8vIHRoaXMuZ3JpZFJlcVBhcmFtcyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zO1xyXG4gICAgdGhpcy5nbG9iYWxSZXNvdXJjZSA9IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2U7XHJcbiAgICB0aGlzLnJlc2l6ZVNlcnZpY2Uub25SZXNpemUkXHJcbiAgICAgIC5waXBlKGRlbGF5KDApKVxyXG4gICAgICAuc3Vic2NyaWJlKHggPT4ge1xyXG4gICAgICAgIGlmICh4ID4gMikge1xyXG4gICAgICAgICAgdGhpcy5oaWRlR3JpZFNlY3Rpb24gPSBmYWxzZTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5oaWRlR3JpZFNlY3Rpb24gPSB0cnVlO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zID0gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQubG9hZEdyaWRPcHRpb25zKHRoaXMpO1xyXG4gICAgdGhpcy5ncmlkU2VydmljZS5nZXRTdGF0ZSh0aGlzLmdyaWRTdGF0ZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzID0gSlNPTi5wYXJzZShyZXNwb25zZSkuY29sdW1ucztcclxuICAgICAgdGhpcy5jb2x1bW5WaXNpYmlsdHlPcHRpb25zID1cclxuICAgICAgICB0aGlzLnByb2Nlc3NDb2x1bW5WaXNpYmlsdHlTdGF0ZSh0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMpO1xyXG4gICAgICBpZiAodGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhLmxlbmd0aCA+IDApIHtcclxuICAgICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRDb2x1bW5EZWZzKHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0UmVzb3VyY2UodGhpcy5yZXNwb3VyY2VBUEkpLnN1YnNjcmliZSgocmVzb3VyY2U6IElSZXNvdXJjZSkgPT4ge1xyXG4gICAgICB0aGlzLnJlc291cmNlID0gcmVzb3VyY2U7XHJcbiAgICB9KTtcclxuXHJcblxyXG4gICAgdGhpcy5kZWZhdWx0Q29sRGVmID0ge1xyXG4gICAgICBzb3J0YWJsZTogdHJ1ZSxcclxuICAgICAgZmlsdGVyOiBmYWxzZSxcclxuICAgICAgcmVzaXphYmxlOiB0cnVlXHJcbiAgICB9O1xyXG5cclxuICAgIGlmICh0aGlzLmFsbG93Um93U2VsZWN0aW9uKSB7XHJcbiAgICAgIHRoaXMuZGVmYXVsdENvbERlZi5jaGVja2JveFNlbGVjdGlvbiA9IGlzRmlyc3RDb2x1bW47XHJcbiAgICB9O1xyXG4gICAgaWYgKHRoaXMuYWxsb3dSb3dTZWxlY3Rpb24gJiYgdGhpcy5yb3dTZWxlY3Rpb24gPT0gUm93U2VsZWN0aW9uVHlwZS5NVUxUSSkge1xyXG4gICAgICB0aGlzLmRlZmF1bHRDb2xEZWYuaGVhZGVyQ2hlY2tib3hTZWxlY3Rpb24gPSBpc0ZpcnN0Q29sdW1uO1xyXG4gICAgfTtcclxuXHJcbiAgICB0aGlzLmdyaWRFdmVudFN1YnNjcmlwdGlvbiA9IHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRFdmVudFxyXG4gICAgICAuc3Vic2NyaWJlKChncmlkUmVxdWVzdEV2ZW50OiBJRXZlbnRSZXF1ZXN0KSA9PiB7XHJcbiAgICAgICAgc3dpdGNoIChncmlkUmVxdWVzdEV2ZW50LmV2ZW50dHlwZSkge1xyXG4gICAgICAgICAgY2FzZSBFdmVudFR5cGUuUkVMT0FEOlxyXG4gICAgICAgICAgICB0aGlzLmdyaWRSZXF1ZXN0Q2FsbChncmlkUmVxdWVzdEV2ZW50LmdyaWRDb25maWd1cmF0aW9uLCBncmlkUmVxdWVzdEV2ZW50LmdyaWRDb25maWd1cmF0aW9uLnBhcmFtcyk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICB9XHJcblxyXG4gIG5nT25EZXN0cm95KCkge1xyXG4gICAgdGhpcy5maWx0ZXJRdWVyeSA9IG51bGw7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gbnVsbDtcclxuICB9XHJcbiAgb25TY3JvbGwoKSB7XHJcbiAgICBjb25zb2xlLmxvZygnc2Nyb2xsZWQhIScpO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCkge1xyXG4gICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIGNvbnNvbGUubG9nKHRoaXMuZmllbGQpO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoQ2hhbmdlID0gKGFjdGlvbikgPT4ge1xyXG4gICAgc3dpdGNoIChhY3Rpb24pIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLkZPQ1VTOlxyXG4gICAgICAgIHRoaXMuY2FsY1N0eWxlKGZhbHNlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9wZW5QYW5lbCA9ICgpID0+IHtcclxuICAgIHRoaXMuY2FsY1N0eWxlKHRydWUpO1xyXG4gIH1cclxuXHJcbiAgb25HcmlkUmVhZHkocGFyYW1zKSB7XHJcbiAgICB0aGlzLmdyaWRBcGkgPSBwYXJhbXMuYXBpO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpID0gcGFyYW1zLmNvbHVtbkFwaTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0RGF0YSh0aGlzLmdyaWRSZXF1ZXN0LCB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcywgdGhpcy5ncmlkUmVxdWVzdC5oZWFkZXJzKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRTZWxlY3RlZFJvd3MgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldENvbHVtbkRlZnModGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzKTtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhID0gcmVzcG9uc2UuX2VtYmVkZGVkW3RoaXMubm9kZV07XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldFJvd0RhdGEodGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhKTtcclxuXHJcbiAgICAgIGlmIChyZXNwb25zZS5fbGlua3MgIT09IG51bGwgJiZcclxuICAgICAgICByZXNwb25zZS5fbGlua3MgIT09IHVuZGVmaW5lZCAmJlxyXG4gICAgICAgIHJlc3BvbnNlLl9saW5rcy5zZWxmICE9PSBudWxsICYmXHJcbiAgICAgICAgcmVzcG9uc2UuX2xpbmtzLnNlbGYgIT09IHVuZGVmaW5lZFxyXG4gICAgICApIHtcclxuICAgICAgICBjb25zdCBwYXJtVmFsdWUgPSBnZXRVUkxQYXJhbWV0ZXIocmVzcG9uc2UuX2xpbmtzLnNlbGYuaHJlZiwgJ19udW0nKTtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMucGFnZVNpemUgPSBwYXJzZUludChwYXJtVmFsdWUpO1xyXG4gICAgICAgIGNvbnN0IHBhcm1WYWx1ZVRvdGFsID0gZ2V0VVJMUGFyYW1ldGVyKHJlc3BvbnNlLl9saW5rcy5zZWxmLmhyZWYsICdfY291bnQnKTtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMudG90YWxDb3VudCA9IHBhcnNlSW50KHBhcm1WYWx1ZVRvdGFsKTtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMucGFnZVNpemUgPSByZXNwb25zZS5jb3VudDtcclxuICAgICAgfVxyXG4gICAgICB0aGlzLmxpbmtzID0gcmVzcG9uc2UuX2xpbmtzO1xyXG4gICAgICAvLy8vIHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRBZGRpdG9uYWxQYXJhbXModGhpcy5ncmlkSWQsIHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXMpO1xyXG4gICAgICB0aGlzLmNoYW5nZURldGVjb3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICAgIGlmICh0aGlzLnNoYXJlZFBhcmFtZXRlciAmJiByZXNwb25zZVt0aGlzLnNoYXJlZFBhcmFtZXRlcl0pIHtcclxuICAgICAgICB0aGlzLmxhYmVsID0gKHJlc3BvbnNlW3RoaXMuc2hhcmVkUGFyYW1ldGVyXS5sYWJlbCkgP1xyXG4gICAgICAgICAgcmVzcG9uc2VbdGhpcy5zaGFyZWRQYXJhbWV0ZXJdLmxhYmVsIDogdGhpcy5sYWJlbDtcclxuICAgICAgfVxyXG4gICAgICBpZiAocGFyYW1zLmFwaSAmJiBwYXJhbXMuYXBpLnNpemVDb2x1bW5zVG9GaXQpIHtcclxuICAgICAgICBwYXJhbXMuYXBpLnNpemVDb2x1bW5zVG9GaXQoKTtcclxuICAgICAgfVxyXG4gICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICBwYXJhbXMuYXBpLnJlc2V0Um93SGVpZ2h0cygpO1xyXG4gICAgICB9LCA1MDApO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgY29sdW1uU2VsZWN0aW9uKGNvbHVtbjogYW55KSB7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uVmlzaWJsZShjb2x1bW4uZmllbGQsIGNvbHVtbi5oaWRlKTtcclxuICAgIGNvbHVtbi5oaWRlID0gIWNvbHVtbi5oaWRlO1xyXG4gIH1cclxuXHJcbiAgc2F2ZVN0YXRlID0gKCkgPT4ge1xyXG4gICAgY29uc3QgY29sdW1uU3RhdGUgPSB0aGlzLmdyaWRDb2x1bW5BcGkuZ2V0Q29sdW1uU3RhdGUoKTtcclxuICAgIGNvbnN0IHNvcnRTdGF0ZSA9IHRoaXMuZ3JpZEFwaS5nZXRTb3J0TW9kZWwoKTtcclxuICAgIGNvbnN0IG9yaWdpbmFsQ29sdW1uU3RhdGUgPSB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnM7XHJcblxyXG4gICAgbGV0IGNvbERlZiA9IEltbXV0YWJsZS5MaXN0KFtdKTtcclxuICAgIGNvbERlZiA9IGJ1aWxkQ29sdW1uU3RhdGUob3JpZ2luYWxDb2x1bW5TdGF0ZSwgY29sdW1uU3RhdGUsIHNvcnRTdGF0ZSk7XHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLnNhdmVTdGF0ZShjb2xEZWYudG9BcnJheSgpLCB0aGlzLmdyaWRJZCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICBjb25zb2xlLmxvZyhyZXNwb25zZSk7XHJcbiAgICB9KTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5TdGF0ZShjb2xEZWYpO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbiA9IGZhbHNlO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBvbkZpcnN0RGF0YVJlbmRlcmVkKHBhcmFtcykge1xyXG4gICAgaWYgKHBhcmFtcy5hcGkgJiYgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KSB7XHJcbiAgICAgIHBhcmFtcy5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCgpO1xyXG4gICAgfVxyXG4gIH1cclxuICBvblNlbGVjdGlvbkNoYW5nZWQoZXZlbnQpIHtcclxuICAgIGNvbnN0IHJvdyA9IGV2ZW50LmFwaS5nZXRTZWxlY3RlZE5vZGVzKCk7XHJcbiAgICB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3cocm93KTtcclxuICAgIGNvbnN0IGFyZyA9IHtcclxuICAgICAgZXZlbnR0eXBlOiBFdmVudFR5cGUuU0VMRUNUSU9OXHJcbiAgICB9O1xyXG4gICAgdGhpcy5ncmlkRXZlbnQuZW1pdChhcmcpO1xyXG4gIH1cclxuXHJcbiAgcmVzdG9yZXN0YXRlID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkU2VydmljZS5yZXN0b3JlU3RhdGUodGhpcy5ncmlkSWQpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgY29uc3QgZ3JpZENvbnRleHRNZW51ID0gSW1tdXRhYmxlLk1hcChKU09OLnBhcnNlKHJlc3BvbnNlKSk7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyA9IEpTT04ucGFyc2UocmVzcG9uc2UpLmNvbHVtbnM7XHJcbiAgICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5TdGF0ZShKU09OLnBhcnNlKHJlc3BvbnNlKS5jb2x1bW5zKTtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBwaW5TZWxlY3Rpb24oY29sdW1uOiBhbnksIGtleSkge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblBpbm5lZChjb2x1bW4uZmllbGQsIGtleSk7XHJcbiAgICBjb2x1bW4ucGlubmVkID0ga2V5O1xyXG4gIH1cclxuXHJcbiAgb25IZWFkZXJDaGFuZ2UgPSAoY29sdW1uOiBhbnkpID0+IHtcclxuICAgIGNvbnN0IGNvbCA9IHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uQXBpLmdldENvbHVtbihjb2x1bW4uY29sSWQpO1xyXG5cclxuICAgIC8vIG9idGFpbiB0aGUgY29sdW1uIGRlZmluaXRpb24gZnJvbSB0aGUgY29sdW1uXHJcbiAgICBjb25zdCBjb2xEZWYgPSBjb2wuZ2V0Q29sRGVmKCk7XHJcblxyXG4gICAgLy8gdXBkYXRlIHRoZSBoZWFkZXIgbmFtZVxyXG4gICAgY29sRGVmLmhlYWRlck5hbWUgPSBjb2x1bW4uaGVhZGVyTmFtZTtcclxuXHJcbiAgICAvLyB0aGUgY29sdW1uIGlzIG5vdyB1cGRhdGVkLiB0byByZWZsZWN0IHRoZSBoZWFkZXIgY2hhbmdlLCBnZXQgdGhlIGdyaWQgcmVmcmVzaCB0aGUgaGVhZGVyXHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5yZWZyZXNoSGVhZGVyKCk7XHJcbiAgfVxyXG5cclxuICBvbkZpbHRlckNoYW5nZWQocGFybXMpIHtcclxuICAgIGlmICghdGhpcy5hbGxvd1NlcnZlclNpZGVGaWx0ZXIpIHtcclxuICAgICAgcmV0dXJuO1xyXG4gICAgfVxyXG4gICAgY29uc3QgZmlsdGVyTWFuYWdlciA9IHBhcm1zLmFwaS5maWx0ZXJNYW5hZ2VyLmFsbEZpbHRlcnM7XHJcbiAgICBjb25zdCBjb2x1bW5zOiBBcnJheTxzdHJpbmc+ID0gT2JqZWN0LmtleXMoZmlsdGVyTWFuYWdlcik7XHJcbiAgICBsZXQgZmlsdGVyUXVlcnkgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgaWYgKGNvbHVtbnMubGVuZ3RoID4gMCkge1xyXG4gICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHByZWZlci1mb3Itb2ZcclxuICAgICAgY29uc3QgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgICAgcXVlcnlLZXlzLmZvckVhY2goKGtleSkgPT4ge1xyXG4gICAgICAgIGxldCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkgOiBudWxsO1xyXG4gICAgICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHZhbHVlID09IG51bGwpIHtcclxuICAgICAgICAgIHZhbHVlID0gdGhpcy5maWx0ZXJRdWVyeS5nZXQoa2V5KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgIH0pO1xyXG5cclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBjb2x1bW5zLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgY29uc3QgZmlsdGVyVmFsID0gZmlsdGVyTWFuYWdlcltjb2x1bW5zW2ldXS5maWx0ZXJQcm9taXNlLnJlc29sdXRpb24uZ2V0TW9kZWwoKTtcclxuICAgICAgICBpZiAoZmlsdGVyVmFsICYmIGZpbHRlclZhbC5maWx0ZXIgJiYgZmlsdGVyVmFsLmZpbHRlciAhPT0gJycpIHtcclxuICAgICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKGNvbHVtbnNbaV0sIGZpbHRlclZhbC5maWx0ZXIpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICB0aGlzLmdyaWRVcGRhdGVSZXF1ZXN0Q2FsbCh0aGlzLmdyaWRSZXF1ZXN0LCB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvbkZpbHRlck1vZGlmaWVkKHBhcm1zKSB7XHJcbiAgfVxyXG5cclxuICBvbkNvbHVtblJlc2l6ZWQoZXZlbnQpIHtcclxuICAgIGlmIChldmVudC5maW5pc2hlZCkge1xyXG4gICAgICB0aGlzLmdyaWRBcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvblNvcnRDaGFuZ2VkKHBhcm1zKSB7XHJcbiAgICBpZiAoIXRoaXMuYWxsb3dTZXJ2ZXJTaWRlU29ydCkge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcbiAgICBjb25zdCBzb3J0aW5NYW5hZ2VyID0gcGFybXMuYXBpLmdldFNvcnRNb2RlbCgpO1xyXG4gICAgaWYgKHNvcnRpbk1hbmFnZXIubGVuZ3RoID4gMCkge1xyXG4gICAgICBsZXQgcGFybXNRdWVyeVJlcSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLmFwcGVuZCgnX3NvcnQnLCAoc29ydGluTWFuYWdlclswXS5zb3J0ID09PSAnZGVzYycgPyAnLScgOiAnJykgKyBzb3J0aW5NYW5hZ2VyWzBdLmNvbElkKTtcclxuICAgICAgY29uc3QgaW5pdGlhbFF1ZXJ5S2V5cyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMua2V5cygpIDogW107XHJcbiAgICAgIC8vIC8vIGNvbnN0IGZpbHRlclF1ZXJ5S2V5cyA9IHRoaXMuZmlsdGVyUXVlcnkgPyB0aGlzLmZpbHRlclF1ZXJ5LmtleXMoKSA6IFtdO1xyXG5cclxuICAgICAgaW5pdGlhbFF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgICBpZiAoa2V5LmluZGV4T2YoJ19zb3J0JykgPCAwKSB7XHJcbiAgICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5hcHBlbmQoa2V5LCB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5nZXQoa2V5KSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuXHJcbiAgICAgIGlmICh0aGlzLnNlYXJjaENyaXRlcmlhLmxlbmd0aCA+IDApIHtcclxuICAgICAgICB0aGlzLnNlYXJjaENyaXRlcmlhLmZvckVhY2goZmlsdGVyID0+IHtcclxuICAgICAgICAgIGlmIChwYXJtc1F1ZXJ5UmVxLmhhcyhmaWx0ZXIuZmllbGQpKSB7XHJcbiAgICAgICAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLmRlbGV0ZShmaWx0ZXIuZmllbGQpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuc2V0KGZpbHRlci5maWVsZCwgZmlsdGVyLnZhbHVlKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG5cclxuICAgICAgaWYgKHBhcm1zUXVlcnlSZXEuaGFzKCdfc3RhcnQnKSkge1xyXG4gICAgICAgIHBhcm1zUXVlcnlSZXEuZGVsZXRlKCdfc3RhcnQnKTtcclxuICAgICAgfVxyXG4gICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5zZXQoJ19zdGFydCcsICgoKHRoaXMucGFnZSAtIDEpICogdGhpcy5hZGRpdGlvbmFsUGFyYW1zLnBhZ2VTaXplKSArIDEpLnRvU3RyaW5nKCkpO1xyXG5cclxuXHJcbiAgICAgIHRoaXMuZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsKHRoaXMuZ3JpZFJlcXVlc3QsIHBhcm1zUXVlcnlSZXEpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcGFnaW5nQ2FsbCA9IChwYWdlTnVtYmVyOiBudW1iZXIsIGFjdGlvbjogUGFnaW5nQWN0aW9uKSA9PiB7XHJcbiAgICBsZXQgcmVjb3JkRmV0Y2hMaW5rOiBJUmVxdWVzdCA9IHtcclxuICAgICAgdXJsOiAnJyxcclxuICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxuICAgIH1cclxuICAgIHN3aXRjaCAoYWN0aW9uKSB7XHJcbiAgICAgIGNhc2UgdGhpcy5wYWdpbmdBY3Rpb24uRmlyc3Q6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MuZmlyc3QuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5OZXh0OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLm5leHQuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5QcmV2OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLnByZXYuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5MYXN0OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLmxhc3QuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuXHJcbiAgICBpZiAocmVjb3JkRmV0Y2hMaW5rLnVybCA9PT0gbnVsbCkge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcblxyXG5cclxuICAgIHRoaXMucGFnZSA9IHBhZ2VOdW1iZXI7XHJcbiAgICB0aGlzLm5leHRSZWNvcmQocmVjb3JkRmV0Y2hMaW5rLCBwYWdlTnVtYmVyKTtcclxuICB9XHJcblxyXG4gIHNlYXJjaENhbGwgPSAoc2VhcmNoQ3JpdGVyaWE6IEFycmF5PElGaWx0ZXI+KSA9PiB7XHJcbiAgICBpZiAodGhpcy5hbGxvd0NsZWludFNpZGVGaWx0ZXIpIHtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0RmlsdGVyTW9kZWwobnVsbCk7XHJcbiAgICAgIHNlYXJjaENyaXRlcmlhLmZvckVhY2goKGNvbDogSUZpbHRlcikgPT4ge1xyXG4gICAgICAgIGNvbnN0IGZpbHRlckluc3RhbmNlID0gdGhpcy5ncmlkQXBpLmdldEZpbHRlckluc3RhbmNlKGNvbC5maWVsZCk7XHJcbiAgICAgICAgc3dpdGNoIChjb2wudHlwZSkge1xyXG4gICAgICAgICAgY2FzZSAnc3RyaW5nJzpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnY29uc3RhaW5zJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAnbnVtYmVyJzpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnZXF1YWxzJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnY29uc3RhaW5zJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgICBmaWx0ZXJJbnN0YW5jZS5hcHBseU1vZGVsKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmdyaWRBcGkub25GaWx0ZXJDaGFuZ2VkKCk7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMuYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyKSB7XHJcbiAgICAgIHRoaXMuc2VhcmNoQ3JpdGVyaWEgPSBbLi4uc2VhcmNoQ3JpdGVyaWFdO1xyXG4gICAgICBsZXQgcGFybXNRdWVyeVJlcSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgIGNvbnN0IGluaXRpYWxRdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG5cclxuICAgICAgaW5pdGlhbFF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgICBpZiAoa2V5LmluZGV4T2YoJ19zb3J0JykgPCAwKSB7XHJcbiAgICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5hcHBlbmQoa2V5LCB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5nZXQoa2V5KSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuXHJcbiAgICAgIGlmIChzZWFyY2hDcml0ZXJpYS5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgc2VhcmNoQ3JpdGVyaWEuZm9yRWFjaChmaWx0ZXIgPT4ge1xyXG4gICAgICAgICAgaWYgKHBhcm1zUXVlcnlSZXEuaGFzKGZpbHRlci5maWVsZCkpIHtcclxuICAgICAgICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuZGVsZXRlKGZpbHRlci5maWVsZCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5zZXQoZmlsdGVyLmZpZWxkLCBmaWx0ZXIudmFsdWUpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIGNvbnN0IHNvcnRpbk1hbmFnZXIgPSB0aGlzLmdyaWRBcGkuZ2V0U29ydE1vZGVsKCk7XHJcbiAgICAgIGlmIChzb3J0aW5NYW5hZ2VyICE9PSBudWxsICYmIHNvcnRpbk1hbmFnZXIubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIGlmIChwYXJtc1F1ZXJ5UmVxLmhhcygnX3NvcnQnKSkge1xyXG4gICAgICAgICAgcGFybXNRdWVyeVJlcS5kZWxldGUoJ19zb3J0Jyk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLmFwcGVuZCgnX3NvcnQnLCAoc29ydGluTWFuYWdlclswXS5zb3J0ID09PSAnZGVzYycgPyAnLScgOiAnJykgKyBzb3J0aW5NYW5hZ2VyWzBdLmNvbElkKTtcclxuICAgICAgfVxyXG5cclxuXHJcbiAgICAgIGlmIChwYXJtc1F1ZXJ5UmVxLmhhcygnX3N0YXJ0JykpIHtcclxuICAgICAgICBwYXJtc1F1ZXJ5UmVxLmRlbGV0ZSgnX3N0YXJ0Jyk7XHJcbiAgICAgIH1cclxuICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuc2V0KCdfc3RhcnQnLCAnMScpO1xyXG4gICAgICB0aGlzLnBhZ2UgPSAxO1xyXG4gICAgICB0aGlzLmdyaWRSZXF1ZXN0LnVybCA9IHRoaXMuZ3JpZFJlcVVSTDtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgcGFybXNRdWVyeVJlcSk7XHJcbiAgICAgIHRoaXMuc2VhcmNoQ3JpdGVyaWEgPSBbLi4uc2VhcmNoQ3JpdGVyaWFdO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG4gIHZpc2liaWxpdHlDaGFuZ2UgPSAoZmllbGRzOiBBcnJheTxzdHJpbmc+KSA9PiB7XHJcbiAgICB0aGlzLmNvbHVtblZpc2liaWx0eU9wdGlvbnMuZm9yRWFjaCgoZmllbGQpID0+IHtcclxuICAgICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblZpc2libGUoZmllbGQudmFsdWUsICEoZmllbGRzLmluZGV4T2YoZmllbGQudmFsdWUpIDwgMCkpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBncmlkQWN0aW9uQ2hhbmdlID0gKGFjdGlvbikgPT4ge1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgc3dpdGNoIChwYXJzZUludChhY3Rpb24pKSB7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlNBVkU6XHJcbiAgICAgICAgdGhpcy5zYXZlU3RhdGUoKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uUkVGUkVTSDpcclxuICAgICAgICB0aGlzLmdyaWRBcGkuc2V0U29ydE1vZGVsKG51bGwpO1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQ3JpdGVyaWEgPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICAgICAgICB0aGlzLnNlYXJjaENvbXAucmVtb3ZlQWxsKCk7XHJcbiAgICAgICAgdGhpcy5maWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgICAgY29uc3QgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgICAgICBpZiAocXVlcnlLZXlzLmxlbmd0aCA+IDApIHtcclxuICAgICAgICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKGtleSA9PiB7XHJcbiAgICAgICAgICAgIGxldCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkgOiBudWxsO1xyXG4gICAgICAgICAgICB0aGlzLmZpbHRlclF1ZXJ5ID0gdGhpcy5maWx0ZXJRdWVyeS5zZXQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgdGhpcy5maWx0ZXJRdWVyeSA9IHRoaXMuZmlsdGVyUXVlcnkuc2V0KCdfc3RhcnQnLCAnMScpO1xyXG5cclxuICAgICAgICB0aGlzLnBhZ2UgPSAxO1xyXG4gICAgICAgIHRoaXMuZ3JpZFJlcXVlc3RDYWxsKHRoaXMuZ3JpZFJlcXVlc3QsIHRoaXMuZmlsdGVyUXVlcnkpO1xyXG4gICAgICAgIGNvbnN0IGFyZyA9IHtcclxuICAgICAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLlJFTE9BRFxyXG4gICAgICAgIH07XHJcbiAgICAgICAgdGhpcy5ncmlkRXZlbnQuZW1pdChhcmcpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5FWENFTDpcclxuICAgICAgICAvLyBjb25zdCBwYXJhbXMgPSB7IHByb2Nlc3NDZWxsQ2FsbGJhY2s6IGV4cG9ydFRvQ29sdW1uIH07XHJcbiAgICAgICAgLy8gdGhpcy5ncmlkQXBpLmV4cG9ydERhdGFBc0NzdihwYXJhbXMpO1xyXG4gICAgICAgIHRoaXMuZXhwb3J0WExTWCgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5QREY6XHJcbiAgICAgICAgLy8vL3RoaXMuZ2VuZXJhdGVQZGYoKTtcclxuICAgICAgICB0aGlzLnBkZkV4cG9ydCgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5SRVNUT1JFOlxyXG4gICAgICAgIHRoaXMucmVzdG9yZXN0YXRlKCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLkVESVQ6XHJcbiAgICAgICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuID0gdHJ1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uVklTSUJJTFRZOlxyXG4gICAgICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSB0cnVlO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5hY3Rpb25TZWxlY3RlZCA9ICcnO1xyXG4gIH1cclxuXHJcbiAgcHJvY2Vzc0NvbHVtblZpc2liaWx0eVN0YXRlKGNvbERlZjogQXJyYXk8Q29sRGVmPikge1xyXG4gICAgY29uc3Qgb3B0aW9uczogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9W10gPSBbXTtcclxuICAgIGNvbERlZi5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgY29uc3Qgb3B0aW9uOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH0gPSB7IHZhbHVlOiAnJyB9O1xyXG4gICAgICBvcHRpb24udmFsdWUgPSBjb2wuZmllbGQsXHJcbiAgICAgICAgb3B0aW9uLmxhYmVsID0gY29sLmhlYWRlck5hbWU7XHJcbiAgICAgIGlmICghY29sLmhpZGUpIHtcclxuICAgICAgICB0aGlzLnZpc2liaWxpdHlTZWxlY3RlZC5wdXNoKGNvbC5maWVsZCk7XHJcbiAgICAgIH1cclxuICAgICAgb3B0aW9ucy5wdXNoKG9wdGlvbik7XHJcbiAgICB9XHJcbiAgICApO1xyXG4gICAgcmV0dXJuIG9wdGlvbnM7XHJcbiAgfVxyXG5cclxuXHJcbiAgZXhwb3J0WExTWCA9ICgpID0+IHtcclxuICAgIGNvbnN0IGRhdGEgPSBbXHJcbiAgICAgIFtdIC8vIGhlYWRlciByb3dcclxuICAgIF07XHJcbiAgICBjb25zdCByb3dzID0gdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhO1xyXG4gICAgY29uc3Qgc2hlZXQgPSB7fTtcclxuICAgIGxldCBqID0gMDtcclxuICAgIGNvbnN0IGNvbHVtbnMgPSB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnM7XHJcbiAgICBjb25zdCBsZWZ0Q29sID0gW107XHJcbiAgICBjb25zdCBtaWRDb2wgPSBbXTtcclxuICAgIGNvbnN0IHJpZ2h0Q29sID0gW107XHJcbiAgICBjb2x1bW5zLmZvckVhY2goKGNvbDogYW55KSA9PiB7XHJcbiAgICAgIGlmICgoY29sLmhlYWRlck5hbWUpICYmIChjb2wuaGVhZGVyTmFtZSAhPT0gJycpKSB7XHJcbiAgICAgICAgaWYgKGNvbC5waW5uZWRMZWZ0ICYmIGNvbC5waW5uZWRMZWZ0ID09PSB0cnVlKSB7XHJcbiAgICAgICAgICBsZWZ0Q29sLnB1c2goY29sKTtcclxuICAgICAgICB9IGVsc2UgaWYgKGNvbC5waW5uZWRSaWdodCAmJiBjb2wucGlubmVkUmlnaHQgPT09IHRydWUpIHtcclxuICAgICAgICAgIHJpZ2h0Q29sLnB1c2goY29sKTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgbWlkQ29sLnB1c2goY29sKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGNvbnN0IGZpbiA9IGxlZnRDb2wuY29uY2F0KG1pZENvbCkuY29uY2F0KHJpZ2h0Q29sKTtcclxuXHJcbiAgICBmaW4uZm9yRWFjaCgoY29sLCBpKSA9PiB7XHJcbiAgICAgIC8vIGhpZGUgY29sdW1uIGhlYWRlciBpbiBleHBvcnRcclxuICAgICAgbGV0IHNob3dDb2xIZWFkZXIgPSB0cnVlO1xyXG4gICAgICBpZiAoY29sLmV4cG9ydFRvQ29sICE9IG51bGxcclxuICAgICAgICAmJiBjb2wuZXhwb3J0VG9Db2wgIT09ICcnICYmIGNvbC5leHBvcnRUb0NvbCA9PT0gZmFsc2UpIHtcclxuICAgICAgICBzaG93Q29sSGVhZGVyID0gZmFsc2U7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGlmIChjb2wuaGVhZGVyTmFtZSkge1xyXG4gICAgICAgIGlmICghY29sLmhpZGUgJiYgY29sLmhlYWRlck5hbWUgIT09ICcnKSB7XHJcbiAgICAgICAgICBjb25zdCBsb2MgPSBYTFNYLnV0aWxzLmVuY29kZV9jZWxsKHtcclxuICAgICAgICAgICAgcjogMCxcclxuICAgICAgICAgICAgYzogalxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgICBpZiAoc2hvd0NvbEhlYWRlcikge1xyXG4gICAgICAgICAgICBzaGVldFtsb2NdID0ge1xyXG4gICAgICAgICAgICAgIHY6IGNvbC5oZWFkZXJOYW1lXHJcbiAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgIGorKztcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIGxldCBlbmRMb2M7XHJcbiAgICByb3dzLmZvckVhY2goKHJvdywgcmkpID0+IHtcclxuXHJcbiAgICAgIHJpICs9IDE7XHJcblxyXG4gICAgICBsZXQgY2kgPSAwO1xyXG4gICAgICBmaW4uZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgaWYgKGNvbC5maWVsZCAhPT0gJ3NlbGVjdGlvblJvd0hlYWRlckNvbCcpIHtcclxuXHJcbiAgICAgICAgICAvLyBoaWRlIGNvbHVtbiBmcm9tIGV4cG9ydCB0byBleGNlbFxyXG4gICAgICAgICAgbGV0IHNob3dDb2wgPSB0cnVlO1xyXG4gICAgICAgICAgaWYgKGNvbC5leHBvcnRUb0NvbCAhPSBudWxsICYmXHJcbiAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbCAhPT0gJydcclxuICAgICAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sID09PSBmYWxzZSkge1xyXG4gICAgICAgICAgICBzaG93Q29sID0gZmFsc2U7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoc2hvd0NvbCAmJiAhY29sLmhpZGUpIHtcclxuICAgICAgICAgICAgY29uc3QgbG9jID0gWExTWC51dGlscy5lbmNvZGVfY2VsbCh7XHJcbiAgICAgICAgICAgICAgcjogcmksXHJcbiAgICAgICAgICAgICAgYzogY2lcclxuICAgICAgICAgICAgfSk7XHJcblxyXG4gICAgICAgICAgICBpZiAoY29sLmV4cG9ydFRvQ29sICE9IG51bGwgJiZcclxuICAgICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wgIT09ICcnICYmXHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sLmxlbmd0aCA+IDApIHtcclxuXHJcbiAgICAgICAgICAgICAgbGV0IHZhbCA9ICcnO1xyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbC5mb3JFYWNoKGNvbC5leHBvcnRUb0NvbCwgKGl0ZW0pID0+IHtcclxuICAgICAgICAgICAgICAgIC8vIHZhbCArPSByb3cuZW50aXR5W2l0ZW0uY29sXTtcclxuICAgICAgICAgICAgICAgIHZhbCArPSAocm93LmVudGl0eVtpdGVtLmNvbF1cclxuICAgICAgICAgICAgICAgICAgJiYgcm93LmVudGl0eVtpdGVtLmNvbF0gIT0gbnVsbCkgPyByb3cuZW50aXR5W2l0ZW0uY29sXSArICcgJyA6ICcnO1xyXG4gICAgICAgICAgICAgIH0pO1xyXG5cclxuICAgICAgICAgICAgICBzaGVldFtsb2NdID0ge1xyXG4gICAgICAgICAgICAgICAgdjogdmFsLFxyXG4gICAgICAgICAgICAgICAgdDogJ3MnXHJcbiAgICAgICAgICAgICAgfTtcclxuXHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcblxyXG4gICAgICAgICAgICAgIC8vaWYgKGNvbC5jb2xEZWYudmlzaWJsZSkge1xyXG4gICAgICAgICAgICAgIHNoZWV0W2xvY10gPSB7XHJcbiAgICAgICAgICAgICAgICB2OiAoKHJvd1tjb2wuZmllbGRdKVxyXG4gICAgICAgICAgICAgICAgICAmJiByb3dbY29sLmZpZWxkXSAhPSBudWxsKSA/XHJcbiAgICAgICAgICAgICAgICAgIHJvd1tjb2wuZmllbGRdIDogJycsXHJcbiAgICAgICAgICAgICAgICB0OiAncydcclxuICAgICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIGVuZExvYyA9IGxvYztcclxuICAgICAgICAgICAgY2kgKz0gMTtcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgfSk7XHJcbiAgICB9KTtcclxuICAgIGNvbnN0IGFhYTogYW55ID0gJ0ExJztcclxuICAgIHNoZWV0WychcmVmJ10gPSBYTFNYLnV0aWxzLmVuY29kZV9yYW5nZSh7XHJcbiAgICAgIHM6IGFhYSxcclxuICAgICAgZTogZW5kTG9jXHJcbiAgICB9KTtcclxuICAgIGNvbnN0IHdvcmtib29rID0ge1xyXG4gICAgICBTaGVldE5hbWVzOiBbJ1NoZWV0MSddLFxyXG4gICAgICBTaGVldHM6IHtcclxuICAgICAgICBTaGVldDE6IHNoZWV0XHJcbiAgICAgIH1cclxuICAgIH07XHJcbiAgICBjb25zdCB3b3B0cyA9IHtcclxuICAgIH07XHJcbiAgICBjb25zdCB3Ym91dCA9IFhMU1gud3JpdGUod29ya2Jvb2ssIHtcclxuICAgICAgYm9va1R5cGU6ICd4bHN4JyxcclxuICAgICAgYm9va1NTVDogZmFsc2UsXHJcbiAgICAgIHR5cGU6ICdiaW5hcnknXHJcbiAgICB9KTtcclxuXHJcbiAgICBzYXZlQXMobmV3IEJsb2IoW3MyYWIod2JvdXQpXSwge1xyXG4gICAgICB0eXBlOiAnJ1xyXG4gICAgfSksIHRoaXMuZ3JpZElkICsgJy54bHN4Jyk7XHJcblxyXG4gICAgZnVuY3Rpb24gczJhYihzKSB7XHJcbiAgICAgIGNvbnN0IGJ1ZiA9IG5ldyBBcnJheUJ1ZmZlcihzLmxlbmd0aCk7XHJcbiAgICAgIGNvbnN0IHZpZXcgPSBuZXcgVWludDhBcnJheShidWYpO1xyXG4gICAgICBmb3IgKHZhciBpID0gMDsgaSAhPSBzLmxlbmd0aDsgKytpKSB2aWV3W2ldID0gcy5jaGFyQ29kZUF0KGkpICYgMHhGRjtcclxuICAgICAgcmV0dXJuIGJ1ZjtcclxuICAgIH1cclxuICB9XHJcbiAgLy8gZ3JpZENvbHVtbk1vZGFsQ2xvc2UgPSAoKSA9PiB7XHJcblxyXG4gIC8vIH1cclxuXHJcbiAgZ3JpZENvbHVtbk1vZGFsQ2xvc2UgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW4gPSAhdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuO1xyXG4gIH1cclxuXHJcbiAgZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eUNsb3NlID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbiA9ICF0aGlzLmdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuO1xyXG4gIH1cclxuXHJcbiAgZ2VuZXJhdGVQZGYoKSB7XHJcbiAgICBsZXQga2V5c0FycmF5ID0gW107Ly9PYmplY3Qua2V5cyh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGFbMF0pO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzLmZvckVhY2goKGNvbHVtbikgPT4ge1xyXG4gICAgICBrZXlzQXJyYXkucHVzaChjb2x1bW5bJ2ZpZWxkJ10pO1xyXG4gICAgfSk7XHJcbiAgICBsZXQgZG9jdW1lbnREZWZpbml0aW9uID0ge1xyXG4gICAgICBjb250ZW50OiBbXHJcbiAgICAgICAge1xyXG4gICAgICAgICAgbGF5b3V0OiAnbGlnaHRIb3Jpem9udGFsTGluZXMnLCAvLyBvcHRpb25hbFxyXG4gICAgICAgICAgdGFibGU6IHtcclxuICAgICAgICAgICAgLy8gaGVhZGVycyBhcmUgYXV0b21hdGljYWxseSByZXBlYXRlZCBpZiB0aGUgdGFibGUgc3BhbnMgb3ZlciBtdWx0aXBsZSBwYWdlc1xyXG4gICAgICAgICAgICAvLyB5b3UgY2FuIGRlY2xhcmUgaG93IG1hbnkgcm93cyBzaG91bGQgYmUgdHJlYXRlZCBhcyBoZWFkZXJzXHJcbiAgICAgICAgICAgIGhlYWRlclJvd3M6IDEsXHJcbiAgICAgICAgICAgIC8vICB3aWR0aHM6IFsgJyonLCAnYXV0bycsIDEwMCwgJyonIF0sXHJcblxyXG4gICAgICAgICAgICBib2R5OiBbXHJcbiAgICAgICAgICAgIF1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIF0sXHJcbiAgICAgIHN0eWxlczoge1xyXG4gICAgICAgIGZvb3RlclN0eWxlOiB7XHJcbiAgICAgICAgICBmb250U2l6ZTogMTAsXHJcbiAgICAgICAgICBib2xkOiB0cnVlLFxyXG4gICAgICAgICAgbWFyZ2luOiBbNDAsIDAsIDAsIDBdXHJcbiAgICAgICAgfSxcclxuICAgICAgICBoZWFkZXI6IHtcclxuICAgICAgICAgIGZvbnRTaXplOiAyMCxcclxuICAgICAgICAgIGJvbGQ6IHRydWUsXHJcbiAgICAgICAgICBtYXJnaW46IFs0MCwgMjAsIDAsIDBdXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gICAgZG9jdW1lbnREZWZpbml0aW9uLmNvbnRlbnRbMF0udGFibGUuYm9keS5wdXNoKGtleXNBcnJheSk7XHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YS5sZW5ndGg7IGkrKykge1xyXG4gICAgICBjb25zdCByb3cgPSBbXTtcclxuICAgICAgZm9yIChsZXQgaiA9IDA7IGogPCBrZXlzQXJyYXkubGVuZ3RoOyBqKyspIHtcclxuICAgICAgICBjb25zdCBrZXkgPSBrZXlzQXJyYXlbal07XHJcbiAgICAgICAgcm93LnB1c2godGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhW2ldW2tleV0pO1xyXG4gICAgICB9XHJcbiAgICAgIGRvY3VtZW50RGVmaW5pdGlvbi5jb250ZW50WzBdLnRhYmxlLmJvZHkucHVzaChyb3cpO1xyXG4gICAgfVxyXG4gICAgLy9jb25zdCBkb2N1bWVudERlZmluaXRpb24gPSB7IGNvbnRlbnQ6ICdUaGlzIGlzIGFuIHNhbXBsZSBQREYgcHJpbnRlZCB3aXRoIHBkZk1ha2UnIH07XHJcbiAgICBjb25zdCB0YWJsZUxheW91dHMgPSB7XHJcbiAgICAgIGV4YW1wbGVMYXlvdXQ6IHtcclxuICAgICAgICBoTGluZVdpZHRoOiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgaWYgKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS5ib2R5Lmxlbmd0aCkge1xyXG4gICAgICAgICAgICByZXR1cm4gMDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gbm9kZS50YWJsZS5oZWFkZXJSb3dzKSA/IDIgOiAxO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgdkxpbmVXaWR0aDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLndpZHRocy5sZW5ndGgpID8gMiA6IDE7XHJcbiAgICAgICAgfSxcclxuICAgICAgICBoTGluZUNvbG9yOiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUuYm9keS5sZW5ndGgpID8gJ2JsYWNrJyA6ICdncmF5JztcclxuICAgICAgICB9LFxyXG4gICAgICAgIHBhZGRpbmdMZWZ0OiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUud2lkdGhzLmxlbmd0aCkgPyAnYmxhY2snIDogJ2dyYXknO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgcGFkZGluZ1JpZ2h0OiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIChpID09PSBub2RlLnRhYmxlLndpZHRocy5sZW5ndGggLSAxKSA/IDAgOiA4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfTtcclxuICAgIHRoaXMucGRmTWFrZS5jcmVhdGVQZGYoZG9jdW1lbnREZWZpbml0aW9uLCB0YWJsZUxheW91dHMpLm9wZW4oKTtcclxuICB9XHJcblxyXG4gIHBkZkV4cG9ydCA9ICgpID0+IHtcclxuICAgIGNvbnN0IGV4cG9ydENvbHVtbkhlYWRlcnMgPSB0aGlzLmdldENvbHVtbkhlYWRlcnMoKTtcclxuICAgIGNvbnN0IGV4cG9ydERhdGEgPSB0aGlzLmdldERhdGEoZXhwb3J0Q29sdW1uSGVhZGVycyk7XHJcbiAgICBjb25zdCBkb2NEZWZpbml0aW9uID0gdGhpcy5wcmVwYXJlQXNQZGYoZXhwb3J0Q29sdW1uSGVhZGVycywgZXhwb3J0RGF0YSk7XHJcbiAgICBjb25zdCBpc0lFT3JFZGdlID0gL21zaWVcXHN8dHJpZGVudFxcL3xlZGdlXFwvL2kudGVzdCh3aW5kb3cubmF2aWdhdG9yLnVzZXJBZ2VudClcclxuXHJcbiAgICBpZiAoaXNJRU9yRWRnZSkge1xyXG4gICAgICB0aGlzLmRvd25sb2FkUERGKHRoaXMubGFiZWwsIGRvY0RlZmluaXRpb24pO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcGRmTWFrZS5jcmVhdGVQZGYoZG9jRGVmaW5pdGlvbikub3BlbigpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZG93bmxvYWRQREYgPSAoZmlsZU5hbWUsIGRvY0RlZmluaXRpb24pID0+IHtcclxuICAgIGNvbnN0IEQgPSBkb2N1bWVudDtcclxuICAgIGNvbnN0IGEgPSBELmNyZWF0ZUVsZW1lbnQoJ2EnKTtcclxuICAgIGNvbnN0IHN0ck1pbWVUeXBlID0gJ2FwcGxpY2F0aW9uL29jdGV0LXN0cmVhbTtjaGFyc2V0PXV0Zi04JztcclxuICAgIGxldCByYXdGaWxlO1xyXG4gICAgbGV0IGllVmVyc2lvbjtcclxuXHJcbiAgICBpZVZlcnNpb24gPSAvKkBjY19vbiFAKi9mYWxzZSB8fCAhIWRvY3VtZW50Wydkb2N1bWVudE1vZGUnXTtcclxuXHJcbiAgICBjb25zdCBkb2MgPSBwZGZNYWtlLmNyZWF0ZVBkZihkb2NEZWZpbml0aW9uKTtcclxuICAgIGxldCBibG9iO1xyXG5cclxuICAgIGRvYy5nZXRCdWZmZXIoKGJ1ZmZlcikgPT4ge1xyXG4gICAgICBibG9iID0gbmV3IEJsb2IoW2J1ZmZlcl0pO1xyXG5cclxuICAgICAgLy8gSUUxMCtcclxuICAgICAgaWYgKG5hdmlnYXRvci5tc1NhdmVCbG9iKSB7XHJcbiAgICAgICAgcmV0dXJuIG5hdmlnYXRvci5tc1NhdmVCbG9iKFxyXG4gICAgICAgICAgYmxvYiwgZmlsZU5hbWVcclxuICAgICAgICApO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAvLyBQcmV2aW91c2x5OiAgJiYgaWVWZXJzaW9uIDwgMTBcclxuICAgICAgLy8gaWVWZXJzaW9uIG5vdyByZXR1cm5zIGEgYm9vbGVhbiBmb3IgdGhlXHJcbiAgICAgIC8vIHNha2Ugb2Ygc2FuaXR5LiBXZSBqdXN0IGNoZWNrIGBtc1NhdmVCbG9iYCBmaXJzdC5cclxuICAgICAgaWYgKGllVmVyc2lvbikge1xyXG4gICAgICAgIGNvbnN0IGZyYW1lID0gRC5jcmVhdGVFbGVtZW50KCdpZnJhbWUnKTtcclxuICAgICAgICBkb2N1bWVudC5ib2R5LmFwcGVuZENoaWxkKGZyYW1lKTtcclxuXHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5kb2N1bWVudC5vcGVuKCd0ZXh0L2h0bWwnLCAncmVwbGFjZScpO1xyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQud3JpdGUoYmxvYik7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5kb2N1bWVudC5jbG9zZSgpO1xyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZm9jdXMoKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50LmV4ZWNDb21tYW5kKCdTYXZlQXMnLCB0cnVlLCBmaWxlTmFtZSk7XHJcblxyXG4gICAgICAgIGRvY3VtZW50LmJvZHkucmVtb3ZlQ2hpbGQoZnJhbWUpO1xyXG4gICAgICAgIHJldHVybiB0cnVlO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIGdldENvbHVtbkhlYWRlcnMgPSAoKSA9PiB7XHJcbiAgICBsZXQgaGVhZGVycyA9IFtdO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzLmZvckVhY2goKGdyaWRDb2w6IGFueSwgaW5kZXgpID0+IHtcclxuICAgICAgaWYgKCghZ3JpZENvbC5oaWRlKSAmJlxyXG4gICAgICAgIGdyaWRDb2wuZXhwb3J0ZXJTdXBwcmVzc0V4cG9ydCAhPT0gdHJ1ZSkge1xyXG4gICAgICAgIGhlYWRlcnMucHVzaCh7XHJcbiAgICAgICAgICBuYW1lOiBncmlkQ29sLmZpZWxkLFxyXG4gICAgICAgICAgZGlzcGxheU5hbWU6IGdyaWRDb2wuaGVhZGVyTmFtZSxcclxuICAgICAgICAgIHdpZHRoOiBncmlkQ29sLndpZHRoLFxyXG4gICAgICAgICAgZXhwb3J0VG9Db2w6IGdyaWRDb2wuZ3JpZENvbCxcclxuICAgICAgICAgIGFsaWduOiBncmlkQ29sLnR5cGUgPT09ICdudW1iZXInID8gJ3JpZ2h0JyA6ICdsZWZ0J1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIGhlYWRlcnMgPSBoZWFkZXJzLnNsaWNlKDAsIDExKTtcclxuICAgIHJldHVybiBoZWFkZXJzO1xyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YSA9IChjb2x1bW5IZWFkZXIpID0+IHtcclxuICAgIGNvbnN0IGRhdGEgPSBbXTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YS5mb3JFYWNoKChyb3csIGluZGV4KSA9PiB7XHJcbiAgICAgIGlmIChyb3cuZXhwb3J0ZXJFbmFibGVFeHBvcnRpbmcgIT09IGZhbHNlKSB7XHJcbiAgICAgICAgY29uc3QgZXh0cmFjdGVkUm93ID0gW107XHJcbiAgICAgICAgY29sdW1uSGVhZGVyLmZvckVhY2goKGdyaWRDb2w6IGFueSwgaW5kZXgpID0+IHtcclxuXHJcbiAgICAgICAgICBjb25zdCBjZWxsVmFsdWUgPSByb3dbZ3JpZENvbC5uYW1lXTtcclxuICAgICAgICAgIGNvbnN0IGV4dHJhY3RlZEZpZWxkID0ge1xyXG4gICAgICAgICAgICB2YWx1ZTpcclxuICAgICAgICAgICAgICB0aGlzLmV4cG9ydGVyRmllbGRDYWxsYmFjayhyb3csIGdyaWRDb2wsIGNlbGxWYWx1ZSlcclxuICAgICAgICAgIH07XHJcbiAgICAgICAgICBleHRyYWN0ZWRSb3cucHVzaChleHRyYWN0ZWRGaWVsZCk7XHJcbiAgICAgICAgfSk7XHJcblxyXG4gICAgICAgIGRhdGEucHVzaChleHRyYWN0ZWRSb3cpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIHJldHVybiBkYXRhO1xyXG4gIH1cclxuXHJcbiAgZm9ybWF0Um93QXNQZGYgPSAoKSA9PiB7XHJcbiAgICByZXR1cm4gKHJvdykgPT4ge1xyXG4gICAgICByZXR1cm4gcm93Lm1hcCh0aGlzLmZvcm1hdEZpZWxkQXNQZGZTdHJpbmcpO1xyXG4gICAgfTtcclxuICB9XHJcblxyXG4gIHByZXBhcmVBc1BkZiA9IChleHBvcnRDb2x1bW5IZWFkZXJzLCBleHBvcnREYXRhKSA9PiB7XHJcbiAgICBjb25zdCBoZWFkZXJXaWR0aHMgPSB0aGlzLmNhbGN1bGF0ZVBkZkhlYWRlcldpZHRocyhleHBvcnRDb2x1bW5IZWFkZXJzKTtcclxuXHJcbiAgICBjb25zdCBoZWFkZXJDb2x1bW5zID0gZXhwb3J0Q29sdW1uSGVhZGVycy5tYXAoKGhlYWRlcikgPT4ge1xyXG4gICAgICByZXR1cm4geyB0ZXh0OiBoZWFkZXIuaGVhZGVyTmFtZSA9PT0gdW5kZWZpbmVkID8gaGVhZGVyLmRpc3BsYXlOYW1lIDogaGVhZGVyLmhlYWRlck5hbWUsIHN0eWxlOiAndGFibGVIZWFkZXInIH07XHJcbiAgICB9KTtcclxuXHJcbiAgICBjb25zdCBzdHJpbmdEYXRhID0gZXhwb3J0RGF0YS5tYXAodGhpcy5mb3JtYXRSb3dBc1BkZigpKTtcclxuXHJcbiAgICBjb25zdCBhbGxEYXRhID0gW2hlYWRlckNvbHVtbnNdLmNvbmNhdChzdHJpbmdEYXRhKTtcclxuXHJcbiAgICBsZXQgZG9jRGVmaW5pdGlvbjogYW55ID0ge1xyXG4gICAgICBwYWdlT3JpZW50YXRpb246ICdsYW5kc2NhcGUnLFxyXG4gICAgICBwYWdlU2l6ZTogJ0E0JyxcclxuICAgICAgY29udGVudDogW3tcclxuICAgICAgICBzdHlsZTogJ3RhYmxlU3R5bGUnLFxyXG4gICAgICAgIHRhYmxlOiB7XHJcbiAgICAgICAgICBoZWFkZXJSb3dzOiAxLFxyXG4gICAgICAgICAgd2lkdGhzOiBoZWFkZXJXaWR0aHMsXHJcbiAgICAgICAgICBib2R5OiBhbGxEYXRhXHJcbiAgICAgICAgfVxyXG4gICAgICB9XSxcclxuICAgICAgc3R5bGVzOiB7XHJcbiAgICAgICAgdGFibGVTdHlsZToge1xyXG4gICAgICAgICAgcGFkZGluZzogWzAsIDAsIDAsIDBdXHJcbiAgICAgICAgfSxcclxuICAgICAgICB0YWJsZUhlYWRlcjoge1xyXG4gICAgICAgICAgZm9udFNpemU6IDksXHJcbiAgICAgICAgICBib2xkOiB0cnVlLFxyXG4gICAgICAgICAgaXRhbGljczogZmFsc2UsXHJcbiAgICAgICAgICBjb2xvcjogJ2JsYWNrJ1xyXG4gICAgICAgIH1cclxuICAgICAgfSxcclxuICAgICAgZGVmYXVsdFN0eWxlOiB7XHJcbiAgICAgICAgZm9udFNpemU6IDdcclxuICAgICAgfVxyXG4gICAgfTtcclxuXHJcblxyXG5cclxuICAgIGRvY0RlZmluaXRpb24uaGVhZGVyID0ge1xyXG4gICAgICB0ZXh0OiB0aGlzLmxhYmVsLFxyXG4gICAgICBzdHlsZTogJ2hlYWRlclN0eWxlJ1xyXG4gICAgfTtcclxuXHJcbiAgICAvLy8vaWYgKGdyaWQub3B0aW9ucy5leHBvcnRlclBkZkZvb3Rlcikge1xyXG4gICAgZG9jRGVmaW5pdGlvbi5mb290ZXIgPSBmdW5jdGlvbiAoY3VycmVudFBhZ2UsIHBhZ2VDb3VudCkge1xyXG4gICAgICByZXR1cm4ge1xyXG4gICAgICAgIHRleHQ6IGN1cnJlbnRQYWdlLnRvU3RyaW5nKCkgKyAnIG9mICcgKyBwYWdlQ291bnQudG9TdHJpbmcoKSxcclxuICAgICAgICBzdHlsZTogJ2Zvb3RlclN0eWxlJ1xyXG4gICAgICB9O1xyXG4gICAgfTtcclxuICAgIC8vLy8gfVxyXG5cclxuICAgIC8vLy8gIGRvY0RlZmluaXRpb24gPSAoKSA9PiB7XHJcbiAgICBkb2NEZWZpbml0aW9uLnN0eWxlcy5mb290ZXJTdHlsZSA9IHtcclxuICAgICAgZm9udFNpemU6IDEwLFxyXG4gICAgICBib2xkOiB0cnVlLFxyXG4gICAgICBtYXJnaW46IFs0MCwgMCwgMCwgMF1cclxuICAgIH07XHJcbiAgICBkb2NEZWZpbml0aW9uLnN0eWxlcy5oZWFkZXJTdHlsZSA9IHtcclxuICAgICAgZm9udFNpemU6IDEwLFxyXG4gICAgICBib2xkOiB0cnVlLFxyXG4gICAgICBtYXJnaW46IFs0MCwgMjAsIDAsIDBdXHJcbiAgICB9O1xyXG4gICAgLy8vLyByZXR1cm4gZG9jRGVmaW5pdGlvbjtcclxuICAgIC8vLy8gfTtcclxuICAgIHJldHVybiBkb2NEZWZpbml0aW9uO1xyXG5cclxuICB9XHJcblxyXG5cclxuICBjYWxjdWxhdGVQZGZIZWFkZXJXaWR0aHMgPSAoZXhwb3J0SGVhZGVycykgPT4ge1xyXG4gICAgbGV0IGJhc2VHcmlkV2lkdGggPSAwO1xyXG4gICAgZXhwb3J0SGVhZGVycy5mb3JFYWNoKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodHlwZW9mICh2YWx1ZS53aWR0aCkgPT09ICdudW1iZXInKSB7XHJcbiAgICAgICAgYmFzZUdyaWRXaWR0aCArPSB2YWx1ZS53aWR0aDtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgbGV0IGV4dHJhQ29sdW1ucyA9IDA7XHJcbiAgICBleHBvcnRIZWFkZXJzLmZvckVhY2goKHZhbHVlKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZS53aWR0aCA9PT0gJyonKSB7XHJcbiAgICAgICAgZXh0cmFDb2x1bW5zICs9IDEwMDtcclxuICAgICAgfVxyXG4gICAgICBpZiAodHlwZW9mICh2YWx1ZS53aWR0aCkgPT09ICdzdHJpbmcnICYmIHZhbHVlLndpZHRoLm1hdGNoKC8oXFxkKSolLykpIHtcclxuICAgICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHJhZGl4XHJcbiAgICAgICAgY29uc3QgcGVyY2VudCA9IHBhcnNlSW50KHZhbHVlLndpZHRoLm1hdGNoKC8oXFxkKSolLylbMF0pO1xyXG5cclxuICAgICAgICB2YWx1ZS53aWR0aCA9IGJhc2VHcmlkV2lkdGggKiBwZXJjZW50IC8gMTAwO1xyXG4gICAgICAgIGV4dHJhQ29sdW1ucyArPSB2YWx1ZS53aWR0aDtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3QgZ3JpZFdpZHRoID0gYmFzZUdyaWRXaWR0aCArIGV4dHJhQ29sdW1ucztcclxuXHJcbiAgICByZXR1cm4gZXhwb3J0SGVhZGVycy5tYXAoKGhlYWRlcikgPT4ge1xyXG4gICAgICByZXR1cm4gaGVhZGVyLndpZHRoID09PSAnKicgPyBoZWFkZXIud2lkdGggOiBoZWFkZXIud2lkdGggKlxyXG4gICAgICAgIDY3NSAvIGdyaWRXaWR0aDtcclxuICAgIH0pO1xyXG5cclxuICB9XHJcblxyXG4gIGV4cG9ydGVyRmllbGRDYWxsYmFjayA9IChyb3csIGNvbCwgdmFsdWUpID0+IHtcclxuICAgIGlmIChjb2wuZXhwb3J0VG9Db2wgJiYgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsXHJcbiAgICAgICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gJycpIHtcclxuICAgICAgbGV0IHZhbCA9ICcnO1xyXG5cclxuICAgICAgY29sLmV4cG9ydFRvQ29sLmZvckVhY2goKGl0ZW0pID0+IHtcclxuICAgICAgICB2YWwgKz0gcm93W2l0ZW0uY29sXSA/IHJvd1tpdGVtLmNvbF0gKyAnICcgOiAnJztcclxuICAgICAgfSk7XHJcbiAgICAgIHZhbHVlID0gdmFsLnRyaW0oKTtcclxuICAgIH1cclxuICAgIHJldHVybiB2YWx1ZTtcclxuICB9XHJcblxyXG4gIGZvcm1hdEZpZWxkQXNQZGZTdHJpbmcgPSAoZmllbGQpID0+IHtcclxuICAgIGxldCByZXR1cm5WYWw7XHJcbiAgICBpZiAoZmllbGQudmFsdWUgPT0gbnVsbCkgeyAvLyB3ZSB3YW50IHRvIGNhdGNoIGFueXRoaW5nIG51bGwtaXNoLCBoZW5jZSBqdXN0ID09IG5vdCA9PT1cclxuICAgICAgcmV0dXJuVmFsID0gJyc7XHJcbiAgICB9IGVsc2UgaWYgKHR5cGVvZiAoZmllbGQudmFsdWUpID09PSAnbnVtYmVyJykge1xyXG4gICAgICByZXR1cm5WYWwgPSBmaWVsZC52YWx1ZS50b1N0cmluZygpO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ2Jvb2xlYW4nKSB7XHJcbiAgICAgIHJldHVyblZhbCA9IChmaWVsZC52YWx1ZSA/ICdUUlVFJyA6ICdGQUxTRScpO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ3N0cmluZycpIHtcclxuICAgICAgcmV0dXJuVmFsID0gZmllbGQudmFsdWUucmVwbGFjZSgvXCIvZywgJ1wiXCInKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVyblZhbCA9IEpTT04uc3RyaW5naWZ5KGZpZWxkLnZhbHVlKS5yZXBsYWNlKC9eXCIvLCAnJykucmVwbGFjZSgvXCIkLywgJycpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChmaWVsZC5hbGlnbm1lbnQgJiYgdHlwZW9mIChmaWVsZC5hbGlnbm1lbnQpID09PSAnc3RyaW5nJykge1xyXG4gICAgICByZXR1cm5WYWwgPSB7IHRleHQ6IHJldHVyblZhbCwgYWxpZ25tZW50OiBmaWVsZC5hbGlnbm1lbnQgfTtcclxuICAgIH1cclxuXHJcbiAgICByZXR1cm4gcmV0dXJuVmFsO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBncmlkVXBkYXRlUmVxdWVzdENhbGwgPSAocmVxdWVzdDogSVJlcXVlc3QsIGZpbHRlclF1ZXJ5PzogSHR0cFBhcmFtcyk6IGFueSA9PiB7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0Q2FsbChyZXF1ZXN0LCBmaWx0ZXJRdWVyeSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdyaWRSZXF1ZXN0Q2FsbCA9IChncmlkUmVxdWVzdDogSVJlcXVlc3QsIGZpbHRlclF1ZXJ5OiBIdHRwUGFyYW1zKSA9PiB7XHJcbiAgICB0aGlzLndhdGNoZXJTdWJzY3JpcHRpb24gPSB0aGlzLmdyaWRTZXJ2aWNlLmdldERhdGEoZ3JpZFJlcXVlc3QsIGZpbHRlclF1ZXJ5LCB0aGlzLmdyaWRSZXF1ZXN0LmhlYWRlcnMpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhID0gcmVzcG9uc2UuX2VtYmVkZGVkW3RoaXMubm9kZV07XHJcbiAgICAgIC8vL3RoaXMuZ3JpZElkID0gcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtc1snZ3JpZElkJ107XHJcblxyXG5cclxuICAgICAgaWYgKHJlc3BvbnNlLl9saW5rcyAhPT0gbnVsbCAmJlxyXG4gICAgICAgIHJlc3BvbnNlLl9saW5rcyAhPT0gdW5kZWZpbmVkICYmXHJcbiAgICAgICAgcmVzcG9uc2UuX2xpbmtzLnNlbGYgIT09IG51bGwgJiZcclxuICAgICAgICByZXNwb25zZS5fbGlua3Muc2VsZiAhPT0gdW5kZWZpbmVkXHJcbiAgICAgICkge1xyXG4gICAgICAgIGNvbnN0IHBhcm1WYWx1ZSA9IGdldFVSTFBhcmFtZXRlcihyZXNwb25zZS5fbGlua3Muc2VsZi5ocmVmLCAnX251bScpO1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHBhcnNlSW50KHBhcm1WYWx1ZSk7XHJcbiAgICAgICAgY29uc3QgcGFybVZhbHVlVG90YWwgPSBnZXRVUkxQYXJhbWV0ZXIocmVzcG9uc2UuX2xpbmtzLnNlbGYuaHJlZiwgJ19jb3VudCcpO1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy50b3RhbENvdW50ID0gcGFyc2VJbnQocGFybVZhbHVlVG90YWwpO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLmNvdW50O1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMubGlua3MgPSByZXNwb25zZS5fbGlua3M7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldFJvd0RhdGEodGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhKTtcclxuICAgICAgLy8vIHRoaXMuYWRkaXRpb25hbFBhcmFtcyA9IHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXM7XHJcbiAgICAgIC8vL3RoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRBZGRpdG9uYWxQYXJhbXModGhpcy5ncmlkSWQsIHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXMpO1xyXG4gICAgICB0aGlzLmNoYW5nZURldGVjb3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICAgIGlmICh0aGlzLmdyaWRBcGkuYXBpICYmIHRoaXMuZ3JpZEFwaS5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCkge1xyXG4gICAgICAgIHRoaXMuZ3JpZEFwaS5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCgpO1xyXG4gICAgICB9XHJcbiAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgIHRoaXMuZ3JpZEFwaS5hcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICAgIH0sIDUwMCk7XHJcbiAgICAgIHRoaXMud2F0Y2hlclN1YnNjcmlwdGlvbi51bnN1YnNjcmliZSgpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIG5leHRSZWNvcmQgPSAocGFnZVJlcXVlc3Q6IElSZXF1ZXN0LCBwYWdlTnVtYmVyOiBudW1iZXIpID0+IHtcclxuICAgIHRoaXMuZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsKHBhZ2VSZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY1N0eWxlID0gKGRpc3BsYXlQYW5lbFY6IGJvb2xlYW4gPSB0cnVlKSA9PiB7XHJcbiAgICBpZiAodGhpcy53aWR0aCA9PT0gMCkge1xyXG4gICAgICB0aGlzLndpZHRoID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LmNsaWVudFdpZHRoO1xyXG4gICAgfVxyXG4gICAgY29uc3Qgd2lkdGhMZWZ0ID0gdGhpcy53aWR0aCAtIHRoaXMucGFnaW5hdG9yV2lkdGg7XHJcbiAgICBpZiAod2lkdGhMZWZ0IDwgNDAwKSB7XHJcbiAgICAgIGlmICghZGlzcGxheVBhbmVsVikge1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSB0aGlzLndpZHRoIC0gMTAwO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSAzNTA7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5kaXNwbGF5UGFuZWwgPSBkaXNwbGF5UGFuZWxWO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zZWFyY2hCb3hXaWR0aCA9IHdpZHRoTGVmdCAtIDQwO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50Q2FsbCA9IChjb2xEZWY6IGFueSwgZGF0YTogYW55LCBldmVudFR5cGU6IGFueSkgPT4ge1xyXG4gICAgY29uc3QgYXJnID0ge1xyXG4gICAgICBjZWxsOiBjb2xEZWYsXHJcbiAgICAgIGRhdGEsXHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLkNMSUNLXHJcbiAgICB9O1xyXG4gICAgdGhpcy5ncmlkRXZlbnQuZW1pdChhcmcpO1xyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gU2ltcGxlQ2VsbFJlbmRlcmVyKHBhcmFtcykge1xyXG4gIGNvbnN0IGVEaXYgPSBkb2N1bWVudC5jcmVhdGVFbGVtZW50KCdkaXYnKTtcclxuICBlRGl2LmlubmVySFRNTCA9ICc8c3BhbiBjbGFzcz1cIm15LWNzcy1jbGFzc1wiPjxiPjxhIGNsYXNzPVwiYnRuLXNpbXBsZVwiPicgKyBwYXJhbXMuZGF0YVtwYXJhbXMuY29sRGVmLmZpZWxkXSArICc8L2EgPjwvYj48L3NwYW4+JztcclxuICBjb25zdCBlQnV0dG9uID0gZURpdi5xdWVyeVNlbGVjdG9yQWxsKCcuYnRuLXNpbXBsZScpWzBdO1xyXG4gIGVCdXR0b24uYWRkRXZlbnRMaXN0ZW5lcignY2xpY2snLCAoKSA9PiB7XHJcbiAgICBwYXJhbXMuY29udGV4dC5jb21wb25lbnRQYXJlbnQuZ3JpZEV2ZW50Q2FsbChwYXJhbXMuY29sRGVmLCBwYXJhbXMuZGF0YSwgJ2NsaWNrJyk7XHJcbiAgfSk7XHJcblxyXG4gIHJldHVybiBlRGl2O1xyXG59XHJcblxyXG5cclxuXHJcbmZ1bmN0aW9uIGJ1aWxkQ29sdW1uU3RhdGUob3JpZ2luYWxDb2x1bW5TdGF0ZSwgY29sdW1uU3RhdGUsIHNvcnRTdGF0ZSkge1xyXG4gIGxldCBjb2xEZWYgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgZm9yIChsZXQgaSA9IDA7IGkgPCBjb2x1bW5TdGF0ZS5sZW5ndGg7IGkrKykge1xyXG4gICAgY29uc3QgY29sdW1uID0gb3JpZ2luYWxDb2x1bW5TdGF0ZS5maWx0ZXIoeCA9PiB4LmZpZWxkID09PSBjb2x1bW5TdGF0ZVtpXS5jb2xJZClbMF07XHJcbiAgICBpZiAoY29sdW1uKSB7XHJcbiAgICAgIGNvbERlZiA9IGNvbERlZi5wdXNoKHtcclxuICAgICAgICBjb2xJZDogY29sdW1uU3RhdGVbaV0uY29sSWQsXHJcbiAgICAgICAgaGVhZGVyTmFtZTogY29sdW1uLmhlYWRlck5hbWUgPyBjb2x1bW4uaGVhZGVyTmFtZS5yZXBsYWNlKCc6JywgJycpIDogJycsXHJcbiAgICAgICAgZmllbGQ6IGNvbHVtblN0YXRlW2ldLmNvbElkLFxyXG4gICAgICAgIG1pbldpZHRoOiBjb2x1bW4ubWluV2lkdGgsXHJcbiAgICAgICAgd2lkdGg6IGNvbHVtblN0YXRlW2ldLndpZHRoLFxyXG4gICAgICAgIGZpbHRlcjogY29sdW1uLmZpbHRlcixcclxuICAgICAgICBoaWRlOiBjb2x1bW5TdGF0ZVtpXS5oaWRlLFxyXG4gICAgICAgIGNlbGxSZW5kZXJlcjogY29sdW1uLmNlbGxSZW5kZXJlcixcclxuICAgICAgICBmaWx0ZXJQYXJhbXM6IGNvbHVtbi5maWx0ZXJQYXJhbXMsXHJcbiAgICAgICAgc3VwcHJlc3NGaWx0ZXI6IGNvbHVtbi5zdXBwcmVzc0ZpbHRlcixcclxuICAgICAgICBzb3J0YWJsZTogY29sdW1uLnNvcnRhYmxlLFxyXG4gICAgICAgIGF1dG9IZWlnaHQ6IGNvbHVtbi5hdXRvSGVpZ2h0LFxyXG4gICAgICAgIGNlbGxDbGFzczogY29sdW1uLmNlbGxDbGFzcyxcclxuICAgICAgICBkcmFnZ2FibGU6IGNvbHVtbi5kcmFnZ2FibGUsXHJcbiAgICAgICAgcmVzaXplYWJsZTogY29sdW1uLnJlc2l6ZWFibGUsXHJcbiAgICAgICAgcGlubmVkOiBjb2x1bW5TdGF0ZVtpXS5waW5uZWRcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZXR1cm4gY29sRGVmO1xyXG59XHJcblxyXG5mdW5jdGlvbiBleHBvcnRUb0NvbHVtbihwYXJhbXMpIHtcclxuICBpZiAocGFyYW1zLmNvbHVtbi5jb2xEZWYuZXhwb3J0VG9Db2wpIHtcclxuICAgIGxldCB2YWwgPSAnJztcclxuICAgIHBhcmFtcy5jb2x1bW4uY29sRGVmLmV4cG9ydFRvQ29sLmZvckVhY2goKGNvbHVtbikgPT4ge1xyXG4gICAgICB2YWwgKz0gcGFyYW1zLm5vZGUuZGF0YVtjb2x1bW4ubmFtZV0gPyBwYXJhbXMubm9kZS5kYXRhW2NvbHVtbi5uYW1lXSA6ICcnO1xyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gdmFsO1xyXG4gIH0gZWxzZSB7XHJcbiAgICByZXR1cm4gcGFyYW1zLnZhbHVlO1xyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gaXNGaXJzdENvbHVtbihwYXJhbXMpIHtcclxuICBjb25zdCBkaXNwbGF5ZWRDb2x1bW5zID0gcGFyYW1zLmNvbHVtbkFwaS5nZXRBbGxEaXNwbGF5ZWRDb2x1bW5zKCk7XHJcbiAgY29uc3QgdGhpc0lzRmlyc3RDb2x1bW4gPSBkaXNwbGF5ZWRDb2x1bW5zWzBdID09PSBwYXJhbXMuY29sdW1uO1xyXG4gIHJldHVybiB0aGlzSXNGaXJzdENvbHVtbjtcclxufVxyXG5cclxuZnVuY3Rpb24gcmVtb3ZlVVJMUGFyYW1ldGVyKHVybCwgcGFyYW1ldGVyKSB7XHJcbiAgLy9wcmVmZXIgdG8gdXNlIGwuc2VhcmNoIGlmIHlvdSBoYXZlIGEgbG9jYXRpb24vbGluayBvYmplY3RcclxuICB2YXIgdXJscGFydHMgPSB1cmwuc3BsaXQoJz8nKTtcclxuICBpZiAodXJscGFydHMubGVuZ3RoID49IDIpIHtcclxuXHJcbiAgICB2YXIgcHJlZml4ID0gZW5jb2RlVVJJQ29tcG9uZW50KHBhcmFtZXRlcikgKyAnPSc7XHJcbiAgICB2YXIgcGFycyA9IHVybHBhcnRzWzFdLnNwbGl0KC9bJjtdL2cpO1xyXG5cclxuICAgIC8vcmV2ZXJzZSBpdGVyYXRpb24gYXMgbWF5IGJlIGRlc3RydWN0aXZlXHJcbiAgICBmb3IgKHZhciBpID0gcGFycy5sZW5ndGg7IGktLSA+IDA7KSB7XHJcbiAgICAgIC8vaWRpb20gZm9yIHN0cmluZy5zdGFydHNXaXRoXHJcbiAgICAgIGlmIChwYXJzW2ldLmxhc3RJbmRleE9mKHByZWZpeCwgMCkgIT09IC0xKSB7XHJcbiAgICAgICAgcGFycy5zcGxpY2UoaSwgMSk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICB1cmwgPSB1cmxwYXJ0c1swXSArICc/JyArIHBhcnMuam9pbignJicpO1xyXG4gICAgcmV0dXJuIHVybDtcclxuICB9IGVsc2Uge1xyXG4gICAgcmV0dXJuIHVybDtcclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIGdldFVSTFBhcmFtZXRlcih1cmwsIHBhcmFtZXRlcikge1xyXG4gIGxldCB2YWx1ZSA9ICcnO1xyXG4gIGNvbnN0IHVybHBhcnRzID0gdXJsLnNwbGl0KCc/Jyk7XHJcbiAgaWYgKHVybHBhcnRzLmxlbmd0aCA+PSAyKSB7XHJcblxyXG4gICAgY29uc3QgcHJlZml4ID0gZW5jb2RlVVJJQ29tcG9uZW50KHBhcmFtZXRlcikgKyAnPSc7XHJcbiAgICBjb25zdCBwYXJzID0gdXJscGFydHNbMV0uc3BsaXQoL1smO10vZyk7XHJcblxyXG4gICAgZm9yIChsZXQgaSA9IHBhcnMubGVuZ3RoOyBpLS0gPiAwOykge1xyXG4gICAgICBpZiAocGFyc1tpXS5sYXN0SW5kZXhPZihwcmVmaXgsIDApICE9PSAtMSkge1xyXG4gICAgICAgIHZhbHVlID0gcGFyc1tpXS5zcGxpdCgnPScpWzFdO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdmFsdWU7XHJcbiAgfVxyXG59XHJcbiJdfQ==