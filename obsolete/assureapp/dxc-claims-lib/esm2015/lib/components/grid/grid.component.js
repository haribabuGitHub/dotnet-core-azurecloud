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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2dyaWQvZ3JpZC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsZUFBZSxFQUFXLE1BQU0sOEJBQThCLENBQUM7QUFDeEUsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDRCQUE0QixDQUFDO0FBQzNELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxjQUFjLENBQUM7QUFDNUMsT0FBTyxFQUNMLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFDOUMsdUJBQXVCLEVBQUUsaUJBQWlCLEVBQzFDLFNBQVMsRUFBRSxVQUFVLEVBQ3RCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sS0FBSyxTQUFTLE1BQU0sV0FBVyxDQUFDO0FBRXZDLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxZQUFZLENBQUM7QUFDcEMsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGtDQUFrQyxDQUFDO0FBQy9ELE9BQU8sRUFDVSxTQUFTLEVBQ2IsZ0JBQWdCLEVBQzVCLE1BQU0sOEJBQThCLENBQUM7QUFDdEMsT0FBTyxFQUFZLE9BQU8sRUFBZ0MsTUFBTSwwQ0FBMEMsQ0FBQztBQUMzRyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsd0JBQXdCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUMvRixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFFdkQsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUNuRSxPQUFPLEVBQUUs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QUMsQ0FBQyxDQUFDLENBQUMsQ0FBQztnQkFDOUIsTUFBTTthQUNQO1NBQ0Y7UUFDRCxPQUFPLEtBQUssQ0FBQztLQUNkO0FBQ0gsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IFNlYXJjaENvbXBvbmVudCwgSUZpbHRlciB9IGZyb20gJy4vLi4vc2VhcmNoL3NlYXJjaC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgUmVzaXplU2VydmljZSB9IGZyb20gJy4vLi4vc2l6ZS1kZXRlY3Rvci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgUGFnaW5nQWN0aW9uIH0gZnJvbSAnLi9ncmlkYWN0aW9uJztcclxuaW1wb3J0IHtcclxuICBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLFxyXG4gIENoYW5nZURldGVjdGlvblN0cmF0ZWd5LCBDaGFuZ2VEZXRlY3RvclJlZiwgT25DaGFuZ2VzLCBEb0NoZWNrLFxyXG4gIFZpZXdDaGlsZCwgRWxlbWVudFJlZiwgQWZ0ZXJWaWV3SW5pdCwgT25EZXN0cm95XHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCAqIGFzIEltbXV0YWJsZSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBTdWJzY3JpcHRpb24gfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgc2F2ZUFzIH0gZnJvbSAnZmlsZS1zYXZlcic7XHJcbmltcG9ydCB7IEdyaWRTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UnO1xyXG5pbXBvcnQge1xyXG4gIElFdmVudFJlcXVlc3QsIEV2ZW50VHlwZSwgSUV2ZW50UmVzcG9uc2UsXHJcbiAgSVJlc291cmNlLCBSb3dTZWxlY3Rpb25UeXBlXHJcbn0gZnJvbSAnLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kLCBJUmVzcG9uc2UsIElBZGRpdGlvbmFsUGFyYW1zIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENlbGxyZW5kZXJDb21wb25lbnQgfSBmcm9tICcuL2NlbGxyZW5kZXIvY2VsbHJlbmRlci5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBTaW1wbGVjZWxsY2xpY2tDb21wb25lbnQgfSBmcm9tICcuL3NpbXBsZWNlbGxjbGlja3JlbmRlcmVyL3NpbXBsZWNlbGxjbGljay5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBHcmlkSGVscGVyIH0gZnJvbSAnLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEdyaWRPcHRpb25zLCBDb2xEZWYsIE1vZHVsZSB9IGZyb20gJ2FnLWdyaWQtY29tbXVuaXR5JztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgRUFjdGlvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBncmlkYWN0aW9uLCBBY3Rpb24gfSBmcm9tICcuLi9ncmlkL2dyaWRhY3Rpb24nO1xyXG5pbXBvcnQgcGRmTWFrZSBmcm9tICdwZGZtYWtlL2J1aWxkL3BkZm1ha2UnO1xyXG5pbXBvcnQgcGRmRm9udHMgZnJvbSAncGRmbWFrZS9idWlsZC92ZnNfZm9udHMnO1xyXG5wZGZNYWtlLnZmcyA9IHBkZkZvbnRzLnBkZk1ha2UudmZzO1xyXG5pbXBvcnQgKiBhcyBYTFNYIGZyb20gJ3hsc3gnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IGRlbGF5LCBmaWx0ZXIgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1ncmlkJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZ3JpZC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZ3JpZC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBHcmlkQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudCBpbXBsZW1lbnRzIEFmdGVyVmlld0luaXQsIE9uRGVzdHJveSB7XHJcbiAgQFZpZXdDaGlsZCgnYXNzdXJlZ3JpZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdzZWFyY2hjb21wJywgeyBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaENvbXA6IFNlYXJjaENvbXBvbmVudDtcclxuXHJcbiAgZ3JpZEFwaTtcclxuICBncmlkQ29sdW1uQXBpO1xyXG4gIHBhZ2UgPSAxO1xyXG4gIGZyYW1ld29ya0NvbXBvbmVudHMgPSB7IGNlbGxSZW5kZXJlcjogQ2VsbHJlbmRlckNvbXBvbmVudCwgc2ltcGxlY2VsbENsaWNrUmVuZGVyZXI6IFNpbXBsZWNlbGxjbGlja0NvbXBvbmVudCB9O1xyXG4gIGNvbXBvbmVudHMgPSB7IHNpbXBsZUNlbGxSZW5kZXJlcjogU2ltcGxlQ2VsbFJlbmRlcmVyIH07XHJcbiAgc2hvd21lbnUgPSBmYWxzZTtcclxuICB0b2dnbGUgPSBJbW11dGFibGUuTWFwKHt9KTtcclxuICBncmlkT3B0aW9uczogR3JpZE9wdGlvbnM7XHJcbiAgcHJpdmF0ZSB3YXRjaGVyU3Vic2NyaXB0aW9uO1xyXG4gIGdyaWRFdmVudFN1YnNjcmlwdGlvbjogU3Vic2NyaXB0aW9uO1xyXG4gIGFkZGl0aW9uYWxQYXJhbXM6IElBZGRpdGlvbmFsUGFyYW1zID0geyBncmlkSWQ6ICcnLCB0b3RhbENvdW50OiAtMSwgcGFnZVNpemU6IDAgfTtcclxuICBjaGVja2VkID0gdHJ1ZTtcclxuICBwYWdpbmF0aW9uQWN0aW9uczogQXJyYXk8c3RyaW5nPiA9IFsncHJldicsICduZXh0JywgJ2ZpcnN0JywgJ2xhc3QnXTtcclxuICB2aXNpYmlsaXR5U2VsZWN0ZWQgPSBbXTtcclxuICBhY3Rpb25TZWxlY3RlZCA9ICcnO1xyXG4gIGNvbHVtblZpc2liaWx0eU9wdGlvbnM6IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfVtdO1xyXG4gIGdyaWRBY3Rpb25PcHRpb25zID0gZ3JpZGFjdGlvbjtcclxuICBncmlkQ29sdW1uTW9kYWxPcGVuID0gZmFsc2U7XHJcbiAgZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSBmYWxzZTtcclxuICBncmlkQWN0aW9uID0gQWN0aW9uO1xyXG4gIHBkZk1ha2UgPSBwZGZNYWtlO1xyXG4gIHJlc291cmNlOiBJUmVzb3VyY2U7XHJcbiAgc2VhcmNoQm94V2lkdGggPSAwO1xyXG4gIHBhZ2luYXRvcldpZHRoID0gMzUwO1xyXG4gIGRlZmF1bHRDb2xEZWY7XHJcbiAgZGlzcGxheVBhbmVsID0gdHJ1ZTtcclxuICBsaW5rczogYW55O1xyXG4gIGZpbHRlclF1ZXJ5OiBIdHRwUGFyYW1zO1xyXG4gIGhpZGVHcmlkU2VjdGlvbiA9IGZhbHNlO1xyXG4gIHBhZ2luZ0FjdGlvbiA9IFBhZ2luZ0FjdGlvbjtcclxuICBzZWFyY2hDcml0ZXJpYTogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBnbG9iYWxSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBwcml2YXRlIGdyaWRSZXFVUkwgPSAnJztcclxuICAvLyBwcml2YXRlIGdyaWRSZXFQYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8taW5wdXQtcmVuYW1lXHJcbiAgQElucHV0KCdncmlkaWQnKSBncmlkSWQ6IHN0cmluZztcclxuICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLWlucHV0LXJlbmFtZVxyXG4gIEBJbnB1dCgnZ3JpZHJlcXVlc3QnKSBncmlkUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZScpIHJlc3BvdXJjZUFQSTogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdncmlkc3RhdGVyZXF1ZXN0JykgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdwYWdpbmcnKSBhbGxvd1BhZ2luZyA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnc2VydmVyc2lkZWZpbHRlcicpIGFsbG93U2VydmVyU2lkZUZpbHRlciA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnY2xpZW50c2lkZWZpbHRlcicpIGFsbG93Q2xlaW50U2lkZUZpbHRlciA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnc2VydmVyc2lkZXNvcnQnKSBhbGxvd1NlcnZlclNpZGVTb3J0ID0gZmFsc2U7XHJcbiAgQElucHV0KCdjbGllbnRzaWRlc29ydCcpIGFsbG93Q2xpZW50U2lkZVNvcnQgPSBmYWxzZTtcclxuICBASW5wdXQoJ2FsbG93cm93c2VsZWN0aW9uJykgYWxsb3dSb3dTZWxlY3Rpb24gPSBmYWxzZTtcclxuICBASW5wdXQoJ3Jvd3NlbGVjdGlvbicpIHJvd1NlbGVjdGlvbiA9IFJvd1NlbGVjdGlvblR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnd2lkdGgnKSB3aWR0aCA9IDA7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsID0gJyc7XHJcbiAgQElucHV0KCdzaGFyZWRwYXJhbWV0ZXInKSBzaGFyZWRQYXJhbWV0ZXIgPSAnJztcclxuICBASW5wdXQoKSBub2RlID0gJyc7XHJcbiAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1vdXRwdXQtcmVuYW1lXHJcbiAgQE91dHB1dCgnZ3JpZEV2ZW50JykgZ3JpZEV2ZW50OiBFdmVudEVtaXR0ZXI8SUV2ZW50UmVzcG9uc2U+ID0gbmV3IEV2ZW50RW1pdHRlcjxJRXZlbnRSZXNwb25zZT4oKTtcclxuICBpbnB1dFZhbHVlID0gJyc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSBncmlkU2VydmljZTogR3JpZFNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbW1vblNlcnZpY2VFdmVudDogR3JpZEhlbHBlcixcclxuICAgIHByaXZhdGUgcmVzaXplU2VydmljZTogUmVzaXplU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjaGFuZ2VEZXRlY29yUmVmOiBDaGFuZ2VEZXRlY3RvclJlZikge1xyXG4gICAgc3VwZXIoKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5ncmlkUmVxVVJMID0gdGhpcy5ncmlkUmVxdWVzdC51cmw7XHJcbiAgICAvLyB0aGlzLmdyaWRSZXFQYXJhbXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcztcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgdGhpcy5yZXNpemVTZXJ2aWNlLm9uUmVzaXplJFxyXG4gICAgICAucGlwZShkZWxheSgwKSlcclxuICAgICAgLnN1YnNjcmliZSh4ID0+IHtcclxuICAgICAgICBpZiAoeCA+IDIpIHtcclxuICAgICAgICAgIHRoaXMuaGlkZUdyaWRTZWN0aW9uID0gZmFsc2U7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuaGlkZUdyaWRTZWN0aW9uID0gdHJ1ZTtcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucyA9IHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmxvYWRHcmlkT3B0aW9ucyh0aGlzKTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0U3RhdGUodGhpcy5ncmlkU3RhdGVSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyA9IEpTT04ucGFyc2UocmVzcG9uc2UpLmNvbHVtbnM7XHJcbiAgICAgIHRoaXMuY29sdW1uVmlzaWJpbHR5T3B0aW9ucyA9XHJcbiAgICAgICAgdGhpcy5wcm9jZXNzQ29sdW1uVmlzaWJpbHR5U3RhdGUodGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzKTtcclxuICAgICAgaWYgKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YS5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Q29sdW1uRGVmcyh0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuXHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLmdldFJlc291cmNlKHRoaXMucmVzcG91cmNlQVBJKS5zdWJzY3JpYmUoKHJlc291cmNlOiBJUmVzb3VyY2UpID0+IHtcclxuICAgICAgdGhpcy5yZXNvdXJjZSA9IHJlc291cmNlO1xyXG4gICAgfSk7XHJcblxyXG5cclxuICAgIHRoaXMuZGVmYXVsdENvbERlZiA9IHtcclxuICAgICAgc29ydGFibGU6IHRydWUsXHJcbiAgICAgIGZpbHRlcjogZmFsc2UsXHJcbiAgICAgIHJlc2l6YWJsZTogdHJ1ZVxyXG4gICAgfTtcclxuXHJcbiAgICBpZiAodGhpcy5hbGxvd1Jvd1NlbGVjdGlvbikge1xyXG4gICAgICB0aGlzLmRlZmF1bHRDb2xEZWYuY2hlY2tib3hTZWxlY3Rpb24gPSBpc0ZpcnN0Q29sdW1uO1xyXG4gICAgfTtcclxuICAgIGlmICh0aGlzLmFsbG93Um93U2VsZWN0aW9uICYmIHRoaXMucm93U2VsZWN0aW9uID09IFJvd1NlbGVjdGlvblR5cGUuTVVMVEkpIHtcclxuICAgICAgdGhpcy5kZWZhdWx0Q29sRGVmLmhlYWRlckNoZWNrYm94U2VsZWN0aW9uID0gaXNGaXJzdENvbHVtbjtcclxuICAgIH07XHJcblxyXG4gICAgdGhpcy5ncmlkRXZlbnRTdWJzY3JpcHRpb24gPSB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkRXZlbnRcclxuICAgICAgLnN1YnNjcmliZSgoZ3JpZFJlcXVlc3RFdmVudDogSUV2ZW50UmVxdWVzdCkgPT4ge1xyXG4gICAgICAgIHN3aXRjaCAoZ3JpZFJlcXVlc3RFdmVudC5ldmVudHR5cGUpIHtcclxuICAgICAgICAgIGNhc2UgRXZlbnRUeXBlLlJFTE9BRDpcclxuICAgICAgICAgICAgdGhpcy5ncmlkUmVxdWVzdENhbGwoZ3JpZFJlcXVlc3RFdmVudC5ncmlkQ29uZmlndXJhdGlvbiwgZ3JpZFJlcXVlc3RFdmVudC5ncmlkQ29uZmlndXJhdGlvbi5wYXJhbXMpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgfVxyXG5cclxuICBuZ09uRGVzdHJveSgpIHtcclxuICAgIHRoaXMuZmlsdGVyUXVlcnkgPSBudWxsO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IG51bGw7XHJcbiAgfVxyXG4gIG9uU2Nyb2xsKCkge1xyXG4gICAgY29uc29sZS5sb2coJ3Njcm9sbGVkISEnKTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICBjb25zb2xlLmxvZyh0aGlzLmZpZWxkKTtcclxuICB9XHJcblxyXG4gIHNlYXJjaENoYW5nZSA9IChhY3Rpb24pID0+IHtcclxuICAgIHN3aXRjaCAoYWN0aW9uKSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5GT0NVUzpcclxuICAgICAgICB0aGlzLmNhbGNTdHlsZShmYWxzZSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcGVuUGFuZWwgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmNhbGNTdHlsZSh0cnVlKTtcclxuICB9XHJcblxyXG4gIG9uR3JpZFJlYWR5KHBhcmFtcykge1xyXG4gICAgdGhpcy5ncmlkQXBpID0gcGFyYW1zLmFwaTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaSA9IHBhcmFtcy5jb2x1bW5BcGk7XHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLmdldERhdGEodGhpcy5ncmlkUmVxdWVzdCwgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMsIHRoaXMuZ3JpZFJlcXVlc3QuaGVhZGVycykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRDb2x1bW5EZWZzKHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyk7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRSb3dEYXRhKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSk7XHJcblxyXG4gICAgICBpZiAocmVzcG9uc2UuX2xpbmtzICE9PSBudWxsICYmXHJcbiAgICAgICAgcmVzcG9uc2UuX2xpbmtzICE9PSB1bmRlZmluZWQgJiZcclxuICAgICAgICByZXNwb25zZS5fbGlua3Muc2VsZiAhPT0gbnVsbCAmJlxyXG4gICAgICAgIHJlc3BvbnNlLl9saW5rcy5zZWxmICE9PSB1bmRlZmluZWRcclxuICAgICAgKSB7XHJcbiAgICAgICAgY29uc3QgcGFybVZhbHVlID0gZ2V0VVJMUGFyYW1ldGVyKHJlc3BvbnNlLl9saW5rcy5zZWxmLmhyZWYsICdfbnVtJyk7XHJcbiAgICAgICAgdGhpcy5hZGRpdGlvbmFsUGFyYW1zLnBhZ2VTaXplID0gcGFyc2VJbnQocGFybVZhbHVlKTtcclxuICAgICAgICBjb25zdCBwYXJtVmFsdWVUb3RhbCA9IGdldFVSTFBhcmFtZXRlcihyZXNwb25zZS5fbGlua3Muc2VsZi5ocmVmLCAnX2NvdW50Jyk7XHJcbiAgICAgICAgdGhpcy5hZGRpdGlvbmFsUGFyYW1zLnRvdGFsQ291bnQgPSBwYXJzZUludChwYXJtVmFsdWVUb3RhbCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5hZGRpdGlvbmFsUGFyYW1zLnBhZ2VTaXplID0gcmVzcG9uc2UuY291bnQ7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5saW5rcyA9IHJlc3BvbnNlLl9saW5rcztcclxuICAgICAgLy8vLyB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkQWRkaXRvbmFsUGFyYW1zKHRoaXMuZ3JpZElkLCByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zKTtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICBpZiAodGhpcy5zaGFyZWRQYXJhbWV0ZXIgJiYgcmVzcG9uc2VbdGhpcy5zaGFyZWRQYXJhbWV0ZXJdKSB7XHJcbiAgICAgICAgdGhpcy5sYWJlbCA9IChyZXNwb25zZVt0aGlzLnNoYXJlZFBhcmFtZXRlcl0ubGFiZWwpID9cclxuICAgICAgICAgIHJlc3BvbnNlW3RoaXMuc2hhcmVkUGFyYW1ldGVyXS5sYWJlbCA6IHRoaXMubGFiZWw7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHBhcmFtcy5hcGkgJiYgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KSB7XHJcbiAgICAgICAgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KCk7XHJcbiAgICAgIH1cclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgcGFyYW1zLmFwaS5yZXNldFJvd0hlaWdodHMoKTtcclxuICAgICAgfSwgNTAwKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcblxyXG4gIGNvbHVtblNlbGVjdGlvbihjb2x1bW46IGFueSkge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblZpc2libGUoY29sdW1uLmZpZWxkLCBjb2x1bW4uaGlkZSk7XHJcbiAgICBjb2x1bW4uaGlkZSA9ICFjb2x1bW4uaGlkZTtcclxuICB9XHJcblxyXG4gIHNhdmVTdGF0ZSA9ICgpID0+IHtcclxuICAgIGNvbnN0IGNvbHVtblN0YXRlID0gdGhpcy5ncmlkQ29sdW1uQXBpLmdldENvbHVtblN0YXRlKCk7XHJcbiAgICBjb25zdCBzb3J0U3RhdGUgPSB0aGlzLmdyaWRBcGkuZ2V0U29ydE1vZGVsKCk7XHJcbiAgICBjb25zdCBvcmlnaW5hbENvbHVtblN0YXRlID0gdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzO1xyXG5cclxuICAgIGxldCBjb2xEZWYgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgICBjb2xEZWYgPSBidWlsZENvbHVtblN0YXRlKG9yaWdpbmFsQ29sdW1uU3RhdGUsIGNvbHVtblN0YXRlLCBzb3J0U3RhdGUpO1xyXG4gICAgdGhpcy5ncmlkU2VydmljZS5zYXZlU3RhdGUoY29sRGVmLnRvQXJyYXkoKSwgdGhpcy5ncmlkSWQpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgY29uc29sZS5sb2cocmVzcG9uc2UpO1xyXG4gICAgfSk7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uU3RhdGUoY29sRGVmKTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSBmYWxzZTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgb25GaXJzdERhdGFSZW5kZXJlZChwYXJhbXMpIHtcclxuICAgIGlmIChwYXJhbXMuYXBpICYmIHBhcmFtcy5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCkge1xyXG4gICAgICBwYXJhbXMuYXBpLnNpemVDb2x1bW5zVG9GaXQoKTtcclxuICAgIH1cclxuICB9XHJcbiAgb25TZWxlY3Rpb25DaGFuZ2VkKGV2ZW50KSB7XHJcbiAgICBjb25zdCByb3cgPSBldmVudC5hcGkuZ2V0U2VsZWN0ZWROb2RlcygpO1xyXG4gICAgdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZFNlbGVjdGVkUm93KHJvdyk7XHJcbiAgICBjb25zdCBhcmcgPSB7XHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLlNFTEVDVElPTlxyXG4gICAgfTtcclxuICAgIHRoaXMuZ3JpZEV2ZW50LmVtaXQoYXJnKTtcclxuICB9XHJcblxyXG4gIHJlc3RvcmVzdGF0ZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UucmVzdG9yZVN0YXRlKHRoaXMuZ3JpZElkKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGNvbnN0IGdyaWRDb250ZXh0TWVudSA9IEltbXV0YWJsZS5NYXAoSlNPTi5wYXJzZShyZXNwb25zZSkpO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMgPSBKU09OLnBhcnNlKHJlc3BvbnNlKS5jb2x1bW5zO1xyXG4gICAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uU3RhdGUoSlNPTi5wYXJzZShyZXNwb25zZSkuY29sdW1ucyk7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcGluU2VsZWN0aW9uKGNvbHVtbjogYW55LCBrZXkpIHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5QaW5uZWQoY29sdW1uLmZpZWxkLCBrZXkpO1xyXG4gICAgY29sdW1uLnBpbm5lZCA9IGtleTtcclxuICB9XHJcblxyXG4gIG9uSGVhZGVyQ2hhbmdlID0gKGNvbHVtbjogYW55KSA9PiB7XHJcbiAgICBjb25zdCBjb2wgPSB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkFwaS5nZXRDb2x1bW4oY29sdW1uLmNvbElkKTtcclxuXHJcbiAgICAvLyBvYnRhaW4gdGhlIGNvbHVtbiBkZWZpbml0aW9uIGZyb20gdGhlIGNvbHVtblxyXG4gICAgY29uc3QgY29sRGVmID0gY29sLmdldENvbERlZigpO1xyXG5cclxuICAgIC8vIHVwZGF0ZSB0aGUgaGVhZGVyIG5hbWVcclxuICAgIGNvbERlZi5oZWFkZXJOYW1lID0gY29sdW1uLmhlYWRlck5hbWU7XHJcblxyXG4gICAgLy8gdGhlIGNvbHVtbiBpcyBub3cgdXBkYXRlZC4gdG8gcmVmbGVjdCB0aGUgaGVhZGVyIGNoYW5nZSwgZ2V0IHRoZSBncmlkIHJlZnJlc2ggdGhlIGhlYWRlclxyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkucmVmcmVzaEhlYWRlcigpO1xyXG4gIH1cclxuXHJcbiAgb25GaWx0ZXJDaGFuZ2VkKHBhcm1zKSB7XHJcbiAgICBpZiAoIXRoaXMuYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyKSB7XHJcbiAgICAgIHJldHVybjtcclxuICAgIH1cclxuICAgIGNvbnN0IGZpbHRlck1hbmFnZXIgPSBwYXJtcy5hcGkuZmlsdGVyTWFuYWdlci5hbGxGaWx0ZXJzO1xyXG4gICAgY29uc3QgY29sdW1uczogQXJyYXk8c3RyaW5nPiA9IE9iamVjdC5rZXlzKGZpbHRlck1hbmFnZXIpO1xyXG4gICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIGlmIChjb2x1bW5zLmxlbmd0aCA+IDApIHtcclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGNvbnN0IHF1ZXJ5S2V5cyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMua2V5cygpIDogW107XHJcbiAgICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgICBsZXQgdmFsdWUgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpIDogbnVsbDtcclxuICAgICAgICBpZiAodmFsdWUgPT09IHVuZGVmaW5lZCB8fCB2YWx1ZSA9PSBudWxsKSB7XHJcbiAgICAgICAgICB2YWx1ZSA9IHRoaXMuZmlsdGVyUXVlcnkuZ2V0KGtleSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKGtleSwgdmFsdWUpO1xyXG4gICAgICB9KTtcclxuXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY29sdW1ucy5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNvbnN0IGZpbHRlclZhbCA9IGZpbHRlck1hbmFnZXJbY29sdW1uc1tpXV0uZmlsdGVyUHJvbWlzZS5yZXNvbHV0aW9uLmdldE1vZGVsKCk7XHJcbiAgICAgICAgaWYgKGZpbHRlclZhbCAmJiBmaWx0ZXJWYWwuZmlsdGVyICYmIGZpbHRlclZhbC5maWx0ZXIgIT09ICcnKSB7XHJcbiAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChjb2x1bW5zW2ldLCBmaWx0ZXJWYWwuZmlsdGVyKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25GaWx0ZXJNb2RpZmllZChwYXJtcykge1xyXG4gIH1cclxuXHJcbiAgb25Db2x1bW5SZXNpemVkKGV2ZW50KSB7XHJcbiAgICBpZiAoZXZlbnQuZmluaXNoZWQpIHtcclxuICAgICAgdGhpcy5ncmlkQXBpLnJlc2V0Um93SGVpZ2h0cygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25Tb3J0Q2hhbmdlZChwYXJtcykge1xyXG4gICAgaWYgKCF0aGlzLmFsbG93U2VydmVyU2lkZVNvcnQpIHtcclxuICAgICAgcmV0dXJuO1xyXG4gICAgfVxyXG4gICAgY29uc3Qgc29ydGluTWFuYWdlciA9IHBhcm1zLmFwaS5nZXRTb3J0TW9kZWwoKTtcclxuICAgIGlmIChzb3J0aW5NYW5hZ2VyLmxlbmd0aCA+IDApIHtcclxuICAgICAgbGV0IHBhcm1zUXVlcnlSZXEgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5hcHBlbmQoJ19zb3J0JywgKHNvcnRpbk1hbmFnZXJbMF0uc29ydCA9PT0gJ2Rlc2MnID8gJy0nIDogJycpICsgc29ydGluTWFuYWdlclswXS5jb2xJZCk7XHJcbiAgICAgIGNvbnN0IGluaXRpYWxRdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG4gICAgICAvLyAvLyBjb25zdCBmaWx0ZXJRdWVyeUtleXMgPSB0aGlzLmZpbHRlclF1ZXJ5ID8gdGhpcy5maWx0ZXJRdWVyeS5rZXlzKCkgOiBbXTtcclxuXHJcbiAgICAgIGluaXRpYWxRdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgICAgaWYgKGtleS5pbmRleE9mKCdfc29ydCcpIDwgMCkge1xyXG4gICAgICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuYXBwZW5kKGtleSwgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkpO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcblxyXG4gICAgICBpZiAodGhpcy5zZWFyY2hDcml0ZXJpYS5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgdGhpcy5zZWFyY2hDcml0ZXJpYS5mb3JFYWNoKGZpbHRlciA9PiB7XHJcbiAgICAgICAgICBpZiAocGFybXNRdWVyeVJlcS5oYXMoZmlsdGVyLmZpZWxkKSkge1xyXG4gICAgICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5kZWxldGUoZmlsdGVyLmZpZWxkKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLnNldChmaWx0ZXIuZmllbGQsIGZpbHRlci52YWx1ZSk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGlmIChwYXJtc1F1ZXJ5UmVxLmhhcygnX3N0YXJ0JykpIHtcclxuICAgICAgICBwYXJtc1F1ZXJ5UmVxLmRlbGV0ZSgnX3N0YXJ0Jyk7XHJcbiAgICAgIH1cclxuICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuc2V0KCdfc3RhcnQnLCAoKCh0aGlzLnBhZ2UgLSAxKSAqIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSkgKyAxKS50b1N0cmluZygpKTtcclxuXHJcblxyXG4gICAgICB0aGlzLmdyaWRVcGRhdGVSZXF1ZXN0Q2FsbCh0aGlzLmdyaWRSZXF1ZXN0LCBwYXJtc1F1ZXJ5UmVxKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHBhZ2luZ0NhbGwgPSAocGFnZU51bWJlcjogbnVtYmVyLCBhY3Rpb246IFBhZ2luZ0FjdGlvbikgPT4ge1xyXG4gICAgbGV0IHJlY29yZEZldGNoTGluazogSVJlcXVlc3QgPSB7XHJcbiAgICAgIHVybDogJycsXHJcbiAgICAgIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbiAgICB9XHJcbiAgICBzd2l0Y2ggKGFjdGlvbikge1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLkZpcnN0OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLmZpcnN0LmhyZWY7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgdGhpcy5wYWdpbmdBY3Rpb24uTmV4dDpcclxuICAgICAgICByZWNvcmRGZXRjaExpbmsudXJsID0gdGhpcy5saW5rcy5uZXh0LmhyZWY7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgdGhpcy5wYWdpbmdBY3Rpb24uUHJldjpcclxuICAgICAgICByZWNvcmRGZXRjaExpbmsudXJsID0gdGhpcy5saW5rcy5wcmV2LmhyZWY7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgdGhpcy5wYWdpbmdBY3Rpb24uTGFzdDpcclxuICAgICAgICByZWNvcmRGZXRjaExpbmsudXJsID0gdGhpcy5saW5rcy5sYXN0LmhyZWY7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKHJlY29yZEZldGNoTGluay51cmwgPT09IG51bGwpIHtcclxuICAgICAgcmV0dXJuO1xyXG4gICAgfVxyXG5cclxuXHJcbiAgICB0aGlzLnBhZ2UgPSBwYWdlTnVtYmVyO1xyXG4gICAgdGhpcy5uZXh0UmVjb3JkKHJlY29yZEZldGNoTGluaywgcGFnZU51bWJlcik7XHJcbiAgfVxyXG5cclxuICBzZWFyY2hDYWxsID0gKHNlYXJjaENyaXRlcmlhOiBBcnJheTxJRmlsdGVyPikgPT4ge1xyXG4gICAgaWYgKHRoaXMuYWxsb3dDbGVpbnRTaWRlRmlsdGVyKSB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldEZpbHRlck1vZGVsKG51bGwpO1xyXG4gICAgICBzZWFyY2hDcml0ZXJpYS5mb3JFYWNoKChjb2w6IElGaWx0ZXIpID0+IHtcclxuICAgICAgICBjb25zdCBmaWx0ZXJJbnN0YW5jZSA9IHRoaXMuZ3JpZEFwaS5nZXRGaWx0ZXJJbnN0YW5jZShjb2wuZmllbGQpO1xyXG4gICAgICAgIHN3aXRjaCAoY29sLnR5cGUpIHtcclxuICAgICAgICAgIGNhc2UgJ3N0cmluZyc6XHJcbiAgICAgICAgICAgIGZpbHRlckluc3RhbmNlLnNldE1vZGVsKHsgdHlwZTogJ2NvbnN0YWlucycsIGZpbHRlcjogY29sLnZhbHVlIH0pO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGNhc2UgJ251bWJlcic6XHJcbiAgICAgICAgICAgIGZpbHRlckluc3RhbmNlLnNldE1vZGVsKHsgdHlwZTogJ2VxdWFscycsIGZpbHRlcjogY29sLnZhbHVlIH0pO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICAgIGZpbHRlckluc3RhbmNlLnNldE1vZGVsKHsgdHlwZTogJ2NvbnN0YWlucycsIGZpbHRlcjogY29sLnZhbHVlIH0pO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgICAgZmlsdGVySW5zdGFuY2UuYXBwbHlNb2RlbCgpO1xyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5ncmlkQXBpLm9uRmlsdGVyQ2hhbmdlZCgpO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLmFsbG93U2VydmVyU2lkZUZpbHRlcikge1xyXG4gICAgICB0aGlzLnNlYXJjaENyaXRlcmlhID0gWy4uLnNlYXJjaENyaXRlcmlhXTtcclxuICAgICAgbGV0IHBhcm1zUXVlcnlSZXEgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgICBjb25zdCBpbml0aWFsUXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuXHJcbiAgICAgIGluaXRpYWxRdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgICAgaWYgKGtleS5pbmRleE9mKCdfc29ydCcpIDwgMCkge1xyXG4gICAgICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuYXBwZW5kKGtleSwgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkpO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcblxyXG4gICAgICBpZiAoc2VhcmNoQ3JpdGVyaWEubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIHNlYXJjaENyaXRlcmlhLmZvckVhY2goZmlsdGVyID0+IHtcclxuICAgICAgICAgIGlmIChwYXJtc1F1ZXJ5UmVxLmhhcyhmaWx0ZXIuZmllbGQpKSB7XHJcbiAgICAgICAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLmRlbGV0ZShmaWx0ZXIuZmllbGQpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuc2V0KGZpbHRlci5maWVsZCwgZmlsdGVyLnZhbHVlKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgICBjb25zdCBzb3J0aW5NYW5hZ2VyID0gdGhpcy5ncmlkQXBpLmdldFNvcnRNb2RlbCgpO1xyXG4gICAgICBpZiAoc29ydGluTWFuYWdlciAhPT0gbnVsbCAmJiBzb3J0aW5NYW5hZ2VyLmxlbmd0aCA+IDApIHtcclxuICAgICAgICBpZiAocGFybXNRdWVyeVJlcS5oYXMoJ19zb3J0JykpIHtcclxuICAgICAgICAgIHBhcm1zUXVlcnlSZXEuZGVsZXRlKCdfc29ydCcpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5hcHBlbmQoJ19zb3J0JywgKHNvcnRpbk1hbmFnZXJbMF0uc29ydCA9PT0gJ2Rlc2MnID8gJy0nIDogJycpICsgc29ydGluTWFuYWdlclswXS5jb2xJZCk7XHJcbiAgICAgIH1cclxuXHJcblxyXG4gICAgICBpZiAocGFybXNRdWVyeVJlcS5oYXMoJ19zdGFydCcpKSB7XHJcbiAgICAgICAgcGFybXNRdWVyeVJlcS5kZWxldGUoJ19zdGFydCcpO1xyXG4gICAgICB9XHJcbiAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLnNldCgnX3N0YXJ0JywgJzEnKTtcclxuICAgICAgdGhpcy5wYWdlID0gMTtcclxuICAgICAgdGhpcy5ncmlkUmVxdWVzdC51cmwgPSB0aGlzLmdyaWRSZXFVUkw7XHJcbiAgICAgIHRoaXMuZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsKHRoaXMuZ3JpZFJlcXVlc3QsIHBhcm1zUXVlcnlSZXEpO1xyXG4gICAgICB0aGlzLnNlYXJjaENyaXRlcmlhID0gWy4uLnNlYXJjaENyaXRlcmlhXTtcclxuICAgIH1cclxuICB9XHJcblxyXG5cclxuICB2aXNpYmlsaXR5Q2hhbmdlID0gKGZpZWxkczogQXJyYXk8c3RyaW5nPikgPT4ge1xyXG4gICAgdGhpcy5jb2x1bW5WaXNpYmlsdHlPcHRpb25zLmZvckVhY2goKGZpZWxkKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5WaXNpYmxlKGZpZWxkLnZhbHVlLCAhKGZpZWxkcy5pbmRleE9mKGZpZWxkLnZhbHVlKSA8IDApKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ3JpZEFjdGlvbkNoYW5nZSA9IChhY3Rpb24pID0+IHtcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcmFkaXhcclxuICAgIHN3aXRjaCAocGFyc2VJbnQoYWN0aW9uKSkge1xyXG4gICAgICBjYXNlIEFjdGlvbi5TQVZFOlxyXG4gICAgICAgIHRoaXMuc2F2ZVN0YXRlKCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlJFRlJFU0g6XHJcbiAgICAgICAgdGhpcy5ncmlkQXBpLnNldFNvcnRNb2RlbChudWxsKTtcclxuICAgICAgICB0aGlzLnNlYXJjaENyaXRlcmlhID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgICAgICAgdGhpcy5zZWFyY2hDb21wLnJlbW92ZUFsbCgpO1xyXG4gICAgICAgIHRoaXMuZmlsdGVyUXVlcnkgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgICAgIGNvbnN0IHF1ZXJ5S2V5cyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMua2V5cygpIDogW107XHJcbiAgICAgICAgaWYgKHF1ZXJ5S2V5cy5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgICBxdWVyeUtleXMuZm9yRWFjaChrZXkgPT4ge1xyXG4gICAgICAgICAgICBsZXQgdmFsdWUgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpIDogbnVsbDtcclxuICAgICAgICAgICAgdGhpcy5maWx0ZXJRdWVyeSA9IHRoaXMuZmlsdGVyUXVlcnkuc2V0KGtleSwgdmFsdWUpO1xyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHRoaXMuZmlsdGVyUXVlcnkgPSB0aGlzLmZpbHRlclF1ZXJ5LnNldCgnX3N0YXJ0JywgJzEnKTtcclxuXHJcbiAgICAgICAgdGhpcy5wYWdlID0gMTtcclxuICAgICAgICB0aGlzLmdyaWRSZXF1ZXN0Q2FsbCh0aGlzLmdyaWRSZXF1ZXN0LCB0aGlzLmZpbHRlclF1ZXJ5KTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uRVhDRUw6XHJcbiAgICAgICAgLy8gY29uc3QgcGFyYW1zID0geyBwcm9jZXNzQ2VsbENhbGxiYWNrOiBleHBvcnRUb0NvbHVtbiB9O1xyXG4gICAgICAgIC8vIHRoaXMuZ3JpZEFwaS5leHBvcnREYXRhQXNDc3YocGFyYW1zKTtcclxuICAgICAgICB0aGlzLmV4cG9ydFhMU1goKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uUERGOlxyXG4gICAgICAgIC8vLy90aGlzLmdlbmVyYXRlUGRmKCk7XHJcbiAgICAgICAgdGhpcy5wZGZFeHBvcnQoKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uUkVTVE9SRTpcclxuICAgICAgICB0aGlzLnJlc3RvcmVzdGF0ZSgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5FRElUOlxyXG4gICAgICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbiA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlZJU0lCSUxUWTpcclxuICAgICAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuID0gdHJ1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHRoaXMuYWN0aW9uU2VsZWN0ZWQgPSAnJztcclxuICB9XHJcblxyXG4gIHByb2Nlc3NDb2x1bW5WaXNpYmlsdHlTdGF0ZShjb2xEZWY6IEFycmF5PENvbERlZj4pIHtcclxuICAgIGNvbnN0IG9wdGlvbnM6IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfVtdID0gW107XHJcbiAgICBjb2xEZWYuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgIGNvbnN0IG9wdGlvbjogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9ID0geyB2YWx1ZTogJycgfTtcclxuICAgICAgb3B0aW9uLnZhbHVlID0gY29sLmZpZWxkLFxyXG4gICAgICAgIG9wdGlvbi5sYWJlbCA9IGNvbC5oZWFkZXJOYW1lO1xyXG4gICAgICBpZiAoIWNvbC5oaWRlKSB7XHJcbiAgICAgICAgdGhpcy52aXNpYmlsaXR5U2VsZWN0ZWQucHVzaChjb2wuZmllbGQpO1xyXG4gICAgICB9XHJcbiAgICAgIG9wdGlvbnMucHVzaChvcHRpb24pO1xyXG4gICAgfVxyXG4gICAgKTtcclxuICAgIHJldHVybiBvcHRpb25zO1xyXG4gIH1cclxuXHJcblxyXG4gIGV4cG9ydFhMU1ggPSAoKSA9PiB7XHJcbiAgICBjb25zdCBkYXRhID0gW1xyXG4gICAgICBbXSAvLyBoZWFkZXIgcm93XHJcbiAgICBdO1xyXG4gICAgY29uc3Qgcm93cyA9IHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YTtcclxuICAgIGNvbnN0IHNoZWV0ID0ge307XHJcbiAgICBsZXQgaiA9IDA7XHJcbiAgICBjb25zdCBjb2x1bW5zID0gdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzO1xyXG4gICAgY29uc3QgbGVmdENvbCA9IFtdO1xyXG4gICAgY29uc3QgbWlkQ29sID0gW107XHJcbiAgICBjb25zdCByaWdodENvbCA9IFtdO1xyXG4gICAgY29sdW1ucy5mb3JFYWNoKChjb2w6IGFueSkgPT4ge1xyXG4gICAgICBpZiAoKGNvbC5oZWFkZXJOYW1lKSAmJiAoY29sLmhlYWRlck5hbWUgIT09ICcnKSkge1xyXG4gICAgICAgIGlmIChjb2wucGlubmVkTGVmdCAmJiBjb2wucGlubmVkTGVmdCA9PT0gdHJ1ZSkge1xyXG4gICAgICAgICAgbGVmdENvbC5wdXNoKGNvbCk7XHJcbiAgICAgICAgfSBlbHNlIGlmIChjb2wucGlubmVkUmlnaHQgJiYgY29sLnBpbm5lZFJpZ2h0ID09PSB0cnVlKSB7XHJcbiAgICAgICAgICByaWdodENvbC5wdXNoKGNvbCk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIG1pZENvbC5wdXNoKGNvbCk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9KTtcclxuXHJcbiAgICBjb25zdCBmaW4gPSBsZWZ0Q29sLmNvbmNhdChtaWRDb2wpLmNvbmNhdChyaWdodENvbCk7XHJcblxyXG4gICAgZmluLmZvckVhY2goKGNvbCwgaSkgPT4ge1xyXG4gICAgICAvLyBoaWRlIGNvbHVtbiBoZWFkZXIgaW4gZXhwb3J0XHJcbiAgICAgIGxldCBzaG93Q29sSGVhZGVyID0gdHJ1ZTtcclxuICAgICAgaWYgKGNvbC5leHBvcnRUb0NvbCAhPSBudWxsXHJcbiAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sICE9PSAnJyAmJiBjb2wuZXhwb3J0VG9Db2wgPT09IGZhbHNlKSB7XHJcbiAgICAgICAgc2hvd0NvbEhlYWRlciA9IGZhbHNlO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBpZiAoY29sLmhlYWRlck5hbWUpIHtcclxuICAgICAgICBpZiAoIWNvbC5oaWRlICYmIGNvbC5oZWFkZXJOYW1lICE9PSAnJykge1xyXG4gICAgICAgICAgY29uc3QgbG9jID0gWExTWC51dGlscy5lbmNvZGVfY2VsbCh7XHJcbiAgICAgICAgICAgIHI6IDAsXHJcbiAgICAgICAgICAgIGM6IGpcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgaWYgKHNob3dDb2xIZWFkZXIpIHtcclxuICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICB2OiBjb2wuaGVhZGVyTmFtZVxyXG4gICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICBqKys7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBsZXQgZW5kTG9jO1xyXG4gICAgcm93cy5mb3JFYWNoKChyb3csIHJpKSA9PiB7XHJcblxyXG4gICAgICByaSArPSAxO1xyXG5cclxuICAgICAgbGV0IGNpID0gMDtcclxuICAgICAgZmluLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wuZmllbGQgIT09ICdzZWxlY3Rpb25Sb3dIZWFkZXJDb2wnKSB7XHJcblxyXG4gICAgICAgICAgLy8gaGlkZSBjb2x1bW4gZnJvbSBleHBvcnQgdG8gZXhjZWxcclxuICAgICAgICAgIGxldCBzaG93Q29sID0gdHJ1ZTtcclxuICAgICAgICAgIGlmIChjb2wuZXhwb3J0VG9Db2wgIT0gbnVsbCAmJlxyXG4gICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wgIT09ICcnXHJcbiAgICAgICAgICAgICYmIGNvbC5leHBvcnRUb0NvbCA9PT0gZmFsc2UpIHtcclxuICAgICAgICAgICAgc2hvd0NvbCA9IGZhbHNlO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKHNob3dDb2wgJiYgIWNvbC5oaWRlKSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGxvYyA9IFhMU1gudXRpbHMuZW5jb2RlX2NlbGwoe1xyXG4gICAgICAgICAgICAgIHI6IHJpLFxyXG4gICAgICAgICAgICAgIGM6IGNpXHJcbiAgICAgICAgICAgIH0pO1xyXG5cclxuICAgICAgICAgICAgaWYgKGNvbC5leHBvcnRUb0NvbCAhPSBudWxsICYmXHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sICE9PSAnJyAmJlxyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbC5sZW5ndGggPiAwKSB7XHJcblxyXG4gICAgICAgICAgICAgIGxldCB2YWwgPSAnJztcclxuICAgICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wuZm9yRWFjaChjb2wuZXhwb3J0VG9Db2wsIChpdGVtKSA9PiB7XHJcbiAgICAgICAgICAgICAgICAvLyB2YWwgKz0gcm93LmVudGl0eVtpdGVtLmNvbF07XHJcbiAgICAgICAgICAgICAgICB2YWwgKz0gKHJvdy5lbnRpdHlbaXRlbS5jb2xdXHJcbiAgICAgICAgICAgICAgICAgICYmIHJvdy5lbnRpdHlbaXRlbS5jb2xdICE9IG51bGwpID8gcm93LmVudGl0eVtpdGVtLmNvbF0gKyAnICcgOiAnJztcclxuICAgICAgICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICAgIHY6IHZhbCxcclxuICAgICAgICAgICAgICAgIHQ6ICdzJ1xyXG4gICAgICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgICB9IGVsc2Uge1xyXG5cclxuICAgICAgICAgICAgICAvL2lmIChjb2wuY29sRGVmLnZpc2libGUpIHtcclxuICAgICAgICAgICAgICBzaGVldFtsb2NdID0ge1xyXG4gICAgICAgICAgICAgICAgdjogKChyb3dbY29sLmZpZWxkXSlcclxuICAgICAgICAgICAgICAgICAgJiYgcm93W2NvbC5maWVsZF0gIT0gbnVsbCkgP1xyXG4gICAgICAgICAgICAgICAgICByb3dbY29sLmZpZWxkXSA6ICcnLFxyXG4gICAgICAgICAgICAgICAgdDogJ3MnXHJcbiAgICAgICAgICAgICAgfTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICBlbmRMb2MgPSBsb2M7XHJcbiAgICAgICAgICAgIGNpICs9IDE7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgIH0pO1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCBhYWE6IGFueSA9ICdBMSc7XHJcbiAgICBzaGVldFsnIXJlZiddID0gWExTWC51dGlscy5lbmNvZGVfcmFuZ2Uoe1xyXG4gICAgICBzOiBhYWEsXHJcbiAgICAgIGU6IGVuZExvY1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCB3b3JrYm9vayA9IHtcclxuICAgICAgU2hlZXROYW1lczogWydTaGVldDEnXSxcclxuICAgICAgU2hlZXRzOiB7XHJcbiAgICAgICAgU2hlZXQxOiBzaGVldFxyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gICAgY29uc3Qgd29wdHMgPSB7XHJcbiAgICB9O1xyXG4gICAgY29uc3Qgd2JvdXQgPSBYTFNYLndyaXRlKHdvcmtib29rLCB7XHJcbiAgICAgIGJvb2tUeXBlOiAneGxzeCcsXHJcbiAgICAgIGJvb2tTU1Q6IGZhbHNlLFxyXG4gICAgICB0eXBlOiAnYmluYXJ5J1xyXG4gICAgfSk7XHJcblxyXG4gICAgc2F2ZUFzKG5ldyBCbG9iKFtzMmFiKHdib3V0KV0sIHtcclxuICAgICAgdHlwZTogJydcclxuICAgIH0pLCB0aGlzLmdyaWRJZCArICcueGxzeCcpO1xyXG5cclxuICAgIGZ1bmN0aW9uIHMyYWIocykge1xyXG4gICAgICBjb25zdCBidWYgPSBuZXcgQXJyYXlCdWZmZXIocy5sZW5ndGgpO1xyXG4gICAgICBjb25zdCB2aWV3ID0gbmV3IFVpbnQ4QXJyYXkoYnVmKTtcclxuICAgICAgZm9yICh2YXIgaSA9IDA7IGkgIT0gcy5sZW5ndGg7ICsraSkgdmlld1tpXSA9IHMuY2hhckNvZGVBdChpKSAmIDB4RkY7XHJcbiAgICAgIHJldHVybiBidWY7XHJcbiAgICB9XHJcbiAgfVxyXG4gIC8vIGdyaWRDb2x1bW5Nb2RhbENsb3NlID0gKCkgPT4ge1xyXG5cclxuICAvLyB9XHJcblxyXG4gIGdyaWRDb2x1bW5Nb2RhbENsb3NlID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuID0gIXRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbjtcclxuICB9XHJcblxyXG4gIGdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlDbG9zZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSAhdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbjtcclxuICB9XHJcblxyXG4gIGdlbmVyYXRlUGRmKCkge1xyXG4gICAgbGV0IGtleXNBcnJheSA9IFtdOy8vT2JqZWN0LmtleXModGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhWzBdKTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChjb2x1bW4pID0+IHtcclxuICAgICAga2V5c0FycmF5LnB1c2goY29sdW1uWydmaWVsZCddKTtcclxuICAgIH0pO1xyXG4gICAgbGV0IGRvY3VtZW50RGVmaW5pdGlvbiA9IHtcclxuICAgICAgY29udGVudDogW1xyXG4gICAgICAgIHtcclxuICAgICAgICAgIGxheW91dDogJ2xpZ2h0SG9yaXpvbnRhbExpbmVzJywgLy8gb3B0aW9uYWxcclxuICAgICAgICAgIHRhYmxlOiB7XHJcbiAgICAgICAgICAgIC8vIGhlYWRlcnMgYXJlIGF1dG9tYXRpY2FsbHkgcmVwZWF0ZWQgaWYgdGhlIHRhYmxlIHNwYW5zIG92ZXIgbXVsdGlwbGUgcGFnZXNcclxuICAgICAgICAgICAgLy8geW91IGNhbiBkZWNsYXJlIGhvdyBtYW55IHJvd3Mgc2hvdWxkIGJlIHRyZWF0ZWQgYXMgaGVhZGVyc1xyXG4gICAgICAgICAgICBoZWFkZXJSb3dzOiAxLFxyXG4gICAgICAgICAgICAvLyAgd2lkdGhzOiBbICcqJywgJ2F1dG8nLCAxMDAsICcqJyBdLFxyXG5cclxuICAgICAgICAgICAgYm9keTogW1xyXG4gICAgICAgICAgICBdXHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICBdLFxyXG4gICAgICBzdHlsZXM6IHtcclxuICAgICAgICBmb290ZXJTdHlsZToge1xyXG4gICAgICAgICAgZm9udFNpemU6IDEwLFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIG1hcmdpbjogWzQwLCAwLCAwLCAwXVxyXG4gICAgICAgIH0sXHJcbiAgICAgICAgaGVhZGVyOiB7XHJcbiAgICAgICAgICBmb250U2l6ZTogMjAsXHJcbiAgICAgICAgICBib2xkOiB0cnVlLFxyXG4gICAgICAgICAgbWFyZ2luOiBbNDAsIDIwLCAwLCAwXVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfTtcclxuICAgIGRvY3VtZW50RGVmaW5pdGlvbi5jb250ZW50WzBdLnRhYmxlLmJvZHkucHVzaChrZXlzQXJyYXkpO1xyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3Qgcm93ID0gW107XHJcbiAgICAgIGZvciAobGV0IGogPSAwOyBqIDwga2V5c0FycmF5Lmxlbmd0aDsgaisrKSB7XHJcbiAgICAgICAgY29uc3Qga2V5ID0ga2V5c0FycmF5W2pdO1xyXG4gICAgICAgIHJvdy5wdXNoKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YVtpXVtrZXldKTtcclxuICAgICAgfVxyXG4gICAgICBkb2N1bWVudERlZmluaXRpb24uY29udGVudFswXS50YWJsZS5ib2R5LnB1c2gocm93KTtcclxuICAgIH1cclxuICAgIC8vY29uc3QgZG9jdW1lbnREZWZpbml0aW9uID0geyBjb250ZW50OiAnVGhpcyBpcyBhbiBzYW1wbGUgUERGIHByaW50ZWQgd2l0aCBwZGZNYWtlJyB9O1xyXG4gICAgY29uc3QgdGFibGVMYXlvdXRzID0ge1xyXG4gICAgICBleGFtcGxlTGF5b3V0OiB7XHJcbiAgICAgICAgaExpbmVXaWR0aDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIGlmIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUuYm9keS5sZW5ndGgpIHtcclxuICAgICAgICAgICAgcmV0dXJuIDA7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IG5vZGUudGFibGUuaGVhZGVyUm93cykgPyAyIDogMTtcclxuICAgICAgICB9LFxyXG4gICAgICAgIHZMaW5lV2lkdGg6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoKSA/IDIgOiAxO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgaExpbmVDb2xvcjogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLmJvZHkubGVuZ3RoKSA/ICdibGFjaycgOiAnZ3JheSc7XHJcbiAgICAgICAgfSxcclxuICAgICAgICBwYWRkaW5nTGVmdDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLndpZHRocy5sZW5ndGgpID8gJ2JsYWNrJyA6ICdncmF5JztcclxuICAgICAgICB9LFxyXG4gICAgICAgIHBhZGRpbmdSaWdodDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoIC0gMSkgPyAwIDogODtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH07XHJcbiAgICB0aGlzLnBkZk1ha2UuY3JlYXRlUGRmKGRvY3VtZW50RGVmaW5pdGlvbiwgdGFibGVMYXlvdXRzKS5vcGVuKCk7XHJcbiAgfVxyXG5cclxuICBwZGZFeHBvcnQgPSAoKSA9PiB7XHJcbiAgICBjb25zdCBleHBvcnRDb2x1bW5IZWFkZXJzID0gdGhpcy5nZXRDb2x1bW5IZWFkZXJzKCk7XHJcbiAgICBjb25zdCBleHBvcnREYXRhID0gdGhpcy5nZXREYXRhKGV4cG9ydENvbHVtbkhlYWRlcnMpO1xyXG4gICAgY29uc3QgZG9jRGVmaW5pdGlvbiA9IHRoaXMucHJlcGFyZUFzUGRmKGV4cG9ydENvbHVtbkhlYWRlcnMsIGV4cG9ydERhdGEpO1xyXG4gICAgY29uc3QgaXNJRU9yRWRnZSA9IC9tc2llXFxzfHRyaWRlbnRcXC98ZWRnZVxcLy9pLnRlc3Qod2luZG93Lm5hdmlnYXRvci51c2VyQWdlbnQpXHJcblxyXG4gICAgaWYgKGlzSUVPckVkZ2UpIHtcclxuICAgICAgdGhpcy5kb3dubG9hZFBERih0aGlzLmxhYmVsLCBkb2NEZWZpbml0aW9uKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHBkZk1ha2UuY3JlYXRlUGRmKGRvY0RlZmluaXRpb24pLm9wZW4oKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGRvd25sb2FkUERGID0gKGZpbGVOYW1lLCBkb2NEZWZpbml0aW9uKSA9PiB7XHJcbiAgICBjb25zdCBEID0gZG9jdW1lbnQ7XHJcbiAgICBjb25zdCBhID0gRC5jcmVhdGVFbGVtZW50KCdhJyk7XHJcbiAgICBjb25zdCBzdHJNaW1lVHlwZSA9ICdhcHBsaWNhdGlvbi9vY3RldC1zdHJlYW07Y2hhcnNldD11dGYtOCc7XHJcbiAgICBsZXQgcmF3RmlsZTtcclxuICAgIGxldCBpZVZlcnNpb247XHJcblxyXG4gICAgaWVWZXJzaW9uID0gLypAY2Nfb24hQCovZmFsc2UgfHwgISFkb2N1bWVudFsnZG9jdW1lbnRNb2RlJ107XHJcblxyXG4gICAgY29uc3QgZG9jID0gcGRmTWFrZS5jcmVhdGVQZGYoZG9jRGVmaW5pdGlvbik7XHJcbiAgICBsZXQgYmxvYjtcclxuXHJcbiAgICBkb2MuZ2V0QnVmZmVyKChidWZmZXIpID0+IHtcclxuICAgICAgYmxvYiA9IG5ldyBCbG9iKFtidWZmZXJdKTtcclxuXHJcbiAgICAgIC8vIElFMTArXHJcbiAgICAgIGlmIChuYXZpZ2F0b3IubXNTYXZlQmxvYikge1xyXG4gICAgICAgIHJldHVybiBuYXZpZ2F0b3IubXNTYXZlQmxvYihcclxuICAgICAgICAgIGJsb2IsIGZpbGVOYW1lXHJcbiAgICAgICAgKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgLy8gUHJldmlvdXNseTogICYmIGllVmVyc2lvbiA8IDEwXHJcbiAgICAgIC8vIGllVmVyc2lvbiBub3cgcmV0dXJucyBhIGJvb2xlYW4gZm9yIHRoZVxyXG4gICAgICAvLyBzYWtlIG9mIHNhbml0eS4gV2UganVzdCBjaGVjayBgbXNTYXZlQmxvYmAgZmlyc3QuXHJcbiAgICAgIGlmIChpZVZlcnNpb24pIHtcclxuICAgICAgICBjb25zdCBmcmFtZSA9IEQuY3JlYXRlRWxlbWVudCgnaWZyYW1lJyk7XHJcbiAgICAgICAgZG9jdW1lbnQuYm9keS5hcHBlbmRDaGlsZChmcmFtZSk7XHJcblxyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQub3BlbigndGV4dC9odG1sJywgJ3JlcGxhY2UnKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50LndyaXRlKGJsb2IpO1xyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQuY2xvc2UoKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmZvY3VzKCk7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5kb2N1bWVudC5leGVjQ29tbWFuZCgnU2F2ZUFzJywgdHJ1ZSwgZmlsZU5hbWUpO1xyXG5cclxuICAgICAgICBkb2N1bWVudC5ib2R5LnJlbW92ZUNoaWxkKGZyYW1lKTtcclxuICAgICAgICByZXR1cm4gdHJ1ZTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRDb2x1bW5IZWFkZXJzID0gKCkgPT4ge1xyXG4gICAgbGV0IGhlYWRlcnMgPSBbXTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcbiAgICAgIGlmICgoIWdyaWRDb2wuaGlkZSkgJiZcclxuICAgICAgICBncmlkQ29sLmV4cG9ydGVyU3VwcHJlc3NFeHBvcnQgIT09IHRydWUpIHtcclxuICAgICAgICBoZWFkZXJzLnB1c2goe1xyXG4gICAgICAgICAgbmFtZTogZ3JpZENvbC5maWVsZCxcclxuICAgICAgICAgIGRpc3BsYXlOYW1lOiBncmlkQ29sLmhlYWRlck5hbWUsXHJcbiAgICAgICAgICB3aWR0aDogZ3JpZENvbC53aWR0aCxcclxuICAgICAgICAgIGV4cG9ydFRvQ29sOiBncmlkQ29sLmdyaWRDb2wsXHJcbiAgICAgICAgICBhbGlnbjogZ3JpZENvbC50eXBlID09PSAnbnVtYmVyJyA/ICdyaWdodCcgOiAnbGVmdCdcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBoZWFkZXJzID0gaGVhZGVycy5zbGljZSgwLCAxMSk7XHJcbiAgICByZXR1cm4gaGVhZGVycztcclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoY29sdW1uSGVhZGVyKSA9PiB7XHJcbiAgICBjb25zdCBkYXRhID0gW107XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEuZm9yRWFjaCgocm93LCBpbmRleCkgPT4ge1xyXG4gICAgICBpZiAocm93LmV4cG9ydGVyRW5hYmxlRXhwb3J0aW5nICE9PSBmYWxzZSkge1xyXG4gICAgICAgIGNvbnN0IGV4dHJhY3RlZFJvdyA9IFtdO1xyXG4gICAgICAgIGNvbHVtbkhlYWRlci5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcblxyXG4gICAgICAgICAgY29uc3QgY2VsbFZhbHVlID0gcm93W2dyaWRDb2wubmFtZV07XHJcbiAgICAgICAgICBjb25zdCBleHRyYWN0ZWRGaWVsZCA9IHtcclxuICAgICAgICAgICAgdmFsdWU6XHJcbiAgICAgICAgICAgICAgdGhpcy5leHBvcnRlckZpZWxkQ2FsbGJhY2socm93LCBncmlkQ29sLCBjZWxsVmFsdWUpXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgZXh0cmFjdGVkUm93LnB1c2goZXh0cmFjdGVkRmllbGQpO1xyXG4gICAgICAgIH0pO1xyXG5cclxuICAgICAgICBkYXRhLnB1c2goZXh0cmFjdGVkUm93KTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gZGF0YTtcclxuICB9XHJcblxyXG4gIGZvcm1hdFJvd0FzUGRmID0gKCkgPT4ge1xyXG4gICAgcmV0dXJuIChyb3cpID0+IHtcclxuICAgICAgcmV0dXJuIHJvdy5tYXAodGhpcy5mb3JtYXRGaWVsZEFzUGRmU3RyaW5nKTtcclxuICAgIH07XHJcbiAgfVxyXG5cclxuICBwcmVwYXJlQXNQZGYgPSAoZXhwb3J0Q29sdW1uSGVhZGVycywgZXhwb3J0RGF0YSkgPT4ge1xyXG4gICAgY29uc3QgaGVhZGVyV2lkdGhzID0gdGhpcy5jYWxjdWxhdGVQZGZIZWFkZXJXaWR0aHMoZXhwb3J0Q29sdW1uSGVhZGVycyk7XHJcblxyXG4gICAgY29uc3QgaGVhZGVyQ29sdW1ucyA9IGV4cG9ydENvbHVtbkhlYWRlcnMubWFwKChoZWFkZXIpID0+IHtcclxuICAgICAgcmV0dXJuIHsgdGV4dDogaGVhZGVyLmhlYWRlck5hbWUgPT09IHVuZGVmaW5lZCA/IGhlYWRlci5kaXNwbGF5TmFtZSA6IGhlYWRlci5oZWFkZXJOYW1lLCBzdHlsZTogJ3RhYmxlSGVhZGVyJyB9O1xyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3Qgc3RyaW5nRGF0YSA9IGV4cG9ydERhdGEubWFwKHRoaXMuZm9ybWF0Um93QXNQZGYoKSk7XHJcblxyXG4gICAgY29uc3QgYWxsRGF0YSA9IFtoZWFkZXJDb2x1bW5zXS5jb25jYXQoc3RyaW5nRGF0YSk7XHJcblxyXG4gICAgbGV0IGRvY0RlZmluaXRpb246IGFueSA9IHtcclxuICAgICAgcGFnZU9yaWVudGF0aW9uOiAnbGFuZHNjYXBlJyxcclxuICAgICAgcGFnZVNpemU6ICdBNCcsXHJcbiAgICAgIGNvbnRlbnQ6IFt7XHJcbiAgICAgICAgc3R5bGU6ICd0YWJsZVN0eWxlJyxcclxuICAgICAgICB0YWJsZToge1xyXG4gICAgICAgICAgaGVhZGVyUm93czogMSxcclxuICAgICAgICAgIHdpZHRoczogaGVhZGVyV2lkdGhzLFxyXG4gICAgICAgICAgYm9keTogYWxsRGF0YVxyXG4gICAgICAgIH1cclxuICAgICAgfV0sXHJcbiAgICAgIHN0eWxlczoge1xyXG4gICAgICAgIHRhYmxlU3R5bGU6IHtcclxuICAgICAgICAgIHBhZGRpbmc6IFswLCAwLCAwLCAwXVxyXG4gICAgICAgIH0sXHJcbiAgICAgICAgdGFibGVIZWFkZXI6IHtcclxuICAgICAgICAgIGZvbnRTaXplOiA5LFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIGl0YWxpY3M6IGZhbHNlLFxyXG4gICAgICAgICAgY29sb3I6ICdibGFjaydcclxuICAgICAgICB9XHJcbiAgICAgIH0sXHJcbiAgICAgIGRlZmF1bHRTdHlsZToge1xyXG4gICAgICAgIGZvbnRTaXplOiA3XHJcbiAgICAgIH1cclxuICAgIH07XHJcblxyXG5cclxuXHJcbiAgICBkb2NEZWZpbml0aW9uLmhlYWRlciA9IHtcclxuICAgICAgdGV4dDogdGhpcy5sYWJlbCxcclxuICAgICAgc3R5bGU6ICdoZWFkZXJTdHlsZSdcclxuICAgIH07XHJcblxyXG4gICAgLy8vL2lmIChncmlkLm9wdGlvbnMuZXhwb3J0ZXJQZGZGb290ZXIpIHtcclxuICAgIGRvY0RlZmluaXRpb24uZm9vdGVyID0gZnVuY3Rpb24gKGN1cnJlbnRQYWdlLCBwYWdlQ291bnQpIHtcclxuICAgICAgcmV0dXJuIHtcclxuICAgICAgICB0ZXh0OiBjdXJyZW50UGFnZS50b1N0cmluZygpICsgJyBvZiAnICsgcGFnZUNvdW50LnRvU3RyaW5nKCksXHJcbiAgICAgICAgc3R5bGU6ICdmb290ZXJTdHlsZSdcclxuICAgICAgfTtcclxuICAgIH07XHJcbiAgICAvLy8vIH1cclxuXHJcbiAgICAvLy8vICBkb2NEZWZpbml0aW9uID0gKCkgPT4ge1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuZm9vdGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDAsIDAsIDBdXHJcbiAgICB9O1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuaGVhZGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDIwLCAwLCAwXVxyXG4gICAgfTtcclxuICAgIC8vLy8gcmV0dXJuIGRvY0RlZmluaXRpb247XHJcbiAgICAvLy8vIH07XHJcbiAgICByZXR1cm4gZG9jRGVmaW5pdGlvbjtcclxuXHJcbiAgfVxyXG5cclxuXHJcbiAgY2FsY3VsYXRlUGRmSGVhZGVyV2lkdGhzID0gKGV4cG9ydEhlYWRlcnMpID0+IHtcclxuICAgIGxldCBiYXNlR3JpZFdpZHRoID0gMDtcclxuICAgIGV4cG9ydEhlYWRlcnMuZm9yRWFjaCgodmFsdWUpID0+IHtcclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnbnVtYmVyJykge1xyXG4gICAgICAgIGJhc2VHcmlkV2lkdGggKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGxldCBleHRyYUNvbHVtbnMgPSAwO1xyXG4gICAgZXhwb3J0SGVhZGVycy5mb3JFYWNoKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodmFsdWUud2lkdGggPT09ICcqJykge1xyXG4gICAgICAgIGV4dHJhQ29sdW1ucyArPSAxMDA7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnc3RyaW5nJyAmJiB2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pKSB7XHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgICAgIGNvbnN0IHBlcmNlbnQgPSBwYXJzZUludCh2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pWzBdKTtcclxuXHJcbiAgICAgICAgdmFsdWUud2lkdGggPSBiYXNlR3JpZFdpZHRoICogcGVyY2VudCAvIDEwMDtcclxuICAgICAgICBleHRyYUNvbHVtbnMgKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGNvbnN0IGdyaWRXaWR0aCA9IGJhc2VHcmlkV2lkdGggKyBleHRyYUNvbHVtbnM7XHJcblxyXG4gICAgcmV0dXJuIGV4cG9ydEhlYWRlcnMubWFwKChoZWFkZXIpID0+IHtcclxuICAgICAgcmV0dXJuIGhlYWRlci53aWR0aCA9PT0gJyonID8gaGVhZGVyLndpZHRoIDogaGVhZGVyLndpZHRoICpcclxuICAgICAgICA2NzUgLyBncmlkV2lkdGg7XHJcbiAgICB9KTtcclxuXHJcbiAgfVxyXG5cclxuICBleHBvcnRlckZpZWxkQ2FsbGJhY2sgPSAocm93LCBjb2wsIHZhbHVlKSA9PiB7XHJcbiAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbFxyXG4gICAgICAmJiBjb2wuZXhwb3J0VG9Db2wgIT09ICcnKSB7XHJcbiAgICAgIGxldCB2YWwgPSAnJztcclxuXHJcbiAgICAgIGNvbC5leHBvcnRUb0NvbC5mb3JFYWNoKChpdGVtKSA9PiB7XHJcbiAgICAgICAgdmFsICs9IHJvd1tpdGVtLmNvbF0gPyByb3dbaXRlbS5jb2xdICsgJyAnIDogJyc7XHJcbiAgICAgIH0pO1xyXG4gICAgICB2YWx1ZSA9IHZhbC50cmltKCk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBmb3JtYXRGaWVsZEFzUGRmU3RyaW5nID0gKGZpZWxkKSA9PiB7XHJcbiAgICBsZXQgcmV0dXJuVmFsO1xyXG4gICAgaWYgKGZpZWxkLnZhbHVlID09IG51bGwpIHsgLy8gd2Ugd2FudCB0byBjYXRjaCBhbnl0aGluZyBudWxsLWlzaCwgaGVuY2UganVzdCA9PSBub3QgPT09XHJcbiAgICAgIHJldHVyblZhbCA9ICcnO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ251bWJlcicpIHtcclxuICAgICAgcmV0dXJuVmFsID0gZmllbGQudmFsdWUudG9TdHJpbmcoKTtcclxuICAgIH0gZWxzZSBpZiAodHlwZW9mIChmaWVsZC52YWx1ZSkgPT09ICdib29sZWFuJykge1xyXG4gICAgICByZXR1cm5WYWwgPSAoZmllbGQudmFsdWUgPyAnVFJVRScgOiAnRkFMU0UnKTtcclxuICAgIH0gZWxzZSBpZiAodHlwZW9mIChmaWVsZC52YWx1ZSkgPT09ICdzdHJpbmcnKSB7XHJcbiAgICAgIHJldHVyblZhbCA9IGZpZWxkLnZhbHVlLnJlcGxhY2UoL1wiL2csICdcIlwiJyk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm5WYWwgPSBKU09OLnN0cmluZ2lmeShmaWVsZC52YWx1ZSkucmVwbGFjZSgvXlwiLywgJycpLnJlcGxhY2UoL1wiJC8sICcnKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAoZmllbGQuYWxpZ25tZW50ICYmIHR5cGVvZiAoZmllbGQuYWxpZ25tZW50KSA9PT0gJ3N0cmluZycpIHtcclxuICAgICAgcmV0dXJuVmFsID0geyB0ZXh0OiByZXR1cm5WYWwsIGFsaWdubWVudDogZmllbGQuYWxpZ25tZW50IH07XHJcbiAgICB9XHJcblxyXG4gICAgcmV0dXJuIHJldHVyblZhbDtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsID0gKHJlcXVlc3Q6IElSZXF1ZXN0LCBmaWx0ZXJRdWVyeT86IEh0dHBQYXJhbXMpOiBhbnkgPT4ge1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdENhbGwocmVxdWVzdCwgZmlsdGVyUXVlcnkpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBncmlkUmVxdWVzdENhbGwgPSAoZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0LCBmaWx0ZXJRdWVyeTogSHR0cFBhcmFtcykgPT4ge1xyXG4gICAgdGhpcy53YXRjaGVyU3Vic2NyaXB0aW9uID0gdGhpcy5ncmlkU2VydmljZS5nZXREYXRhKGdyaWRSZXF1ZXN0LCBmaWx0ZXJRdWVyeSwgdGhpcy5ncmlkUmVxdWVzdC5oZWFkZXJzKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdO1xyXG4gICAgICAvLy90aGlzLmdyaWRJZCA9IHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXNbJ2dyaWRJZCddO1xyXG5cclxuXHJcbiAgICAgIGlmIChyZXNwb25zZS5fbGlua3MgIT09IG51bGwgJiZcclxuICAgICAgICByZXNwb25zZS5fbGlua3MgIT09IHVuZGVmaW5lZCAmJlxyXG4gICAgICAgIHJlc3BvbnNlLl9saW5rcy5zZWxmICE9PSBudWxsICYmXHJcbiAgICAgICAgcmVzcG9uc2UuX2xpbmtzLnNlbGYgIT09IHVuZGVmaW5lZFxyXG4gICAgICApIHtcclxuICAgICAgICBjb25zdCBwYXJtVmFsdWUgPSBnZXRVUkxQYXJhbWV0ZXIocmVzcG9uc2UuX2xpbmtzLnNlbGYuaHJlZiwgJ19udW0nKTtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMucGFnZVNpemUgPSBwYXJzZUludChwYXJtVmFsdWUpO1xyXG4gICAgICAgIGNvbnN0IHBhcm1WYWx1ZVRvdGFsID0gZ2V0VVJMUGFyYW1ldGVyKHJlc3BvbnNlLl9saW5rcy5zZWxmLmhyZWYsICdfY291bnQnKTtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMudG90YWxDb3VudCA9IHBhcnNlSW50KHBhcm1WYWx1ZVRvdGFsKTtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMucGFnZVNpemUgPSByZXNwb25zZS5jb3VudDtcclxuICAgICAgfVxyXG4gICAgICB0aGlzLmxpbmtzID0gcmVzcG9uc2UuX2xpbmtzO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRSb3dEYXRhKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSk7XHJcbiAgICAgIC8vLyB0aGlzLmFkZGl0aW9uYWxQYXJhbXMgPSByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zO1xyXG4gICAgICAvLy90aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkQWRkaXRvbmFsUGFyYW1zKHRoaXMuZ3JpZElkLCByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zKTtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICBpZiAodGhpcy5ncmlkQXBpLmFwaSAmJiB0aGlzLmdyaWRBcGkuYXBpLnNpemVDb2x1bW5zVG9GaXQpIHtcclxuICAgICAgICB0aGlzLmdyaWRBcGkuYXBpLnNpemVDb2x1bW5zVG9GaXQoKTtcclxuICAgICAgfVxyXG4gICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICB0aGlzLmdyaWRBcGkuYXBpLnJlc2V0Um93SGVpZ2h0cygpO1xyXG4gICAgICB9LCA1MDApO1xyXG4gICAgICB0aGlzLndhdGNoZXJTdWJzY3JpcHRpb24udW5zdWJzY3JpYmUoKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBuZXh0UmVjb3JkID0gKHBhZ2VSZXF1ZXN0OiBJUmVxdWVzdCwgcGFnZU51bWJlcjogbnVtYmVyKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRVcGRhdGVSZXF1ZXN0Q2FsbChwYWdlUmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNhbGNTdHlsZSA9IChkaXNwbGF5UGFuZWxWOiBib29sZWFuID0gdHJ1ZSkgPT4ge1xyXG4gICAgaWYgKHRoaXMud2lkdGggPT09IDApIHtcclxuICAgICAgdGhpcy53aWR0aCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5jbGllbnRXaWR0aDtcclxuICAgIH1cclxuICAgIGNvbnN0IHdpZHRoTGVmdCA9IHRoaXMud2lkdGggLSB0aGlzLnBhZ2luYXRvcldpZHRoO1xyXG4gICAgaWYgKHdpZHRoTGVmdCA8IDQwMCkge1xyXG4gICAgICBpZiAoIWRpc3BsYXlQYW5lbFYpIHtcclxuICAgICAgICB0aGlzLnNlYXJjaEJveFdpZHRoID0gdGhpcy53aWR0aCAtIDEwMDtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLnNlYXJjaEJveFdpZHRoID0gMzUwO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuZGlzcGxheVBhbmVsID0gZGlzcGxheVBhbmVsVjtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSB3aWR0aExlZnQgLSA0MDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudENhbGwgPSAoY29sRGVmOiBhbnksIGRhdGE6IGFueSwgZXZlbnRUeXBlOiBhbnkpID0+IHtcclxuICAgIGNvbnN0IGFyZyA9IHtcclxuICAgICAgY2VsbDogY29sRGVmLFxyXG4gICAgICBkYXRhLFxyXG4gICAgICBldmVudHR5cGU6IEV2ZW50VHlwZS5DTElDS1xyXG4gICAgfTtcclxuICAgIHRoaXMuZ3JpZEV2ZW50LmVtaXQoYXJnKTtcclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIFNpbXBsZUNlbGxSZW5kZXJlcihwYXJhbXMpIHtcclxuICBjb25zdCBlRGl2ID0gZG9jdW1lbnQuY3JlYXRlRWxlbWVudCgnZGl2Jyk7XHJcbiAgZURpdi5pbm5lckhUTUwgPSAnPHNwYW4gY2xhc3M9XCJteS1jc3MtY2xhc3NcIj48Yj48YSBjbGFzcz1cImJ0bi1zaW1wbGVcIj4nICsgcGFyYW1zLmRhdGFbcGFyYW1zLmNvbERlZi5maWVsZF0gKyAnPC9hID48L2I+PC9zcGFuPic7XHJcbiAgY29uc3QgZUJ1dHRvbiA9IGVEaXYucXVlcnlTZWxlY3RvckFsbCgnLmJ0bi1zaW1wbGUnKVswXTtcclxuICBlQnV0dG9uLmFkZEV2ZW50TGlzdGVuZXIoJ2NsaWNrJywgKCkgPT4ge1xyXG4gICAgcGFyYW1zLmNvbnRleHQuY29tcG9uZW50UGFyZW50LmdyaWRFdmVudENhbGwocGFyYW1zLmNvbERlZiwgcGFyYW1zLmRhdGEsICdjbGljaycpO1xyXG4gIH0pO1xyXG5cclxuICByZXR1cm4gZURpdjtcclxufVxyXG5cclxuXHJcblxyXG5mdW5jdGlvbiBidWlsZENvbHVtblN0YXRlKG9yaWdpbmFsQ29sdW1uU3RhdGUsIGNvbHVtblN0YXRlLCBzb3J0U3RhdGUpIHtcclxuICBsZXQgY29sRGVmID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gIGZvciAobGV0IGkgPSAwOyBpIDwgY29sdW1uU3RhdGUubGVuZ3RoOyBpKyspIHtcclxuICAgIGNvbnN0IGNvbHVtbiA9IG9yaWdpbmFsQ29sdW1uU3RhdGUuZmlsdGVyKHggPT4geC5maWVsZCA9PT0gY29sdW1uU3RhdGVbaV0uY29sSWQpWzBdO1xyXG4gICAgaWYgKGNvbHVtbikge1xyXG4gICAgICBjb2xEZWYgPSBjb2xEZWYucHVzaCh7XHJcbiAgICAgICAgY29sSWQ6IGNvbHVtblN0YXRlW2ldLmNvbElkLFxyXG4gICAgICAgIGhlYWRlck5hbWU6IGNvbHVtbi5oZWFkZXJOYW1lID8gY29sdW1uLmhlYWRlck5hbWUucmVwbGFjZSgnOicsICcnKSA6ICcnLFxyXG4gICAgICAgIGZpZWxkOiBjb2x1bW5TdGF0ZVtpXS5jb2xJZCxcclxuICAgICAgICBtaW5XaWR0aDogY29sdW1uLm1pbldpZHRoLFxyXG4gICAgICAgIHdpZHRoOiBjb2x1bW5TdGF0ZVtpXS53aWR0aCxcclxuICAgICAgICBmaWx0ZXI6IGNvbHVtbi5maWx0ZXIsXHJcbiAgICAgICAgaGlkZTogY29sdW1uU3RhdGVbaV0uaGlkZSxcclxuICAgICAgICBjZWxsUmVuZGVyZXI6IGNvbHVtbi5jZWxsUmVuZGVyZXIsXHJcbiAgICAgICAgZmlsdGVyUGFyYW1zOiBjb2x1bW4uZmlsdGVyUGFyYW1zLFxyXG4gICAgICAgIHN1cHByZXNzRmlsdGVyOiBjb2x1bW4uc3VwcHJlc3NGaWx0ZXIsXHJcbiAgICAgICAgc29ydGFibGU6IGNvbHVtbi5zb3J0YWJsZSxcclxuICAgICAgICBhdXRvSGVpZ2h0OiBjb2x1bW4uYXV0b0hlaWdodCxcclxuICAgICAgICBjZWxsQ2xhc3M6IGNvbHVtbi5jZWxsQ2xhc3MsXHJcbiAgICAgICAgZHJhZ2dhYmxlOiBjb2x1bW4uZHJhZ2dhYmxlLFxyXG4gICAgICAgIHJlc2l6ZWFibGU6IGNvbHVtbi5yZXNpemVhYmxlLFxyXG4gICAgICAgIHBpbm5lZDogY29sdW1uU3RhdGVbaV0ucGlubmVkXHJcbiAgICAgIH0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmV0dXJuIGNvbERlZjtcclxufVxyXG5cclxuZnVuY3Rpb24gZXhwb3J0VG9Db2x1bW4ocGFyYW1zKSB7XHJcbiAgaWYgKHBhcmFtcy5jb2x1bW4uY29sRGVmLmV4cG9ydFRvQ29sKSB7XHJcbiAgICBsZXQgdmFsID0gJyc7XHJcbiAgICBwYXJhbXMuY29sdW1uLmNvbERlZi5leHBvcnRUb0NvbC5mb3JFYWNoKChjb2x1bW4pID0+IHtcclxuICAgICAgdmFsICs9IHBhcmFtcy5ub2RlLmRhdGFbY29sdW1uLm5hbWVdID8gcGFyYW1zLm5vZGUuZGF0YVtjb2x1bW4ubmFtZV0gOiAnJztcclxuICAgIH0pO1xyXG4gICAgcmV0dXJuIHZhbDtcclxuICB9IGVsc2Uge1xyXG4gICAgcmV0dXJuIHBhcmFtcy52YWx1ZTtcclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIGlzRmlyc3RDb2x1bW4ocGFyYW1zKSB7XHJcbiAgY29uc3QgZGlzcGxheWVkQ29sdW1ucyA9IHBhcmFtcy5jb2x1bW5BcGkuZ2V0QWxsRGlzcGxheWVkQ29sdW1ucygpO1xyXG4gIGNvbnN0IHRoaXNJc0ZpcnN0Q29sdW1uID0gZGlzcGxheWVkQ29sdW1uc1swXSA9PT0gcGFyYW1zLmNvbHVtbjtcclxuICByZXR1cm4gdGhpc0lzRmlyc3RDb2x1bW47XHJcbn1cclxuXHJcbmZ1bmN0aW9uIHJlbW92ZVVSTFBhcmFtZXRlcih1cmwsIHBhcmFtZXRlcikge1xyXG4gIC8vcHJlZmVyIHRvIHVzZSBsLnNlYXJjaCBpZiB5b3UgaGF2ZSBhIGxvY2F0aW9uL2xpbmsgb2JqZWN0XHJcbiAgdmFyIHVybHBhcnRzID0gdXJsLnNwbGl0KCc/Jyk7XHJcbiAgaWYgKHVybHBhcnRzLmxlbmd0aCA+PSAyKSB7XHJcblxyXG4gICAgdmFyIHByZWZpeCA9IGVuY29kZVVSSUNvbXBvbmVudChwYXJhbWV0ZXIpICsgJz0nO1xyXG4gICAgdmFyIHBhcnMgPSB1cmxwYXJ0c1sxXS5zcGxpdCgvWyY7XS9nKTtcclxuXHJcbiAgICAvL3JldmVyc2UgaXRlcmF0aW9uIGFzIG1heSBiZSBkZXN0cnVjdGl2ZVxyXG4gICAgZm9yICh2YXIgaSA9IHBhcnMubGVuZ3RoOyBpLS0gPiAwOykge1xyXG4gICAgICAvL2lkaW9tIGZvciBzdHJpbmcuc3RhcnRzV2l0aFxyXG4gICAgICBpZiAocGFyc1tpXS5sYXN0SW5kZXhPZihwcmVmaXgsIDApICE9PSAtMSkge1xyXG4gICAgICAgIHBhcnMuc3BsaWNlKGksIDEpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgdXJsID0gdXJscGFydHNbMF0gKyAnPycgKyBwYXJzLmpvaW4oJyYnKTtcclxuICAgIHJldHVybiB1cmw7XHJcbiAgfSBlbHNlIHtcclxuICAgIHJldHVybiB1cmw7XHJcbiAgfVxyXG59XHJcblxyXG5mdW5jdGlvbiBnZXRVUkxQYXJhbWV0ZXIodXJsLCBwYXJhbWV0ZXIpIHtcclxuICBsZXQgdmFsdWUgPSAnJztcclxuICBjb25zdCB1cmxwYXJ0cyA9IHVybC5zcGxpdCgnPycpO1xyXG4gIGlmICh1cmxwYXJ0cy5sZW5ndGggPj0gMikge1xyXG5cclxuICAgIGNvbnN0IHByZWZpeCA9IGVuY29kZVVSSUNvbXBvbmVudChwYXJhbWV0ZXIpICsgJz0nO1xyXG4gICAgY29uc3QgcGFycyA9IHVybHBhcnRzWzFdLnNwbGl0KC9bJjtdL2cpO1xyXG5cclxuICAgIGZvciAobGV0IGkgPSBwYXJzLmxlbmd0aDsgaS0tID4gMDspIHtcclxuICAgICAgaWYgKHBhcnNbaV0ubGFzdEluZGV4T2YocHJlZml4LCAwKSAhPT0gLTEpIHtcclxuICAgICAgICB2YWx1ZSA9IHBhcnNbaV0uc3BsaXQoJz0nKVsxXTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIHZhbHVlO1xyXG4gIH1cclxufVxyXG4iXX0=