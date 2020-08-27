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
        this.searchCriteria = new Array();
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
                /** @type {?} */
                let queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
                /** @type {?} */
                const filterQueryKeys = this.filterQuery ? this.filterQuery.keys() : [];
                queryKeys = [...queryKeys, ...filterQueryKeys];
                queryKeys.forEach((/**
                 * @param {?} key
                 * @return {?}
                 */
                (key) => {
                    /** @type {?} */
                    let isFilterKeyFound = false;
                    for (let i = 0; i < this.searchCriteria.length; i++) {
                        if (this.searchCriteria[i].field.toLowerCase() === key.toLowerCase()) {
                            isFilterKeyFound = true;
                            break;
                        }
                    }
                    if (!isFilterKeyFound) {
                        /** @type {?} */
                        let value = this.gridRequest.params ? this.gridRequest.params.get(key) : null;
                        if (value === undefined || value == null) {
                            value = this.filterQuery.get(key);
                        }
                        if (filterQuery.get(key) === null) {
                            filterQuery = filterQuery.set(key, value);
                        }
                    }
                }));
                if (searchCriteria.length > 0) {
                    searchCriteria.forEach((/**
                     * @param {?} filter
                     * @return {?}
                     */
                    filter => {
                        filterQuery = filterQuery.set(filter.field, filter.value);
                    }));
                }
                // this.gridRequest.params = filterQuery;
                this.filterQuery = filterQuery;
                this.page = 1;
                if (this.links.first && this.links.first.href !== null) {
                    this.gridRequest.url = this.links.first.href;
                }
                this.gridUpdateRequestCall(this.gridRequest, filterQuery);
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
                    this.searchComp.removeAll();
                    this.filterQuery = new HttpParams();
                    this.page = 1;
                    if (this.links.first && this.links.first.href !== null) {
                        this.gridRequest.url = this.links.first.href;
                    }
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
            headers = headers.slice(0, 10);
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
         * @param {?} filterQuery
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
            this.watcherSubscription = this.gridService.getData(gridRequest, filterQuery).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                this.gridOptions.rowData = response._embedded[this.node];
                ///this.gridId = response.additionalParams['gridId'];
                this.additionalParams.totalCount = response.total;
                if (response._links !== null && response._links.self !== null &&
                    response._links.self._num !== undefined && response._links.self._num !== null) {
                    this.additionalParams.pageSize = response._links.self._num;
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
         * @return {?}
         */
        (pageRequest) => {
            /** @type {?} */
            let filterQuery = new HttpParams();
            // filterQuery = filterQuery.append('PageNumber', pageNumber);
            // filterQuery = filterQuery.append('start', pageNumber);
            /** @type {?} */
            let queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            /** @type {?} */
            const filterQueryKeys = this.filterQuery ? this.filterQuery.keys() : [];
            queryKeys = [...queryKeys, ...filterQueryKeys];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            (key) => {
                if (((/** @type {?} */ (key)) !== 'start') && ((/** @type {?} */ (key)) !== 'PageNumber')) {
                    /** @type {?} */
                    let value = this.gridRequest.params ? this.gridRequest.params.get(key) : null;
                    if (value === undefined || value == null) {
                        value = this.filterQuery.get(key);
                    }
                    if (filterQuery.get(key) === null) {
                        filterQuery = filterQuery.append(key, value);
                    }
                }
            }));
            this.filterQuery = filterQuery;
            this.gridUpdateRequestCall(pageRequest, filterQuery);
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
        this.gridService.getData(this.gridRequest, this.gridRequest.params).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        (response) => {
            this.commonServiceEvent.gridSelectedRows = Immutable.List([]);
            this.gridOptions.api.setColumnDefs(this.gridOptions.columnDefs);
            this.gridOptions.rowData = response._embedded[this.node];
            //// this.gridId = (response.additionalParams && response.additionalParams['gridId']) ? response.additionalParams['gridId'] : this.gridId;
            this.gridOptions.api.setRowData(this.gridOptions.rowData);
            this.additionalParams.totalCount = response.total;
            if (response._links !== null && response._links.self !== null &&
                response._links.self._num !== undefined && response._links.self._num !== null) {
                this.additionalParams.pageSize = response._links.self._num;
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
            let filterQuery = new HttpParams();
            filterQuery = filterQuery.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
            /** @type {?} */
            let queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            /** @type {?} */
            const filterQueryKeys = this.filterQuery ? this.filterQuery.keys() : [];
            queryKeys = [...queryKeys, ...filterQueryKeys];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            (key) => {
                if (key.indexOf('_sort') < 0) {
                    /** @type {?} */
                    let value = this.gridRequest.params ? this.gridRequest.params.get(key) : null;
                    if (value === undefined || value == null) {
                        value = this.filterQuery.get(key);
                    }
                    if (filterQuery.get(key) === null) {
                        filterQuery = filterQuery.append(key, value);
                    }
                }
            }));
            this.filterQuery = filterQuery;
            this.gridUpdateRequestCall(this.gridRequest, filterQuery);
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
                template: "<div class=\"row mb-4 grid-margin\">\r\n  <div class=\"col-12 mb-4\">\r\n    <div class=\"card\">\r\n      <div class=\"card-body grid-card-body\">\r\n        <div class=\"paginator-container\" #assuregrid>\r\n          <div className=\"test-case\" id=\"fillParent-size\" class=\"outer-div\">\r\n            <dxc-box size=\"fillParent\" margin=\"\" padding=\"\">\r\n              <div [style.width.px]=\"searchBoxWidth\">\r\n                <assureclaims-common-search #searchcomp [widthcontent]=\"searchBoxWidth\" [filterList]=\"gridOptions?.columnDefs\"\r\n                  (resultSet)=\"searchCall($event)\" (searchEvent)=\"searchChange($event)\">\r\n                </assureclaims-common-search>\r\n              </div>\r\n              <div [style.width.px]=\"paginatorWidth\">\r\n                <assureclaims-common-paginator *ngIf=\"allowPaging && displayPanel\"\r\n                  [totalItems]=\"additionalParams.totalCount\" [itemsPerPage]=\"additionalParams.pageSize\"\r\n                  [currentPage]=\"page\" (nextFunction)=\"pagingCall($event,  pagingAction.Next)\"\r\n                  (prevFunction)=\"pagingCall($event, pagingAction.Prev)\"\r\n                  (firstFunction)=\"pagingCall($event,  pagingAction.First)\"\r\n                  (lastFunction)=\"pagingCall($event,  pagingAction.Last)\" [paginationActions]=\"paginationActions\" style=\"display: flex;\r\n      /* width: 40%; */\r\n      margin-top: 7px;\r\n      margin-bottom: 5px;\r\n      margin-right: 0px;\r\n      margin-left: 0; float: right;\">\r\n                </assureclaims-common-paginator>\r\n\r\n              </div>\r\n\r\n              <div [hidden]=\"!displayPanel\" role=\"refresh\" [matTooltip]=\"globalResource.tltrefresh\" class=\"bar-icon\"\r\n                style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px; position: inherit;\">\r\n                <a target=\"_self\" (click)=\"gridActionChange(gridAction.REFRESH)\">\r\n                  <mat-icon class=\"mat-icon material-icons\">refresh</mat-icon>\r\n                </a>\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"setting\" class=\"bar-icon2\"\r\n                [matTooltip]=\"globalResource['uxmdimenu.gridconfig']\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px;position: inherit;\">\r\n                <a target=\"_self\" [matMenuTriggerFor]=\"gridaction\">\r\n                  <mat-icon class=\"mat-icon material-icons\">settings</mat-icon>\r\n                </a>\r\n                <mat-menu #gridaction=\"matMenu\">\r\n                  <ng-container *ngFor=\"let action of gridActionOptions\">\r\n                    <ng-template *ngIf=\"action.triggerFor;then showBlock; else notShowBlock\">\r\n                    </ng-template>\r\n                    <ng-template #showBlock>\r\n                      <dxc-select (valueChange)=\"visibilityChange($event)\" [(value)]=\"visibilitySelected\"\r\n                        multiple=\"true\" size=\"small\" label=\"\" [options]=\"columnVisibiltyOptions\"></dxc-select>\r\n                    </ng-template>\r\n                    <ng-template #notShowBlock>\r\n                      <span mat-menu-item (click)=\"gridActionChange(action.value)\" *ngIf=\"!action.hide\">\r\n                        <mat-icon aria-hidden=\"false\" aria-label=\"action.label\">{{action.iconName}}</mat-icon>\r\n                        <ng-container\r\n                          *ngIf=\"globalResource[action.name] && globalResource[action.name] !== ''; else noresource\">\r\n                          {{globalResource[action.name]}}\r\n                        </ng-container>\r\n                        <ng-template #noresource>\r\n                          {{action.label}}\r\n                        </ng-template>\r\n                      </span>\r\n                    </ng-template>\r\n                  </ng-container>\r\n                </mat-menu>\r\n              </div>\r\n              <div [hidden]=\"displayPanel\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      margin-top: 20px;position: inherit;\">\r\n                <span (click)=\"openPanel()\">\r\n                  <a target=\"_self\">\r\n                    <span class=\"material-icons\">\r\n                      keyboard_backspace\r\n                    </span>\r\n                  </a>\r\n                </span>\r\n              </div>\r\n            </dxc-box>\r\n          </div>\r\n          <ag-grid-angular #agGrid style=\"max-height: calc(100vh - 370px); min-height: 200px; height: 240px;\" id=\"myGrid\"\r\n\t\t  class=\"ag-theme-balham ag-grid\" [gridOptions]=\"gridOptions\"\r\n            (gridReady)=\"onGridReady($event)\" (columnResized)=\"onColumnResized($event)\"\r\n            (filterChanged)=\"onFilterChanged($event)\" (sortChanged)=\"onSortChanged($event)\"\r\n            (filterModified)=\"onFilterModified($event);\" [frameworkComponents]=\"frameworkComponents\"\r\n            [components]=\"components\" (selectionChanged)=\"onSelectionChanged($event)\" [rowSelection]=\"rowSelection\"\r\n            [suppressRowClickSelection]=\"true\" [defaultColDef]=\"defaultColDef\"\r\n            (firstDataRendered)=\"onFirstDataRendered($event)\" [floatingFilter]=\"false\">\r\n          </ag-grid-angular>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalVisibilityOpen\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"gridColumnModalVisibilityClose()\">\r\n  <h3 matSubheader>{{resource?.columndisplaylabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columndisplaysave\">\r\n    <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <dxc-checkbox [(checked)]=\"!column.hide\" [label]=\"column.headerName\" labelPosition=\"after\"\r\n        (checkedChange)=\"columnSelection(column)\">\r\n      </dxc-checkbox>\r\n      <mat-label>{{column.headerName}}</mat-label>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalOpen\" isCloseVisible=\"true\" (onCloseClick)=\"gridColumnModalClose()\">\r\n  <h3 matSubheader>{{resource?.columneditlabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columneditsave\">\r\n    <!-- <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a> -->\r\n    <assureclaims-common-button iconname=\"save\" (onclick)=\"saveState()\"></assureclaims-common-button>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <mat-form-field class=\"example-full-width\">\r\n        <mat-label>{{column.headerName}}</mat-label>\r\n        <input matInput placeholder=\"column.headerName\" [(ngModel)]=\"column.headerName\" (blur)=\"onHeaderChange(column)\">\r\n      </mat-form-field>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n",
                changeDetection: ChangeDetectionStrategy.OnPush,
                styles: [".outer-div{background-color:#fff!important}.box-height{height:50px}.search-box{background-color:#617888!important;margin:2px}.paginator{float:right;position:absolute;right:4%}.bar-icon{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:4%;top:3%}.bar-icon2{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:2%;top:3%}.image-icon{display:block;margin-left:18px}dxc-paginator::ng-deep .paginator-container{display:-webkit-box;display:flex;height:50px;background-color:#d1d9e0!important}dxc-paginator::ng-deep .paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}dxc-paginator::ng-deep .labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:12px}dxc-paginator::ng-deep .mat-flat-button{padding:8px;min-width:calc(100% - 22px);border-radius:4px;width:100%;line-height:14px;font-size:8px;font-weight:500;white-space:normal;letter-spacing:1px}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}.nameSearch{width:100%;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;background:0 0;outline:initial!important;border-radius:15px;line-height:1;border:1px solid #8f8f8f;color:#3a3a3a;height:initial}.card{border:initial;background:#fff;border-radius:.75rem;box-shadow:0 1px 15px rgba(0,0,0,.04),0 1px 6px rgba(0,0,0,.04)}.buttonHover{background-color:rgba(60,64,67,.08);border-radius:50%;padding:8px;outline:0}.numbers{background-color:rgba(60,64,67,.08);border-radius:4px;height:36px;min-width:80px;outline:0}.grid-card-body{padding:0!important}.grid-margin{margin:0!important}"]
            }] }
];
/** @nocollapse */
GridComponent.ctorParameters = () => [
    { type: GridService },
    { type: Helper },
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9ncmlkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUMvRCxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDM0QsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGNBQWMsQ0FBQztBQUM1QyxPQUFPLEVBQ0wsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUM5Qyx1QkFBdUIsRUFBRSxpQkFBaUIsRUFDMUMsU0FBUyxFQUFFLFVBQVUsRUFDdEIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxLQUFLLFNBQVMsTUFBTSxXQUFXLENBQUM7QUFFdkMsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLFlBQVksQ0FBQztBQUNwQyxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sa0NBQWtDLENBQUM7QUFDL0QsT0FBTyxFQUNVLFNBQVMsRUFDYixnQkFBZ0IsRUFDNUIsTUFBTSw4QkFBOEIsQ0FBQztBQUN0QyxPQUFPLEVBQVksT0FBTyxFQUFnQyxNQUFNLDBDQUEwQyxDQUFDO0FBQzNHLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUVuRCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFFbEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBQ25FLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLE1BQU0sb0JBQW9CLENBQUM7QUFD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QUFDLE9BQU87Ozs7UUFBQyxDQUFDLE1BQU0sRUFBRSxFQUFFO1lBQ2xELEdBQUcsSUFBSSxNQUFNLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsRUFBRSxDQUFDO1FBQzVFLENBQUMsRUFBQyxDQUFDO1FBQ0gsT0FBTyxHQUFHLENBQUM7S0FDWjtTQUFNO1FBQ0wsT0FBTyxNQUFNLENBQUMsS0FBSyxDQUFDO0tBQ3JCO0FBQ0gsQ0FBQzs7Ozs7QUFFRCxTQUFTLGFBQWEsQ0FBQyxNQUFNOztVQUNyQixnQkFBZ0IsR0FBRyxNQUFNLENBQUMsU0FBUyxDQUFDLHNCQUFzQixFQUFFOztVQUM1RCxpQkFBaUIsR0FBRyxnQkFBZ0IsQ0FBQyxDQUFDLENBQUMsS0FBSyxNQUFNLENBQUMsTUFBTTtJQUMvRCxPQUFPLGlCQUFpQixDQUFDO0FBQzNCLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTZWFyY2hDb21wb25lbnQgfSBmcm9tICcuLy4uL3NlYXJjaC9zZWFyY2guY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IFJlc2l6ZVNlcnZpY2UgfSBmcm9tICcuLy4uL3NpemUtZGV0ZWN0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IFBhZ2luZ0FjdGlvbiB9IGZyb20gJy4vZ3JpZGFjdGlvbic7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlcixcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSwgQ2hhbmdlRGV0ZWN0b3JSZWYsIE9uQ2hhbmdlcywgRG9DaGVjayxcclxuICBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYsIEFmdGVyVmlld0luaXQsIE9uRGVzdHJveVxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgKiBhcyBJbW11dGFibGUgZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgU3Vic2NyaXB0aW9uIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IHNhdmVBcyB9IGZyb20gJ2ZpbGUtc2F2ZXInO1xyXG5pbXBvcnQgeyBHcmlkU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2dyaWQvZ3JpZC5zZXJ2aWNlJztcclxuaW1wb3J0IHtcclxuICBJRXZlbnRSZXF1ZXN0LCBFdmVudFR5cGUsIElFdmVudFJlc3BvbnNlLFxyXG4gIElSZXNvdXJjZSwgUm93U2VsZWN0aW9uVHlwZVxyXG59IGZyb20gJy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCwgSVJlc3BvbnNlLCBJQWRkaXRpb25hbFBhcmFtcyB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDZWxscmVuZGVyQ29tcG9uZW50IH0gZnJvbSAnLi9jZWxscmVuZGVyL2NlbGxyZW5kZXIuY29tcG9uZW50JztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEdyaWRPcHRpb25zLCBDb2xEZWYsIE1vZHVsZSB9IGZyb20gJ2FnLWdyaWQtY29tbXVuaXR5JztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSUZpbHRlciB9IGZyb20gJy4uL3NlYXJjaC9zZWFyY2guY29tcG9uZW50JztcclxuaW1wb3J0IHsgRUFjdGlvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBncmlkYWN0aW9uLCBBY3Rpb24gfSBmcm9tICcuLi9ncmlkL2dyaWRhY3Rpb24nO1xyXG5pbXBvcnQgcGRmTWFrZSBmcm9tICdwZGZtYWtlL2J1aWxkL3BkZm1ha2UnO1xyXG5pbXBvcnQgcGRmRm9udHMgZnJvbSAncGRmbWFrZS9idWlsZC92ZnNfZm9udHMnO1xyXG5wZGZNYWtlLnZmcyA9IHBkZkZvbnRzLnBkZk1ha2UudmZzO1xyXG5pbXBvcnQgKiBhcyBYTFNYIGZyb20gJ3hsc3gnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IGRlbGF5LCBmaWx0ZXIgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tZ3JpZCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2dyaWQuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2dyaWQuY29tcG9uZW50LnNjc3MnXSxcclxuICBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5Lk9uUHVzaFxyXG59KVxyXG5leHBvcnQgY2xhc3MgR3JpZENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50cyBBZnRlclZpZXdJbml0LCBPbkRlc3Ryb3kge1xyXG4gIEBWaWV3Q2hpbGQoJ2Fzc3VyZWdyaWQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZmllbGQ6IEVsZW1lbnRSZWY7XHJcbiAgQFZpZXdDaGlsZCgnc2VhcmNoY29tcCcsIHsgc3RhdGljOiBmYWxzZSB9KSBzZWFyY2hDb21wOiBTZWFyY2hDb21wb25lbnQ7XHJcblxyXG4gIGdyaWRBcGk7XHJcbiAgZ3JpZENvbHVtbkFwaTtcclxuICBwYWdlID0gMTtcclxuICBmcmFtZXdvcmtDb21wb25lbnRzID0geyBjZWxsUmVuZGVyZXI6IENlbGxyZW5kZXJDb21wb25lbnQgfTtcclxuICBjb21wb25lbnRzID0geyBzaW1wbGVDZWxsUmVuZGVyZXI6IFNpbXBsZUNlbGxSZW5kZXJlciB9O1xyXG4gIHNob3dtZW51ID0gZmFsc2U7XHJcbiAgdG9nZ2xlID0gSW1tdXRhYmxlLk1hcCh7fSk7XHJcbiAgZ3JpZE9wdGlvbnM6IEdyaWRPcHRpb25zO1xyXG4gIHByaXZhdGUgd2F0Y2hlclN1YnNjcmlwdGlvbjtcclxuICBncmlkRXZlbnRTdWJzY3JpcHRpb246IFN1YnNjcmlwdGlvbjtcclxuICBhZGRpdGlvbmFsUGFyYW1zOiBJQWRkaXRpb25hbFBhcmFtcyA9IHsgZ3JpZElkOiAnJywgdG90YWxDb3VudDogLTEsIHBhZ2VTaXplOiAwIH07XHJcbiAgY2hlY2tlZCA9IHRydWU7XHJcbiAgcGFnaW5hdGlvbkFjdGlvbnM6IEFycmF5PHN0cmluZz4gPSBbJ3ByZXYnLCAnbmV4dCcsICdmaXJzdCcsICdsYXN0J107XHJcbiAgdmlzaWJpbGl0eVNlbGVjdGVkID0gW107XHJcbiAgYWN0aW9uU2VsZWN0ZWQgPSAnJztcclxuICBjb2x1bW5WaXNpYmlsdHlPcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH1bXTtcclxuICBncmlkQWN0aW9uT3B0aW9ucyA9IGdyaWRhY3Rpb247XHJcbiAgZ3JpZENvbHVtbk1vZGFsT3BlbiA9IGZhbHNlO1xyXG4gIGdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuID0gZmFsc2U7XHJcbiAgZ3JpZEFjdGlvbiA9IEFjdGlvbjtcclxuICBwZGZNYWtlID0gcGRmTWFrZTtcclxuICByZXNvdXJjZTogSVJlc291cmNlO1xyXG4gIHNlYXJjaEJveFdpZHRoID0gMDtcclxuICBwYWdpbmF0b3JXaWR0aCA9IDM1MDtcclxuICBkZWZhdWx0Q29sRGVmO1xyXG4gIGRpc3BsYXlQYW5lbCA9IHRydWU7XHJcbiAgbGlua3M6IGFueTtcclxuICBmaWx0ZXJRdWVyeTogSHR0cFBhcmFtcztcclxuICBoaWRlR3JpZFNlY3Rpb24gPSBmYWxzZTtcclxuICBwYWdpbmdBY3Rpb24gPSBQYWdpbmdBY3Rpb247XHJcbiAgc2VhcmNoQ3JpdGVyaWE6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgZ2xvYmFsUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1pbnB1dC1yZW5hbWVcclxuICBASW5wdXQoJ2dyaWRpZCcpIGdyaWRJZDogc3RyaW5nO1xyXG4gIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8taW5wdXQtcmVuYW1lXHJcbiAgQElucHV0KCdncmlkcmVxdWVzdCcpIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlJykgcmVzcG91cmNlQVBJOiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2dyaWRzdGF0ZXJlcXVlc3QnKSBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3BhZ2luZycpIGFsbG93UGFnaW5nID0gZmFsc2U7XHJcbiAgQElucHV0KCdzZXJ2ZXJzaWRlZmlsdGVyJykgYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyID0gZmFsc2U7XHJcbiAgQElucHV0KCdjbGllbnRzaWRlZmlsdGVyJykgYWxsb3dDbGVpbnRTaWRlRmlsdGVyID0gZmFsc2U7XHJcbiAgQElucHV0KCdzZXJ2ZXJzaWRlc29ydCcpIGFsbG93U2VydmVyU2lkZVNvcnQgPSBmYWxzZTtcclxuICBASW5wdXQoJ2NsaWVudHNpZGVzb3J0JykgYWxsb3dDbGllbnRTaWRlU29ydCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnYWxsb3dyb3dzZWxlY3Rpb24nKSBhbGxvd1Jvd1NlbGVjdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgncm93c2VsZWN0aW9uJykgcm93U2VsZWN0aW9uID0gUm93U2VsZWN0aW9uVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCd3aWR0aCcpIHdpZHRoID0gMDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWwgPSAnJztcclxuICBASW5wdXQoJ3NoYXJlZHBhcmFtZXRlcicpIHNoYXJlZFBhcmFtZXRlciA9ICcnO1xyXG4gIEBJbnB1dCgpIG5vZGUgPSAnJztcclxuICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLW91dHB1dC1yZW5hbWVcclxuICBAT3V0cHV0KCdncmlkRXZlbnQnKSBncmlkRXZlbnQ6IEV2ZW50RW1pdHRlcjxJRXZlbnRSZXNwb25zZT4gPSBuZXcgRXZlbnRFbWl0dGVyPElFdmVudFJlc3BvbnNlPigpO1xyXG4gIGlucHV0VmFsdWUgPSAnJztcclxuXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGdyaWRTZXJ2aWNlOiBHcmlkU2VydmljZSxcclxuICAgIHByaXZhdGUgY29tbW9uU2VydmljZUV2ZW50OiBIZWxwZXIsXHJcbiAgICBwcml2YXRlIHJlc2l6ZVNlcnZpY2U6IFJlc2l6ZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgY2hhbmdlRGV0ZWNvclJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgdGhpcy5yZXNpemVTZXJ2aWNlLm9uUmVzaXplJFxyXG4gICAgICAucGlwZShkZWxheSgwKSlcclxuICAgICAgLnN1YnNjcmliZSh4ID0+IHtcclxuICAgICAgICBpZiAoeCA+IDIpIHtcclxuICAgICAgICAgIHRoaXMuaGlkZUdyaWRTZWN0aW9uID0gZmFsc2U7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuaGlkZUdyaWRTZWN0aW9uID0gdHJ1ZTtcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucyA9IHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmxvYWRHcmlkT3B0aW9ucyh0aGlzKTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0U3RhdGUodGhpcy5ncmlkU3RhdGVSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyA9IEpTT04ucGFyc2UocmVzcG9uc2UpLmNvbHVtbnM7XHJcbiAgICAgIHRoaXMuY29sdW1uVmlzaWJpbHR5T3B0aW9ucyA9XHJcbiAgICAgICAgdGhpcy5wcm9jZXNzQ29sdW1uVmlzaWJpbHR5U3RhdGUodGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzKTtcclxuICAgICAgaWYgKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YS5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Q29sdW1uRGVmcyh0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuXHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLmdldFJlc291cmNlKHRoaXMucmVzcG91cmNlQVBJKS5zdWJzY3JpYmUoKHJlc291cmNlOiBJUmVzb3VyY2UpID0+IHtcclxuICAgICAgdGhpcy5yZXNvdXJjZSA9IHJlc291cmNlO1xyXG4gICAgfSk7XHJcblxyXG4gICAgaWYgKHRoaXMuYWxsb3dSb3dTZWxlY3Rpb24pIHtcclxuICAgICAgdGhpcy5kZWZhdWx0Q29sRGVmID0ge1xyXG4gICAgICAgIGhlYWRlckNoZWNrYm94U2VsZWN0aW9uOiBpc0ZpcnN0Q29sdW1uLFxyXG4gICAgICAgIGNoZWNrYm94U2VsZWN0aW9uOiBpc0ZpcnN0Q29sdW1uLFxyXG4gICAgICB9O1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuZ3JpZEV2ZW50U3Vic2NyaXB0aW9uID0gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZEV2ZW50XHJcbiAgICAgIC5zdWJzY3JpYmUoKGdyaWRSZXF1ZXN0RXZlbnQ6IElFdmVudFJlcXVlc3QpID0+IHtcclxuICAgICAgICBzd2l0Y2ggKGdyaWRSZXF1ZXN0RXZlbnQuZXZlbnR0eXBlKSB7XHJcbiAgICAgICAgICBjYXNlIEV2ZW50VHlwZS5SRUxPQUQ6XHJcbiAgICAgICAgICAgIHRoaXMuZ3JpZFJlcXVlc3RDYWxsKGdyaWRSZXF1ZXN0RXZlbnQuZ3JpZENvbmZpZ3VyYXRpb24sIGdyaWRSZXF1ZXN0RXZlbnQuZ3JpZENvbmZpZ3VyYXRpb24ucGFyYW1zKTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLmZpbHRlclF1ZXJ5ID0gbnVsbDtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSBudWxsO1xyXG4gIH1cclxuICBvblNjcm9sbCgpIHtcclxuICAgIGNvbnNvbGUubG9nKCdzY3JvbGxlZCEhJyk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgY29uc29sZS5sb2codGhpcy5maWVsZCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcygpOiB2b2lkIHtcclxuICAgIC8vdGhpcy5ncmlkaWQgPSAnJztcclxuICB9XHJcbiAgc2VhcmNoQ2hhbmdlID0gKGFjdGlvbikgPT4ge1xyXG4gICAgc3dpdGNoIChhY3Rpb24pIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLkZPQ1VTOlxyXG4gICAgICAgIHRoaXMuY2FsY1N0eWxlKGZhbHNlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9wZW5QYW5lbCA9ICgpID0+IHtcclxuICAgIHRoaXMuY2FsY1N0eWxlKHRydWUpO1xyXG4gIH1cclxuXHJcbiAgb25HcmlkUmVhZHkocGFyYW1zKSB7XHJcbiAgICB0aGlzLmdyaWRBcGkgPSBwYXJhbXMuYXBpO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpID0gcGFyYW1zLmNvbHVtbkFwaTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0RGF0YSh0aGlzLmdyaWRSZXF1ZXN0LCB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRDb2x1bW5EZWZzKHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyk7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdO1xyXG4gICAgICAvLy8vIHRoaXMuZ3JpZElkID0gKHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXMgJiYgcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtc1snZ3JpZElkJ10pID8gcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtc1snZ3JpZElkJ10gOiB0aGlzLmdyaWRJZDtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Um93RGF0YSh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEpO1xyXG4gICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMudG90YWxDb3VudCA9IHJlc3BvbnNlLnRvdGFsO1xyXG4gICAgICBpZiAocmVzcG9uc2UuX2xpbmtzICE9PSBudWxsICYmIHJlc3BvbnNlLl9saW5rcy5zZWxmICE9PSBudWxsICYmXHJcbiAgICAgICAgcmVzcG9uc2UuX2xpbmtzLnNlbGYuX251bSAhPT0gdW5kZWZpbmVkICYmIHJlc3BvbnNlLl9saW5rcy5zZWxmLl9udW0gIT09IG51bGwpIHtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMucGFnZVNpemUgPSByZXNwb25zZS5fbGlua3Muc2VsZi5fbnVtO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLmNvdW50O1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMubGlua3MgPSByZXNwb25zZS5fbGlua3M7XHJcbiAgICAgIC8vLy8gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZEFkZGl0b25hbFBhcmFtcyh0aGlzLmdyaWRJZCwgcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcyk7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgICAgaWYgKHRoaXMuc2hhcmVkUGFyYW1ldGVyICYmIHJlc3BvbnNlW3RoaXMuc2hhcmVkUGFyYW1ldGVyXSkge1xyXG4gICAgICAgIHRoaXMubGFiZWwgPSAocmVzcG9uc2VbdGhpcy5zaGFyZWRQYXJhbWV0ZXJdLmxhYmVsKSA/XHJcbiAgICAgICAgICByZXNwb25zZVt0aGlzLnNoYXJlZFBhcmFtZXRlcl0ubGFiZWwgOiB0aGlzLmxhYmVsO1xyXG4gICAgICB9XHJcbiAgICAgIGlmIChwYXJhbXMuYXBpICYmIHBhcmFtcy5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCkge1xyXG4gICAgICAgIHBhcmFtcy5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCgpO1xyXG4gICAgICB9XHJcbiAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgIHBhcmFtcy5hcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICAgIH0sIDUwMCk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG5cclxuICBjb2x1bW5TZWxlY3Rpb24oY29sdW1uOiBhbnkpIHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5WaXNpYmxlKGNvbHVtbi5maWVsZCwgY29sdW1uLmhpZGUpO1xyXG4gICAgY29sdW1uLmhpZGUgPSAhY29sdW1uLmhpZGU7XHJcbiAgfVxyXG5cclxuICBzYXZlU3RhdGUgPSAoKSA9PiB7XHJcbiAgICBjb25zdCBjb2x1bW5TdGF0ZSA9IHRoaXMuZ3JpZENvbHVtbkFwaS5nZXRDb2x1bW5TdGF0ZSgpO1xyXG4gICAgY29uc3Qgc29ydFN0YXRlID0gdGhpcy5ncmlkQXBpLmdldFNvcnRNb2RlbCgpO1xyXG4gICAgY29uc3Qgb3JpZ2luYWxDb2x1bW5TdGF0ZSA9IHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcztcclxuXHJcbiAgICBsZXQgY29sRGVmID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgY29sRGVmID0gYnVpbGRDb2x1bW5TdGF0ZShvcmlnaW5hbENvbHVtblN0YXRlLCBjb2x1bW5TdGF0ZSwgc29ydFN0YXRlKTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2Uuc2F2ZVN0YXRlKGNvbERlZi50b0FycmF5KCksIHRoaXMuZ3JpZElkKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGNvbnNvbGUubG9nKHJlc3BvbnNlKTtcclxuICAgIH0pO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblN0YXRlKGNvbERlZik7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuID0gZmFsc2U7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW4gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIG9uRmlyc3REYXRhUmVuZGVyZWQocGFyYW1zKSB7XHJcbiAgICBpZiAocGFyYW1zLmFwaSAmJiBwYXJhbXMuYXBpLnNpemVDb2x1bW5zVG9GaXQpIHtcclxuICAgICAgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KCk7XHJcbiAgICB9XHJcbiAgfVxyXG4gIG9uU2VsZWN0aW9uQ2hhbmdlZChldmVudCkge1xyXG4gICAgY29uc3Qgcm93ID0gZXZlbnQuYXBpLmdldFNlbGVjdGVkTm9kZXMoKTtcclxuICAgIHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRTZWxlY3RlZFJvdyhyb3cpO1xyXG4gICAgY29uc3QgYXJnID0ge1xyXG4gICAgICBldmVudHR5cGU6IEV2ZW50VHlwZS5TRUxFQ1RJT05cclxuICAgIH07XHJcbiAgICB0aGlzLmdyaWRFdmVudC5lbWl0KGFyZyk7XHJcbiAgfVxyXG5cclxuICByZXN0b3Jlc3RhdGUgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLnJlc3RvcmVTdGF0ZSh0aGlzLmdyaWRJZCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICBjb25zdCBncmlkQ29udGV4dE1lbnUgPSBJbW11dGFibGUuTWFwKEpTT04ucGFyc2UocmVzcG9uc2UpKTtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzID0gSlNPTi5wYXJzZShyZXNwb25zZSkuY29sdW1ucztcclxuICAgICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblN0YXRlKEpTT04ucGFyc2UocmVzcG9uc2UpLmNvbHVtbnMpO1xyXG4gICAgICB0aGlzLmNoYW5nZURldGVjb3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIHBpblNlbGVjdGlvbihjb2x1bW46IGFueSwga2V5KSB7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uUGlubmVkKGNvbHVtbi5maWVsZCwga2V5KTtcclxuICAgIGNvbHVtbi5waW5uZWQgPSBrZXk7XHJcbiAgfVxyXG5cclxuICBvbkhlYWRlckNoYW5nZSA9IChjb2x1bW46IGFueSkgPT4ge1xyXG4gICAgY29uc3QgY29sID0gdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5BcGkuZ2V0Q29sdW1uKGNvbHVtbi5jb2xJZCk7XHJcblxyXG4gICAgLy8gb2J0YWluIHRoZSBjb2x1bW4gZGVmaW5pdGlvbiBmcm9tIHRoZSBjb2x1bW5cclxuICAgIGNvbnN0IGNvbERlZiA9IGNvbC5nZXRDb2xEZWYoKTtcclxuXHJcbiAgICAvLyB1cGRhdGUgdGhlIGhlYWRlciBuYW1lXHJcbiAgICBjb2xEZWYuaGVhZGVyTmFtZSA9IGNvbHVtbi5oZWFkZXJOYW1lO1xyXG5cclxuICAgIC8vIHRoZSBjb2x1bW4gaXMgbm93IHVwZGF0ZWQuIHRvIHJlZmxlY3QgdGhlIGhlYWRlciBjaGFuZ2UsIGdldCB0aGUgZ3JpZCByZWZyZXNoIHRoZSBoZWFkZXJcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnJlZnJlc2hIZWFkZXIoKTtcclxuICB9XHJcblxyXG4gIG9uRmlsdGVyQ2hhbmdlZChwYXJtcykge1xyXG4gICAgaWYgKCF0aGlzLmFsbG93U2VydmVyU2lkZUZpbHRlcikge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcbiAgICBjb25zdCBmaWx0ZXJNYW5hZ2VyID0gcGFybXMuYXBpLmZpbHRlck1hbmFnZXIuYWxsRmlsdGVycztcclxuICAgIGNvbnN0IGNvbHVtbnM6IEFycmF5PHN0cmluZz4gPSBPYmplY3Qua2V5cyhmaWx0ZXJNYW5hZ2VyKTtcclxuICAgIGxldCBmaWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBpZiAoY29sdW1ucy5sZW5ndGggPiAwKSB7XHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBjb25zdCBxdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG4gICAgICBxdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgICAgbGV0IHZhbHVlID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5nZXQoa2V5KSA6IG51bGw7XHJcbiAgICAgICAgaWYgKHZhbHVlID09PSB1bmRlZmluZWQgfHwgdmFsdWUgPT0gbnVsbCkge1xyXG4gICAgICAgICAgdmFsdWUgPSB0aGlzLmZpbHRlclF1ZXJ5LmdldChrZXkpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChrZXksIHZhbHVlKTtcclxuICAgICAgfSk7XHJcblxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IGNvbHVtbnMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjb25zdCBmaWx0ZXJWYWwgPSBmaWx0ZXJNYW5hZ2VyW2NvbHVtbnNbaV1dLmZpbHRlclByb21pc2UucmVzb2x1dGlvbi5nZXRNb2RlbCgpO1xyXG4gICAgICAgIGlmIChmaWx0ZXJWYWwgJiYgZmlsdGVyVmFsLmZpbHRlciAmJiBmaWx0ZXJWYWwuZmlsdGVyICE9PSAnJykge1xyXG4gICAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoY29sdW1uc1tpXSwgZmlsdGVyVmFsLmZpbHRlcik7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsKHRoaXMuZ3JpZFJlcXVlc3QsIHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9uRmlsdGVyTW9kaWZpZWQocGFybXMpIHtcclxuICB9XHJcblxyXG4gIG9uQ29sdW1uUmVzaXplZChldmVudCkge1xyXG4gICAgaWYgKGV2ZW50LmZpbmlzaGVkKSB7XHJcbiAgICAgIHRoaXMuZ3JpZEFwaS5yZXNldFJvd0hlaWdodHMoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9uU29ydENoYW5nZWQocGFybXMpIHtcclxuICAgIGlmICghdGhpcy5hbGxvd1NlcnZlclNpZGVTb3J0KSB7XHJcbiAgICAgIHJldHVybjtcclxuICAgIH1cclxuICAgIGNvbnN0IHNvcnRpbk1hbmFnZXIgPSBwYXJtcy5hcGkuZ2V0U29ydE1vZGVsKCk7XHJcbiAgICBpZiAoc29ydGluTWFuYWdlci5sZW5ndGggPiAwKSB7XHJcbiAgICAgIGxldCBmaWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKCdfc29ydCcsIChzb3J0aW5NYW5hZ2VyWzBdLnNvcnQgPT09ICdkZXNjJyA/ICctJyA6ICcnKSArIHNvcnRpbk1hbmFnZXJbMF0uY29sSWQpO1xyXG4gICAgICBsZXQgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgICAgY29uc3QgZmlsdGVyUXVlcnlLZXlzID0gdGhpcy5maWx0ZXJRdWVyeSA/IHRoaXMuZmlsdGVyUXVlcnkua2V5cygpIDogW107XHJcbiAgICAgIHF1ZXJ5S2V5cyA9IFsuLi5xdWVyeUtleXMsIC4uLmZpbHRlclF1ZXJ5S2V5c107XHJcbiAgICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgICBpZiAoa2V5LmluZGV4T2YoJ19zb3J0JykgPCAwKSB7XHJcbiAgICAgICAgICBsZXQgdmFsdWUgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpIDogbnVsbDtcclxuICAgICAgICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHZhbHVlID09IG51bGwpIHtcclxuICAgICAgICAgICAgdmFsdWUgPSB0aGlzLmZpbHRlclF1ZXJ5LmdldChrZXkpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKGZpbHRlclF1ZXJ5LmdldChrZXkpID09PSBudWxsKSB7XHJcbiAgICAgICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKGtleSwgdmFsdWUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeTtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgZmlsdGVyUXVlcnkpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcGFnaW5nQ2FsbCA9IChwYWdlTnVtYmVyOiBudW1iZXIsIGFjdGlvbjogUGFnaW5nQWN0aW9uKSA9PiB7XHJcbiAgICBsZXQgcmVjb3JkRmV0Y2hMaW5rOiBJUmVxdWVzdCA9IHtcclxuICAgICAgdXJsOiAnJyxcclxuICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxuICAgIH1cclxuICAgIHN3aXRjaCAoYWN0aW9uKSB7XHJcbiAgICAgIGNhc2UgdGhpcy5wYWdpbmdBY3Rpb24uRmlyc3Q6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MuZmlyc3QuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5OZXh0OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLm5leHQuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5QcmV2OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLnByZXYuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5MYXN0OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLmxhc3QuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuXHJcbiAgICBpZiAocmVjb3JkRmV0Y2hMaW5rLnVybCA9PT0gbnVsbCkge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcbiAgICB0aGlzLnBhZ2UgPSBwYWdlTnVtYmVyO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IHJlY29yZEZldGNoTGluaztcclxuICAgIHRoaXMubmV4dFJlY29yZCh0aGlzLmdyaWRSZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIHNlYXJjaENhbGwgPSAoc2VhcmNoQ3JpdGVyaWE6IEFycmF5PElGaWx0ZXI+KSA9PiB7XHJcbiAgICBpZiAodGhpcy5hbGxvd0NsZWludFNpZGVGaWx0ZXIpIHtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0RmlsdGVyTW9kZWwobnVsbCk7XHJcbiAgICAgIHNlYXJjaENyaXRlcmlhLmZvckVhY2goKGNvbDogSUZpbHRlcikgPT4ge1xyXG4gICAgICAgIGNvbnN0IGZpbHRlckluc3RhbmNlID0gdGhpcy5ncmlkQXBpLmdldEZpbHRlckluc3RhbmNlKGNvbC5maWVsZCk7XHJcbiAgICAgICAgc3dpdGNoIChjb2wudHlwZSkge1xyXG4gICAgICAgICAgY2FzZSAnc3RyaW5nJzpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnY29uc3RhaW5zJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAnbnVtYmVyJzpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnZXF1YWxzJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnY29uc3RhaW5zJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgICBmaWx0ZXJJbnN0YW5jZS5hcHBseU1vZGVsKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmdyaWRBcGkub25GaWx0ZXJDaGFuZ2VkKCk7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMuYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyKSB7XHJcbiAgICAgIGxldCBmaWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgIGxldCBxdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG4gICAgICBjb25zdCBmaWx0ZXJRdWVyeUtleXMgPSB0aGlzLmZpbHRlclF1ZXJ5ID8gdGhpcy5maWx0ZXJRdWVyeS5rZXlzKCkgOiBbXTtcclxuICAgICAgcXVlcnlLZXlzID0gWy4uLnF1ZXJ5S2V5cywgLi4uZmlsdGVyUXVlcnlLZXlzXTtcclxuICAgICAgcXVlcnlLZXlzLmZvckVhY2goKGtleSkgPT4ge1xyXG4gICAgICAgIGxldCBpc0ZpbHRlcktleUZvdW5kID0gZmFsc2U7XHJcbiAgICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLnNlYXJjaENyaXRlcmlhLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgICBpZiAodGhpcy5zZWFyY2hDcml0ZXJpYVtpXS5maWVsZC50b0xvd2VyQ2FzZSgpID09PSBrZXkudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgICBpc0ZpbHRlcktleUZvdW5kID0gdHJ1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmICghaXNGaWx0ZXJLZXlGb3VuZCkge1xyXG4gICAgICAgICAgbGV0IHZhbHVlID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5nZXQoa2V5KSA6IG51bGw7XHJcbiAgICAgICAgICBpZiAodmFsdWUgPT09IHVuZGVmaW5lZCB8fCB2YWx1ZSA9PSBudWxsKSB7XHJcbiAgICAgICAgICAgIHZhbHVlID0gdGhpcy5maWx0ZXJRdWVyeS5nZXQoa2V5KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChmaWx0ZXJRdWVyeS5nZXQoa2V5KSA9PT0gbnVsbCkge1xyXG4gICAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LnNldChrZXksIHZhbHVlKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICBpZiAoc2VhcmNoQ3JpdGVyaWEubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIHNlYXJjaENyaXRlcmlhLmZvckVhY2goZmlsdGVyID0+IHtcclxuICAgICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuc2V0KGZpbHRlci5maWVsZCwgZmlsdGVyLnZhbHVlKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgICAvLyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA9IGZpbHRlclF1ZXJ5O1xyXG4gICAgICB0aGlzLmZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnk7XHJcbiAgICAgIHRoaXMucGFnZSA9IDE7XHJcbiAgICAgIGlmICh0aGlzLmxpbmtzLmZpcnN0ICYmIHRoaXMubGlua3MuZmlyc3QuaHJlZiAhPT0gbnVsbCkge1xyXG4gICAgICAgIHRoaXMuZ3JpZFJlcXVlc3QudXJsID0gdGhpcy5saW5rcy5maXJzdC5ocmVmO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsKHRoaXMuZ3JpZFJlcXVlc3QsIGZpbHRlclF1ZXJ5KTtcclxuICAgICAgdGhpcy5zZWFyY2hDcml0ZXJpYSA9IFsuLi5zZWFyY2hDcml0ZXJpYV07XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuXHJcbiAgdmlzaWJpbGl0eUNoYW5nZSA9IChmaWVsZHM6IEFycmF5PHN0cmluZz4pID0+IHtcclxuICAgIHRoaXMuY29sdW1uVmlzaWJpbHR5T3B0aW9ucy5mb3JFYWNoKChmaWVsZCkgPT4ge1xyXG4gICAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uVmlzaWJsZShmaWVsZC52YWx1ZSwgIShmaWVsZHMuaW5kZXhPZihmaWVsZC52YWx1ZSkgPCAwKSk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIGdyaWRBY3Rpb25DaGFuZ2UgPSAoYWN0aW9uKSA9PiB7XHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHJhZGl4XHJcbiAgICBzd2l0Y2ggKHBhcnNlSW50KGFjdGlvbikpIHtcclxuICAgICAgY2FzZSBBY3Rpb24uU0FWRTpcclxuICAgICAgICB0aGlzLnNhdmVTdGF0ZSgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5SRUZSRVNIOlxyXG4gICAgICAgIHRoaXMuZ3JpZEFwaS5zZXRTb3J0TW9kZWwobnVsbCk7XHJcbiAgICAgICAgdGhpcy5zZWFyY2hDb21wLnJlbW92ZUFsbCgpO1xyXG4gICAgICAgIHRoaXMuZmlsdGVyUXVlcnkgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgICAgIHRoaXMucGFnZSA9IDE7XHJcbiAgICAgICAgaWYgKHRoaXMubGlua3MuZmlyc3QgJiYgdGhpcy5saW5rcy5maXJzdC5ocmVmICE9PSBudWxsKSB7XHJcbiAgICAgICAgICB0aGlzLmdyaWRSZXF1ZXN0LnVybCA9IHRoaXMubGlua3MuZmlyc3QuaHJlZjtcclxuICAgICAgICB9XHJcbiAgICAgICAgdGhpcy5ncmlkUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgdGhpcy5maWx0ZXJRdWVyeSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLkVYQ0VMOlxyXG4gICAgICAgIC8vIGNvbnN0IHBhcmFtcyA9IHsgcHJvY2Vzc0NlbGxDYWxsYmFjazogZXhwb3J0VG9Db2x1bW4gfTtcclxuICAgICAgICAvLyB0aGlzLmdyaWRBcGkuZXhwb3J0RGF0YUFzQ3N2KHBhcmFtcyk7XHJcbiAgICAgICAgdGhpcy5leHBvcnRYTFNYKCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlBERjpcclxuICAgICAgICAvLy8vdGhpcy5nZW5lcmF0ZVBkZigpO1xyXG4gICAgICAgIHRoaXMucGRmRXhwb3J0KCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlJFU1RPUkU6XHJcbiAgICAgICAgdGhpcy5yZXN0b3Jlc3RhdGUoKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uRURJVDpcclxuICAgICAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW4gPSB0cnVlO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5WSVNJQklMVFk6XHJcbiAgICAgICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbiA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmFjdGlvblNlbGVjdGVkID0gJyc7XHJcbiAgfVxyXG5cclxuICBwcm9jZXNzQ29sdW1uVmlzaWJpbHR5U3RhdGUoY29sRGVmOiBBcnJheTxDb2xEZWY+KSB7XHJcbiAgICBjb25zdCBvcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH1bXSA9IFtdO1xyXG4gICAgY29sRGVmLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICBjb25zdCBvcHRpb246IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfSA9IHsgdmFsdWU6ICcnIH07XHJcbiAgICAgIG9wdGlvbi52YWx1ZSA9IGNvbC5maWVsZCxcclxuICAgICAgICBvcHRpb24ubGFiZWwgPSBjb2wuaGVhZGVyTmFtZTtcclxuICAgICAgaWYgKCFjb2wuaGlkZSkge1xyXG4gICAgICAgIHRoaXMudmlzaWJpbGl0eVNlbGVjdGVkLnB1c2goY29sLmZpZWxkKTtcclxuICAgICAgfVxyXG4gICAgICBvcHRpb25zLnB1c2gob3B0aW9uKTtcclxuICAgIH1cclxuICAgICk7XHJcbiAgICByZXR1cm4gb3B0aW9ucztcclxuICB9XHJcblxyXG5cclxuICBleHBvcnRYTFNYID0gKCkgPT4ge1xyXG4gICAgY29uc3QgZGF0YSA9IFtcclxuICAgICAgW10gLy8gaGVhZGVyIHJvd1xyXG4gICAgXTtcclxuICAgIGNvbnN0IHJvd3MgPSB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGE7XHJcbiAgICBjb25zdCBzaGVldCA9IHt9O1xyXG4gICAgbGV0IGogPSAwO1xyXG4gICAgY29uc3QgY29sdW1ucyA9IHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcztcclxuICAgIGNvbnN0IGxlZnRDb2wgPSBbXTtcclxuICAgIGNvbnN0IG1pZENvbCA9IFtdO1xyXG4gICAgY29uc3QgcmlnaHRDb2wgPSBbXTtcclxuICAgIGNvbHVtbnMuZm9yRWFjaCgoY29sOiBhbnkpID0+IHtcclxuICAgICAgaWYgKChjb2wuaGVhZGVyTmFtZSkgJiYgKGNvbC5oZWFkZXJOYW1lICE9PSAnJykpIHtcclxuICAgICAgICBpZiAoY29sLnBpbm5lZExlZnQgJiYgY29sLnBpbm5lZExlZnQgPT09IHRydWUpIHtcclxuICAgICAgICAgIGxlZnRDb2wucHVzaChjb2wpO1xyXG4gICAgICAgIH0gZWxzZSBpZiAoY29sLnBpbm5lZFJpZ2h0ICYmIGNvbC5waW5uZWRSaWdodCA9PT0gdHJ1ZSkge1xyXG4gICAgICAgICAgcmlnaHRDb2wucHVzaChjb2wpO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICBtaWRDb2wucHVzaChjb2wpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3QgZmluID0gbGVmdENvbC5jb25jYXQobWlkQ29sKS5jb25jYXQocmlnaHRDb2wpO1xyXG5cclxuICAgIGZpbi5mb3JFYWNoKChjb2wsIGkpID0+IHtcclxuICAgICAgLy8gaGlkZSBjb2x1bW4gaGVhZGVyIGluIGV4cG9ydFxyXG4gICAgICBsZXQgc2hvd0NvbEhlYWRlciA9IHRydWU7XHJcbiAgICAgIGlmIChjb2wuZXhwb3J0VG9Db2wgJiYgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsXHJcbiAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sICE9PSAnJyAmJiBjb2wuZXhwb3J0VG9Db2wgPT09IGZhbHNlKSB7XHJcbiAgICAgICAgc2hvd0NvbEhlYWRlciA9IGZhbHNlO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBpZiAoY29sLmhlYWRlck5hbWUpIHtcclxuICAgICAgICBpZiAoIWNvbC5oaWRlICYmIGNvbC5oZWFkZXJOYW1lICE9PSAnJykge1xyXG4gICAgICAgICAgY29uc3QgbG9jID0gWExTWC51dGlscy5lbmNvZGVfY2VsbCh7XHJcbiAgICAgICAgICAgIHI6IDAsXHJcbiAgICAgICAgICAgIGM6IGpcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgaWYgKHNob3dDb2xIZWFkZXIpIHtcclxuICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICB2OiBjb2wuaGVhZGVyTmFtZVxyXG4gICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICBqKys7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBsZXQgZW5kTG9jO1xyXG4gICAgcm93cy5mb3JFYWNoKChyb3csIHJpKSA9PiB7XHJcblxyXG4gICAgICByaSArPSAxO1xyXG5cclxuICAgICAgbGV0IGNpID0gMDtcclxuICAgICAgZmluLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wuZmllbGQgIT09ICdzZWxlY3Rpb25Sb3dIZWFkZXJDb2wnKSB7XHJcblxyXG4gICAgICAgICAgLy8gaGlkZSBjb2x1bW4gZnJvbSBleHBvcnQgdG8gZXhjZWxcclxuICAgICAgICAgIGxldCBzaG93Q29sID0gdHJ1ZTtcclxuICAgICAgICAgIGlmIChjb2wuZXhwb3J0VG9Db2xcclxuICAgICAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsICYmXHJcbiAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbCAhPT0gJydcclxuICAgICAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sID09PSBmYWxzZSkge1xyXG4gICAgICAgICAgICBzaG93Q29sID0gZmFsc2U7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoc2hvd0NvbCAmJiAhY29sLmhpZGUpIHtcclxuICAgICAgICAgICAgY29uc3QgbG9jID0gWExTWC51dGlscy5lbmNvZGVfY2VsbCh7XHJcbiAgICAgICAgICAgICAgcjogcmksXHJcbiAgICAgICAgICAgICAgYzogY2lcclxuICAgICAgICAgICAgfSk7XHJcblxyXG4gICAgICAgICAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmXHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsICYmXHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sICE9PSAnJyAmJlxyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbC5sZW5ndGggPiAwKSB7XHJcblxyXG4gICAgICAgICAgICAgIGxldCB2YWwgPSAnJztcclxuICAgICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wuZm9yRWFjaChjb2wuZXhwb3J0VG9Db2wsIChpdGVtKSA9PiB7XHJcbiAgICAgICAgICAgICAgICAvLyB2YWwgKz0gcm93LmVudGl0eVtpdGVtLmNvbF07XHJcbiAgICAgICAgICAgICAgICB2YWwgKz0gKHJvdy5lbnRpdHlbaXRlbS5jb2xdXHJcbiAgICAgICAgICAgICAgICAgICYmIHJvdy5lbnRpdHlbaXRlbS5jb2xdICE9IG51bGwpID8gcm93LmVudGl0eVtpdGVtLmNvbF0gKyAnICcgOiAnJztcclxuICAgICAgICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICAgIHY6IHZhbCxcclxuICAgICAgICAgICAgICAgIHQ6ICdzJ1xyXG4gICAgICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgICB9IGVsc2Uge1xyXG5cclxuICAgICAgICAgICAgICAvL2lmIChjb2wuY29sRGVmLnZpc2libGUpIHtcclxuICAgICAgICAgICAgICBzaGVldFtsb2NdID0ge1xyXG4gICAgICAgICAgICAgICAgdjogKChyb3dbY29sLmZpZWxkXSlcclxuICAgICAgICAgICAgICAgICAgJiYgcm93W2NvbC5maWVsZF0gIT0gbnVsbCkgP1xyXG4gICAgICAgICAgICAgICAgICByb3dbY29sLmZpZWxkXSA6ICcnLFxyXG4gICAgICAgICAgICAgICAgdDogJ3MnXHJcbiAgICAgICAgICAgICAgfTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICBlbmRMb2MgPSBsb2M7XHJcbiAgICAgICAgICAgIGNpICs9IDE7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgIH0pO1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCBhYWE6IGFueSA9ICdBMSc7XHJcbiAgICBzaGVldFsnIXJlZiddID0gWExTWC51dGlscy5lbmNvZGVfcmFuZ2Uoe1xyXG4gICAgICBzOiBhYWEsXHJcbiAgICAgIGU6IGVuZExvY1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCB3b3JrYm9vayA9IHtcclxuICAgICAgU2hlZXROYW1lczogWydTaGVldDEnXSxcclxuICAgICAgU2hlZXRzOiB7XHJcbiAgICAgICAgU2hlZXQxOiBzaGVldFxyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gICAgY29uc3Qgd29wdHMgPSB7XHJcbiAgICB9O1xyXG4gICAgY29uc3Qgd2JvdXQgPSBYTFNYLndyaXRlKHdvcmtib29rLCB7XHJcbiAgICAgIGJvb2tUeXBlOiAneGxzeCcsXHJcbiAgICAgIGJvb2tTU1Q6IGZhbHNlLFxyXG4gICAgICB0eXBlOiAnYmluYXJ5J1xyXG4gICAgfSk7XHJcblxyXG4gICAgc2F2ZUFzKG5ldyBCbG9iKFtzMmFiKHdib3V0KV0sIHtcclxuICAgICAgdHlwZTogJydcclxuICAgIH0pLCB0aGlzLmdyaWRJZCArICcueGxzeCcpO1xyXG5cclxuICAgIGZ1bmN0aW9uIHMyYWIocykge1xyXG4gICAgICBjb25zdCBidWYgPSBuZXcgQXJyYXlCdWZmZXIocy5sZW5ndGgpO1xyXG4gICAgICBjb25zdCB2aWV3ID0gbmV3IFVpbnQ4QXJyYXkoYnVmKTtcclxuICAgICAgZm9yICh2YXIgaSA9IDA7IGkgIT0gcy5sZW5ndGg7ICsraSkgdmlld1tpXSA9IHMuY2hhckNvZGVBdChpKSAmIDB4RkY7XHJcbiAgICAgIHJldHVybiBidWY7XHJcbiAgICB9XHJcbiAgfVxyXG4gIC8vIGdyaWRDb2x1bW5Nb2RhbENsb3NlID0gKCkgPT4ge1xyXG5cclxuICAvLyB9XHJcblxyXG4gIGdyaWRDb2x1bW5Nb2RhbENsb3NlID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuID0gIXRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbjtcclxuICB9XHJcblxyXG4gIGdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlDbG9zZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSAhdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbjtcclxuICB9XHJcblxyXG4gIGdlbmVyYXRlUGRmKCkge1xyXG4gICAgbGV0IGtleXNBcnJheSA9IFtdOy8vT2JqZWN0LmtleXModGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhWzBdKTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChjb2x1bW4pID0+IHtcclxuICAgICAga2V5c0FycmF5LnB1c2goY29sdW1uWydmaWVsZCddKTtcclxuICAgIH0pO1xyXG4gICAgbGV0IGRvY3VtZW50RGVmaW5pdGlvbiA9IHtcclxuICAgICAgY29udGVudDogW1xyXG4gICAgICAgIHtcclxuICAgICAgICAgIGxheW91dDogJ2xpZ2h0SG9yaXpvbnRhbExpbmVzJywgLy8gb3B0aW9uYWxcclxuICAgICAgICAgIHRhYmxlOiB7XHJcbiAgICAgICAgICAgIC8vIGhlYWRlcnMgYXJlIGF1dG9tYXRpY2FsbHkgcmVwZWF0ZWQgaWYgdGhlIHRhYmxlIHNwYW5zIG92ZXIgbXVsdGlwbGUgcGFnZXNcclxuICAgICAgICAgICAgLy8geW91IGNhbiBkZWNsYXJlIGhvdyBtYW55IHJvd3Mgc2hvdWxkIGJlIHRyZWF0ZWQgYXMgaGVhZGVyc1xyXG4gICAgICAgICAgICBoZWFkZXJSb3dzOiAxLFxyXG4gICAgICAgICAgICAvLyAgd2lkdGhzOiBbICcqJywgJ2F1dG8nLCAxMDAsICcqJyBdLFxyXG5cclxuICAgICAgICAgICAgYm9keTogW1xyXG4gICAgICAgICAgICBdXHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICBdLFxyXG4gICAgICBzdHlsZXM6IHtcclxuICAgICAgICBmb290ZXJTdHlsZToge1xyXG4gICAgICAgICAgZm9udFNpemU6IDEwLFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIG1hcmdpbjogWzQwLCAwLCAwLCAwXVxyXG4gICAgICAgIH0sXHJcbiAgICAgICAgaGVhZGVyOiB7XHJcbiAgICAgICAgICBmb250U2l6ZTogMjAsXHJcbiAgICAgICAgICBib2xkOiB0cnVlLFxyXG4gICAgICAgICAgbWFyZ2luOiBbNDAsIDIwLCAwLCAwXVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfTtcclxuICAgIGRvY3VtZW50RGVmaW5pdGlvbi5jb250ZW50WzBdLnRhYmxlLmJvZHkucHVzaChrZXlzQXJyYXkpO1xyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3Qgcm93ID0gW107XHJcbiAgICAgIGZvciAobGV0IGogPSAwOyBqIDwga2V5c0FycmF5Lmxlbmd0aDsgaisrKSB7XHJcbiAgICAgICAgY29uc3Qga2V5ID0ga2V5c0FycmF5W2pdO1xyXG4gICAgICAgIHJvdy5wdXNoKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YVtpXVtrZXldKTtcclxuICAgICAgfVxyXG4gICAgICBkb2N1bWVudERlZmluaXRpb24uY29udGVudFswXS50YWJsZS5ib2R5LnB1c2gocm93KTtcclxuICAgIH1cclxuICAgIC8vY29uc3QgZG9jdW1lbnREZWZpbml0aW9uID0geyBjb250ZW50OiAnVGhpcyBpcyBhbiBzYW1wbGUgUERGIHByaW50ZWQgd2l0aCBwZGZNYWtlJyB9O1xyXG4gICAgY29uc3QgdGFibGVMYXlvdXRzID0ge1xyXG4gICAgICBleGFtcGxlTGF5b3V0OiB7XHJcbiAgICAgICAgaExpbmVXaWR0aDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIGlmIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUuYm9keS5sZW5ndGgpIHtcclxuICAgICAgICAgICAgcmV0dXJuIDA7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IG5vZGUudGFibGUuaGVhZGVyUm93cykgPyAyIDogMTtcclxuICAgICAgICB9LFxyXG4gICAgICAgIHZMaW5lV2lkdGg6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoKSA/IDIgOiAxO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgaExpbmVDb2xvcjogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLmJvZHkubGVuZ3RoKSA/ICdibGFjaycgOiAnZ3JheSc7XHJcbiAgICAgICAgfSxcclxuICAgICAgICBwYWRkaW5nTGVmdDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLndpZHRocy5sZW5ndGgpID8gJ2JsYWNrJyA6ICdncmF5JztcclxuICAgICAgICB9LFxyXG4gICAgICAgIHBhZGRpbmdSaWdodDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoIC0gMSkgPyAwIDogODtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH07XHJcbiAgICB0aGlzLnBkZk1ha2UuY3JlYXRlUGRmKGRvY3VtZW50RGVmaW5pdGlvbiwgdGFibGVMYXlvdXRzKS5vcGVuKCk7XHJcbiAgfVxyXG5cclxuICBwZGZFeHBvcnQgPSAoKSA9PiB7XHJcbiAgICBjb25zdCBleHBvcnRDb2x1bW5IZWFkZXJzID0gdGhpcy5nZXRDb2x1bW5IZWFkZXJzKCk7XHJcbiAgICBjb25zdCBleHBvcnREYXRhID0gdGhpcy5nZXREYXRhKGV4cG9ydENvbHVtbkhlYWRlcnMpO1xyXG4gICAgY29uc3QgZG9jRGVmaW5pdGlvbiA9IHRoaXMucHJlcGFyZUFzUGRmKGV4cG9ydENvbHVtbkhlYWRlcnMsIGV4cG9ydERhdGEpO1xyXG4gICAgY29uc3QgaXNJRU9yRWRnZSA9IC9tc2llXFxzfHRyaWRlbnRcXC98ZWRnZVxcLy9pLnRlc3Qod2luZG93Lm5hdmlnYXRvci51c2VyQWdlbnQpXHJcblxyXG4gICAgaWYgKGlzSUVPckVkZ2UpIHtcclxuICAgICAgdGhpcy5kb3dubG9hZFBERih0aGlzLmxhYmVsLCBkb2NEZWZpbml0aW9uKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHBkZk1ha2UuY3JlYXRlUGRmKGRvY0RlZmluaXRpb24pLm9wZW4oKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGRvd25sb2FkUERGID0gKGZpbGVOYW1lLCBkb2NEZWZpbml0aW9uKSA9PiB7XHJcbiAgICBjb25zdCBEID0gZG9jdW1lbnQ7XHJcbiAgICBjb25zdCBhID0gRC5jcmVhdGVFbGVtZW50KCdhJyk7XHJcbiAgICBjb25zdCBzdHJNaW1lVHlwZSA9ICdhcHBsaWNhdGlvbi9vY3RldC1zdHJlYW07Y2hhcnNldD11dGYtOCc7XHJcbiAgICBsZXQgcmF3RmlsZTtcclxuICAgIGxldCBpZVZlcnNpb247XHJcblxyXG4gICAgaWVWZXJzaW9uID0gLypAY2Nfb24hQCovZmFsc2UgfHwgISFkb2N1bWVudFsnZG9jdW1lbnRNb2RlJ107XHJcblxyXG4gICAgY29uc3QgZG9jID0gcGRmTWFrZS5jcmVhdGVQZGYoZG9jRGVmaW5pdGlvbik7XHJcbiAgICBsZXQgYmxvYjtcclxuXHJcbiAgICBkb2MuZ2V0QnVmZmVyKChidWZmZXIpID0+IHtcclxuICAgICAgYmxvYiA9IG5ldyBCbG9iKFtidWZmZXJdKTtcclxuXHJcbiAgICAgIC8vIElFMTArXHJcbiAgICAgIGlmIChuYXZpZ2F0b3IubXNTYXZlQmxvYikge1xyXG4gICAgICAgIHJldHVybiBuYXZpZ2F0b3IubXNTYXZlQmxvYihcclxuICAgICAgICAgIGJsb2IsIGZpbGVOYW1lXHJcbiAgICAgICAgKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgLy8gUHJldmlvdXNseTogICYmIGllVmVyc2lvbiA8IDEwXHJcbiAgICAgIC8vIGllVmVyc2lvbiBub3cgcmV0dXJucyBhIGJvb2xlYW4gZm9yIHRoZVxyXG4gICAgICAvLyBzYWtlIG9mIHNhbml0eS4gV2UganVzdCBjaGVjayBgbXNTYXZlQmxvYmAgZmlyc3QuXHJcbiAgICAgIGlmIChpZVZlcnNpb24pIHtcclxuICAgICAgICBjb25zdCBmcmFtZSA9IEQuY3JlYXRlRWxlbWVudCgnaWZyYW1lJyk7XHJcbiAgICAgICAgZG9jdW1lbnQuYm9keS5hcHBlbmRDaGlsZChmcmFtZSk7XHJcblxyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQub3BlbigndGV4dC9odG1sJywgJ3JlcGxhY2UnKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50LndyaXRlKGJsb2IpO1xyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQuY2xvc2UoKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmZvY3VzKCk7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5kb2N1bWVudC5leGVjQ29tbWFuZCgnU2F2ZUFzJywgdHJ1ZSwgZmlsZU5hbWUpO1xyXG5cclxuICAgICAgICBkb2N1bWVudC5ib2R5LnJlbW92ZUNoaWxkKGZyYW1lKTtcclxuICAgICAgICByZXR1cm4gdHJ1ZTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRDb2x1bW5IZWFkZXJzID0gKCkgPT4ge1xyXG4gICAgbGV0IGhlYWRlcnMgPSBbXTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcbiAgICAgIGlmICgoIWdyaWRDb2wuaGlkZSkgJiZcclxuICAgICAgICBncmlkQ29sLmV4cG9ydGVyU3VwcHJlc3NFeHBvcnQgIT09IHRydWUpIHtcclxuICAgICAgICBoZWFkZXJzLnB1c2goe1xyXG4gICAgICAgICAgbmFtZTogZ3JpZENvbC5maWVsZCxcclxuICAgICAgICAgIGRpc3BsYXlOYW1lOiBncmlkQ29sLmhlYWRlck5hbWUsXHJcbiAgICAgICAgICB3aWR0aDogZ3JpZENvbC53aWR0aCxcclxuICAgICAgICAgIGV4cG9ydFRvQ29sOiBncmlkQ29sLmdyaWRDb2wsXHJcbiAgICAgICAgICBhbGlnbjogZ3JpZENvbC50eXBlID09PSAnbnVtYmVyJyA/ICdyaWdodCcgOiAnbGVmdCdcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBoZWFkZXJzID0gaGVhZGVycy5zbGljZSgwLCAxMCk7XHJcbiAgICByZXR1cm4gaGVhZGVycztcclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoY29sdW1uSGVhZGVyKSA9PiB7XHJcbiAgICBjb25zdCBkYXRhID0gW107XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEuZm9yRWFjaCgocm93LCBpbmRleCkgPT4ge1xyXG4gICAgICBpZiAocm93LmV4cG9ydGVyRW5hYmxlRXhwb3J0aW5nICE9PSBmYWxzZSkge1xyXG4gICAgICAgIGNvbnN0IGV4dHJhY3RlZFJvdyA9IFtdO1xyXG4gICAgICAgIGNvbHVtbkhlYWRlci5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcblxyXG4gICAgICAgICAgY29uc3QgY2VsbFZhbHVlID0gcm93W2dyaWRDb2wubmFtZV07XHJcbiAgICAgICAgICBjb25zdCBleHRyYWN0ZWRGaWVsZCA9IHtcclxuICAgICAgICAgICAgdmFsdWU6XHJcbiAgICAgICAgICAgICAgdGhpcy5leHBvcnRlckZpZWxkQ2FsbGJhY2socm93LCBncmlkQ29sLCBjZWxsVmFsdWUpXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgZXh0cmFjdGVkUm93LnB1c2goZXh0cmFjdGVkRmllbGQpO1xyXG4gICAgICAgIH0pO1xyXG5cclxuICAgICAgICBkYXRhLnB1c2goZXh0cmFjdGVkUm93KTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gZGF0YTtcclxuICB9XHJcblxyXG4gIGZvcm1hdFJvd0FzUGRmID0gKCkgPT4ge1xyXG4gICAgcmV0dXJuIChyb3cpID0+IHtcclxuICAgICAgcmV0dXJuIHJvdy5tYXAodGhpcy5mb3JtYXRGaWVsZEFzUGRmU3RyaW5nKTtcclxuICAgIH07XHJcbiAgfVxyXG5cclxuICBwcmVwYXJlQXNQZGYgPSAoZXhwb3J0Q29sdW1uSGVhZGVycywgZXhwb3J0RGF0YSkgPT4ge1xyXG4gICAgY29uc3QgaGVhZGVyV2lkdGhzID0gdGhpcy5jYWxjdWxhdGVQZGZIZWFkZXJXaWR0aHMoZXhwb3J0Q29sdW1uSGVhZGVycyk7XHJcblxyXG4gICAgY29uc3QgaGVhZGVyQ29sdW1ucyA9IGV4cG9ydENvbHVtbkhlYWRlcnMubWFwKChoZWFkZXIpID0+IHtcclxuICAgICAgcmV0dXJuIHsgdGV4dDogaGVhZGVyLmhlYWRlck5hbWUgPT09IHVuZGVmaW5lZCA/IGhlYWRlci5kaXNwbGF5TmFtZSA6IGhlYWRlci5oZWFkZXJOYW1lLCBzdHlsZTogJ3RhYmxlSGVhZGVyJyB9O1xyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3Qgc3RyaW5nRGF0YSA9IGV4cG9ydERhdGEubWFwKHRoaXMuZm9ybWF0Um93QXNQZGYoKSk7XHJcblxyXG4gICAgY29uc3QgYWxsRGF0YSA9IFtoZWFkZXJDb2x1bW5zXS5jb25jYXQoc3RyaW5nRGF0YSk7XHJcblxyXG4gICAgbGV0IGRvY0RlZmluaXRpb246IGFueSA9IHtcclxuICAgICAgcGFnZU9yaWVudGF0aW9uOiAnbGFuZHNjYXBlJyxcclxuICAgICAgcGFnZVNpemU6ICdBNCcsXHJcbiAgICAgIGNvbnRlbnQ6IFt7XHJcbiAgICAgICAgc3R5bGU6ICd0YWJsZVN0eWxlJyxcclxuICAgICAgICB0YWJsZToge1xyXG4gICAgICAgICAgaGVhZGVyUm93czogMSxcclxuICAgICAgICAgIHdpZHRoczogaGVhZGVyV2lkdGhzLFxyXG4gICAgICAgICAgYm9keTogYWxsRGF0YVxyXG4gICAgICAgIH1cclxuICAgICAgfV0sXHJcbiAgICAgIHN0eWxlczoge1xyXG4gICAgICAgIHRhYmxlU3R5bGU6IHtcclxuICAgICAgICAgIHBhZGRpbmc6IFswLCAwLCAwLCAwXVxyXG4gICAgICAgIH0sXHJcbiAgICAgICAgdGFibGVIZWFkZXI6IHtcclxuICAgICAgICAgIGZvbnRTaXplOiA5LFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIGl0YWxpY3M6IGZhbHNlLFxyXG4gICAgICAgICAgY29sb3I6ICdibGFjaydcclxuICAgICAgICB9XHJcbiAgICAgIH0sXHJcbiAgICAgIGRlZmF1bHRTdHlsZToge1xyXG4gICAgICAgIGZvbnRTaXplOiA3XHJcbiAgICAgIH1cclxuICAgIH07XHJcblxyXG5cclxuXHJcbiAgICBkb2NEZWZpbml0aW9uLmhlYWRlciA9IHtcclxuICAgICAgdGV4dDogdGhpcy5sYWJlbCxcclxuICAgICAgc3R5bGU6ICdoZWFkZXJTdHlsZSdcclxuICAgIH07XHJcblxyXG4gICAgLy8vL2lmIChncmlkLm9wdGlvbnMuZXhwb3J0ZXJQZGZGb290ZXIpIHtcclxuICAgIGRvY0RlZmluaXRpb24uZm9vdGVyID0ge1xyXG4gICAgICB0ZXh0OiAnY3VycmVudFBhZ2UudG9TdHJpbmcoKSArIHBhZ2VDb3VudC50b1N0cmluZygpJyxcclxuICAgICAgc3R5bGU6ICdmb290ZXJTdHlsZSdcclxuICAgIH07XHJcbiAgICAvLy8vIH1cclxuXHJcbiAgICAvLy8vICBkb2NEZWZpbml0aW9uID0gKCkgPT4ge1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuZm9vdGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDAsIDAsIDBdXHJcbiAgICB9O1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuaGVhZGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDIwLCAwLCAwXVxyXG4gICAgfTtcclxuICAgIC8vLy8gcmV0dXJuIGRvY0RlZmluaXRpb247XHJcbiAgICAvLy8vIH07XHJcbiAgICByZXR1cm4gZG9jRGVmaW5pdGlvbjtcclxuXHJcbiAgfVxyXG5cclxuXHJcbiAgY2FsY3VsYXRlUGRmSGVhZGVyV2lkdGhzID0gKGV4cG9ydEhlYWRlcnMpID0+IHtcclxuICAgIGxldCBiYXNlR3JpZFdpZHRoID0gMDtcclxuICAgIGV4cG9ydEhlYWRlcnMuZm9yRWFjaCgodmFsdWUpID0+IHtcclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnbnVtYmVyJykge1xyXG4gICAgICAgIGJhc2VHcmlkV2lkdGggKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGxldCBleHRyYUNvbHVtbnMgPSAwO1xyXG4gICAgZXhwb3J0SGVhZGVycy5mb3JFYWNoKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodmFsdWUud2lkdGggPT09ICcqJykge1xyXG4gICAgICAgIGV4dHJhQ29sdW1ucyArPSAxMDA7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnc3RyaW5nJyAmJiB2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pKSB7XHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgICAgIGNvbnN0IHBlcmNlbnQgPSBwYXJzZUludCh2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pWzBdKTtcclxuXHJcbiAgICAgICAgdmFsdWUud2lkdGggPSBiYXNlR3JpZFdpZHRoICogcGVyY2VudCAvIDEwMDtcclxuICAgICAgICBleHRyYUNvbHVtbnMgKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGNvbnN0IGdyaWRXaWR0aCA9IGJhc2VHcmlkV2lkdGggKyBleHRyYUNvbHVtbnM7XHJcblxyXG4gICAgcmV0dXJuIGV4cG9ydEhlYWRlcnMubWFwKChoZWFkZXIpID0+IHtcclxuICAgICAgcmV0dXJuIGhlYWRlci53aWR0aCA9PT0gJyonID8gaGVhZGVyLndpZHRoIDogaGVhZGVyLndpZHRoICpcclxuICAgICAgICA2NzUgLyBncmlkV2lkdGg7XHJcbiAgICB9KTtcclxuXHJcbiAgfVxyXG5cclxuICBleHBvcnRlckZpZWxkQ2FsbGJhY2sgPSAocm93LCBjb2wsIHZhbHVlKSA9PiB7XHJcbiAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbFxyXG4gICAgICAmJiBjb2wuZXhwb3J0VG9Db2wgIT09ICcnKSB7XHJcbiAgICAgIGxldCB2YWwgPSAnJztcclxuXHJcbiAgICAgIGNvbC5leHBvcnRUb0NvbC5mb3JFYWNoKChpdGVtKSA9PiB7XHJcbiAgICAgICAgdmFsICs9IHJvd1tpdGVtLmNvbF0gPyByb3dbaXRlbS5jb2xdICsgJyAnIDogJyc7XHJcbiAgICAgIH0pO1xyXG4gICAgICB2YWx1ZSA9IHZhbC50cmltKCk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdmFsdWU7XHJcbiAgfVxyXG4gIGZvcm1hdEZpZWxkQXNQZGZTdHJpbmcgPSAoZmllbGQpID0+IHtcclxuICAgIGxldCByZXR1cm5WYWw7XHJcbiAgICBpZiAoZmllbGQudmFsdWUgPT0gbnVsbCkgeyAvLyB3ZSB3YW50IHRvIGNhdGNoIGFueXRoaW5nIG51bGwtaXNoLCBoZW5jZSBqdXN0ID09IG5vdCA9PT1cclxuICAgICAgcmV0dXJuVmFsID0gJyc7XHJcbiAgICB9IGVsc2UgaWYgKHR5cGVvZiAoZmllbGQudmFsdWUpID09PSAnbnVtYmVyJykge1xyXG4gICAgICByZXR1cm5WYWwgPSBmaWVsZC52YWx1ZS50b1N0cmluZygpO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ2Jvb2xlYW4nKSB7XHJcbiAgICAgIHJldHVyblZhbCA9IChmaWVsZC52YWx1ZSA/ICdUUlVFJyA6ICdGQUxTRScpO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ3N0cmluZycpIHtcclxuICAgICAgcmV0dXJuVmFsID0gZmllbGQudmFsdWUucmVwbGFjZSgvXCIvZywgJ1wiXCInKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVyblZhbCA9IEpTT04uc3RyaW5naWZ5KGZpZWxkLnZhbHVlKS5yZXBsYWNlKC9eXCIvLCAnJykucmVwbGFjZSgvXCIkLywgJycpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChmaWVsZC5hbGlnbm1lbnQgJiYgdHlwZW9mIChmaWVsZC5hbGlnbm1lbnQpID09PSAnc3RyaW5nJykge1xyXG4gICAgICByZXR1cm5WYWwgPSB7IHRleHQ6IHJldHVyblZhbCwgYWxpZ25tZW50OiBmaWVsZC5hbGlnbm1lbnQgfTtcclxuICAgIH1cclxuXHJcbiAgICByZXR1cm4gcmV0dXJuVmFsO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBncmlkVXBkYXRlUmVxdWVzdENhbGwgPSAocmVxdWVzdDogSVJlcXVlc3QsIGZpbHRlclF1ZXJ5OiBIdHRwUGFyYW1zKTogYW55ID0+IHtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3RDYWxsKHJlcXVlc3QsIGZpbHRlclF1ZXJ5KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ3JpZFJlcXVlc3RDYWxsID0gKGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCwgZmlsdGVyUXVlcnk6IEh0dHBQYXJhbXMpID0+IHtcclxuICAgIHRoaXMud2F0Y2hlclN1YnNjcmlwdGlvbiA9IHRoaXMuZ3JpZFNlcnZpY2UuZ2V0RGF0YShncmlkUmVxdWVzdCwgZmlsdGVyUXVlcnkpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhID0gcmVzcG9uc2UuX2VtYmVkZGVkW3RoaXMubm9kZV07XHJcbiAgICAgIC8vL3RoaXMuZ3JpZElkID0gcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtc1snZ3JpZElkJ107XHJcbiAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy50b3RhbENvdW50ID0gcmVzcG9uc2UudG90YWw7XHJcbiAgICAgIGlmIChyZXNwb25zZS5fbGlua3MgIT09IG51bGwgJiYgcmVzcG9uc2UuX2xpbmtzLnNlbGYgIT09IG51bGwgJiZcclxuICAgICAgICByZXNwb25zZS5fbGlua3Muc2VsZi5fbnVtICE9PSB1bmRlZmluZWQgJiYgcmVzcG9uc2UuX2xpbmtzLnNlbGYuX251bSAhPT0gbnVsbCkge1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLl9saW5rcy5zZWxmLl9udW07XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5hZGRpdGlvbmFsUGFyYW1zLnBhZ2VTaXplID0gcmVzcG9uc2UuY291bnQ7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5saW5rcyA9IHJlc3BvbnNlLl9saW5rcztcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Um93RGF0YSh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEpO1xyXG4gICAgICAvLy8gdGhpcy5hZGRpdGlvbmFsUGFyYW1zID0gcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcztcclxuICAgICAgLy8vdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZEFkZGl0b25hbFBhcmFtcyh0aGlzLmdyaWRJZCwgcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcyk7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgICAgaWYgKHRoaXMuZ3JpZEFwaS5hcGkgJiYgdGhpcy5ncmlkQXBpLmFwaS5zaXplQ29sdW1uc1RvRml0KSB7XHJcbiAgICAgICAgdGhpcy5ncmlkQXBpLmFwaS5zaXplQ29sdW1uc1RvRml0KCk7XHJcbiAgICAgIH1cclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgdGhpcy5ncmlkQXBpLmFwaS5yZXNldFJvd0hlaWdodHMoKTtcclxuICAgICAgfSwgNTAwKTtcclxuICAgICAgdGhpcy53YXRjaGVyU3Vic2NyaXB0aW9uLnVuc3Vic2NyaWJlKCk7XHJcbiAgICB9KTtcclxuICB9XHJcbiAgcHJpdmF0ZSBuZXh0UmVjb3JkID0gKHBhZ2VSZXF1ZXN0OiBJUmVxdWVzdCkgPT4ge1xyXG4gICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIC8vIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKCdQYWdlTnVtYmVyJywgcGFnZU51bWJlcik7XHJcbiAgICAvLyBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZCgnc3RhcnQnLCBwYWdlTnVtYmVyKTtcclxuXHJcbiAgICBsZXQgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgIGNvbnN0IGZpbHRlclF1ZXJ5S2V5cyA9IHRoaXMuZmlsdGVyUXVlcnkgPyB0aGlzLmZpbHRlclF1ZXJ5LmtleXMoKSA6IFtdO1xyXG4gICAgcXVlcnlLZXlzID0gWy4uLnF1ZXJ5S2V5cywgLi4uZmlsdGVyUXVlcnlLZXlzXTtcclxuICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgaWYgKChrZXkgYXMgc3RyaW5nICE9PSAnc3RhcnQnKSAmJiAoa2V5IGFzIHN0cmluZyAhPT0gJ1BhZ2VOdW1iZXInKSkge1xyXG4gICAgICAgIGxldCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkgOiBudWxsO1xyXG4gICAgICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHZhbHVlID09IG51bGwpIHtcclxuICAgICAgICAgIHZhbHVlID0gdGhpcy5maWx0ZXJRdWVyeS5nZXQoa2V5KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKGZpbHRlclF1ZXJ5LmdldChrZXkpID09PSBudWxsKSB7XHJcbiAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChrZXksIHZhbHVlKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gICAgdGhpcy5maWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5O1xyXG4gICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwocGFnZVJlcXVlc3QsIGZpbHRlclF1ZXJ5KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY1N0eWxlID0gKGRpc3BsYXlQYW5lbFY6IGJvb2xlYW4gPSB0cnVlKSA9PiB7XHJcbiAgICBpZiAodGhpcy53aWR0aCA9PT0gMCkge1xyXG4gICAgICB0aGlzLndpZHRoID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LmNsaWVudFdpZHRoO1xyXG4gICAgfVxyXG4gICAgY29uc3Qgd2lkdGhMZWZ0ID0gdGhpcy53aWR0aCAtIHRoaXMucGFnaW5hdG9yV2lkdGg7XHJcbiAgICBpZiAod2lkdGhMZWZ0IDwgNDAwKSB7XHJcbiAgICAgIGlmICghZGlzcGxheVBhbmVsVikge1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSB0aGlzLndpZHRoIC0gMTAwO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSAzNTA7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5kaXNwbGF5UGFuZWwgPSBkaXNwbGF5UGFuZWxWO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zZWFyY2hCb3hXaWR0aCA9IHdpZHRoTGVmdCAtIDQwO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50Q2FsbCA9IChjb2xEZWY6IGFueSwgZGF0YTogYW55LCBldmVudFR5cGU6IGFueSkgPT4ge1xyXG4gICAgY29uc3QgYXJnID0ge1xyXG4gICAgICBjZWxsOiBjb2xEZWYsXHJcbiAgICAgIGRhdGEsXHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLkNMSUNLXHJcbiAgICB9O1xyXG4gICAgdGhpcy5ncmlkRXZlbnQuZW1pdChhcmcpO1xyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gU2ltcGxlQ2VsbFJlbmRlcmVyKHBhcmFtcykge1xyXG4gIGNvbnN0IGVEaXYgPSBkb2N1bWVudC5jcmVhdGVFbGVtZW50KCdkaXYnKTtcclxuICBlRGl2LmlubmVySFRNTCA9ICc8c3BhbiBjbGFzcz1cIm15LWNzcy1jbGFzc1wiPjxiPjxhIGNsYXNzPVwiYnRuLXNpbXBsZVwiPicgKyBwYXJhbXMuZGF0YVtwYXJhbXMuY29sRGVmLmZpZWxkXSArICc8L2EgPjwvYj48L3NwYW4+JztcclxuICBjb25zdCBlQnV0dG9uID0gZURpdi5xdWVyeVNlbGVjdG9yQWxsKCcuYnRuLXNpbXBsZScpWzBdO1xyXG5cclxuICBlQnV0dG9uLmFkZEV2ZW50TGlzdGVuZXIoJ2NsaWNrJywgKCkgPT4ge1xyXG4gICAgcGFyYW1zLmNvbnRleHQuY29tcG9uZW50UGFyZW50LmdyaWRFdmVudENhbGwocGFyYW1zLmNvbERlZiwgcGFyYW1zLmRhdGEsICdjbGljaycpXHJcbiAgfSk7XHJcblxyXG4gIHJldHVybiBlRGl2O1xyXG59XHJcblxyXG5cclxuXHJcbmZ1bmN0aW9uIGJ1aWxkQ29sdW1uU3RhdGUob3JpZ2luYWxDb2x1bW5TdGF0ZSwgY29sdW1uU3RhdGUsIHNvcnRTdGF0ZSkge1xyXG4gIGxldCBjb2xEZWYgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgZm9yIChsZXQgaSA9IDA7IGkgPCBjb2x1bW5TdGF0ZS5sZW5ndGg7IGkrKykge1xyXG4gICAgY29uc3QgY29sdW1uID0gb3JpZ2luYWxDb2x1bW5TdGF0ZS5maWx0ZXIoeCA9PiB4LmZpZWxkID09PSBjb2x1bW5TdGF0ZVtpXS5jb2xJZClbMF07XHJcbiAgICBpZiAoY29sdW1uKSB7XHJcbiAgICAgIGNvbERlZiA9IGNvbERlZi5wdXNoKHtcclxuICAgICAgICBjb2xJZDogY29sdW1uU3RhdGVbaV0uY29sSWQsXHJcbiAgICAgICAgaGVhZGVyTmFtZTogY29sdW1uLmhlYWRlck5hbWUgPyBjb2x1bW4uaGVhZGVyTmFtZS5yZXBsYWNlKCc6JywgJycpIDogJycsXHJcbiAgICAgICAgZmllbGQ6IGNvbHVtblN0YXRlW2ldLmNvbElkLFxyXG4gICAgICAgIG1pbldpZHRoOiBjb2x1bW4ubWluV2lkdGgsXHJcbiAgICAgICAgd2lkdGg6IGNvbHVtblN0YXRlW2ldLndpZHRoLFxyXG4gICAgICAgIGZpbHRlcjogY29sdW1uLmZpbHRlcixcclxuICAgICAgICBoaWRlOiBjb2x1bW5TdGF0ZVtpXS5oaWRlLFxyXG4gICAgICAgIGNlbGxSZW5kZXJlcjogY29sdW1uLmNlbGxSZW5kZXJlcixcclxuICAgICAgICBmaWx0ZXJQYXJhbXM6IGNvbHVtbi5maWx0ZXJQYXJhbXMsXHJcbiAgICAgICAgc3VwcHJlc3NGaWx0ZXI6IGNvbHVtbi5zdXBwcmVzc0ZpbHRlcixcclxuICAgICAgICBzb3J0YWJsZTogY29sdW1uLnNvcnRhYmxlLFxyXG4gICAgICAgIGF1dG9IZWlnaHQ6IGNvbHVtbi5hdXRvSGVpZ2h0LFxyXG4gICAgICAgIGNlbGxDbGFzczogY29sdW1uLmNlbGxDbGFzcyxcclxuICAgICAgICBkcmFnZ2FibGU6IGNvbHVtbi5kcmFnZ2FibGUsXHJcbiAgICAgICAgcmVzaXplYWJsZTogY29sdW1uLnJlc2l6ZWFibGUsXHJcbiAgICAgICAgcGlubmVkOiBjb2x1bW5TdGF0ZVtpXS5waW5uZWRcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZXR1cm4gY29sRGVmO1xyXG59XHJcblxyXG5mdW5jdGlvbiBleHBvcnRUb0NvbHVtbihwYXJhbXMpIHtcclxuICBpZiAocGFyYW1zLmNvbHVtbi5jb2xEZWYuZXhwb3J0VG9Db2wpIHtcclxuICAgIGxldCB2YWwgPSAnJztcclxuICAgIHBhcmFtcy5jb2x1bW4uY29sRGVmLmV4cG9ydFRvQ29sLmZvckVhY2goKGNvbHVtbikgPT4ge1xyXG4gICAgICB2YWwgKz0gcGFyYW1zLm5vZGUuZGF0YVtjb2x1bW4ubmFtZV0gPyBwYXJhbXMubm9kZS5kYXRhW2NvbHVtbi5uYW1lXSA6ICcnO1xyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gdmFsO1xyXG4gIH0gZWxzZSB7XHJcbiAgICByZXR1cm4gcGFyYW1zLnZhbHVlO1xyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gaXNGaXJzdENvbHVtbihwYXJhbXMpIHtcclxuICBjb25zdCBkaXNwbGF5ZWRDb2x1bW5zID0gcGFyYW1zLmNvbHVtbkFwaS5nZXRBbGxEaXNwbGF5ZWRDb2x1bW5zKCk7XHJcbiAgY29uc3QgdGhpc0lzRmlyc3RDb2x1bW4gPSBkaXNwbGF5ZWRDb2x1bW5zWzBdID09PSBwYXJhbXMuY29sdW1uO1xyXG4gIHJldHVybiB0aGlzSXNGaXJzdENvbHVtbjtcclxufVxyXG4iXX0=