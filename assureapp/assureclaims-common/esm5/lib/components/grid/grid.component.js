/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/grid.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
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
var GridComponent = /** @class */ (function (_super) {
    tslib_1.__extends(GridComponent, _super);
    function GridComponent(gridService, commonServiceEvent, resizeService, changeDetecorRef) {
        var _this = _super.call(this) || this;
        _this.gridService = gridService;
        _this.commonServiceEvent = commonServiceEvent;
        _this.resizeService = resizeService;
        _this.changeDetecorRef = changeDetecorRef;
        _this.page = 1;
        _this.frameworkComponents = { cellRenderer: CellrenderComponent };
        _this.components = { simpleCellRenderer: SimpleCellRenderer };
        _this.showmenu = false;
        _this.toggle = Immutable.Map({});
        _this.additionalParams = { gridId: '', totalCount: -1, pageSize: 0 };
        _this.checked = true;
        _this.paginationActions = ['prev', 'next', 'first', 'last'];
        _this.visibilitySelected = [];
        _this.actionSelected = '';
        _this.gridActionOptions = gridaction;
        _this.gridColumnModalOpen = false;
        _this.gridColumnModalVisibilityOpen = false;
        _this.gridAction = Action;
        _this.pdfMake = pdfMake;
        _this.searchBoxWidth = 0;
        _this.paginatorWidth = 350;
        _this.displayPanel = true;
        _this.hideGridSection = false;
        _this.pagingAction = PagingAction;
        _this.allowPaging = false;
        _this.allowServerSideFilter = false;
        _this.allowCleintSideFilter = false;
        _this.allowServerSideSort = false;
        _this.allowClientSideSort = false;
        _this.allowRowSelection = false;
        _this.rowSelection = RowSelectionType.SINGLE;
        _this.width = 0;
        _this.label = '';
        _this.sharedParameter = '';
        _this.node = '';
        // tslint:disable-next-line: no-output-rename
        _this.gridEvent = new EventEmitter();
        _this.inputValue = '';
        _this.searchChange = (/**
         * @param {?} action
         * @return {?}
         */
        function (action) {
            switch (action) {
                case EAction.FOCUS:
                    _this.calcStyle(false);
                    break;
                default:
                    break;
            }
        });
        _this.openPanel = (/**
         * @return {?}
         */
        function () {
            _this.calcStyle(true);
        });
        _this.saveState = (/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var columnState = _this.gridColumnApi.getColumnState();
            /** @type {?} */
            var sortState = _this.gridApi.getSortModel();
            /** @type {?} */
            var originalColumnState = _this.gridOptions.columnDefs;
            /** @type {?} */
            var colDef = Immutable.List([]);
            colDef = buildColumnState(originalColumnState, columnState, sortState);
            _this.gridService.saveState(colDef.toArray(), _this.gridId).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                console.log(response);
            }));
            _this.gridColumnApi.setColumnState(colDef);
            _this.gridColumnModalVisibilityOpen = false;
            _this.gridColumnModalOpen = false;
        });
        _this.restorestate = (/**
         * @return {?}
         */
        function () {
            _this.gridService.restoreState(_this.gridId).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                /** @type {?} */
                var gridContextMenu = Immutable.Map(JSON.parse(response));
                _this.gridOptions.columnDefs = JSON.parse(response).columns;
                _this.gridColumnApi.setColumnState(JSON.parse(response).columns);
                _this.changeDetecorRef.markForCheck();
            }));
        });
        _this.onHeaderChange = (/**
         * @param {?} column
         * @return {?}
         */
        function (column) {
            /** @type {?} */
            var col = _this.gridOptions.columnApi.getColumn(column.colId);
            // obtain the column definition from the column
            /** @type {?} */
            var colDef = col.getColDef();
            // update the header name
            colDef.headerName = column.headerName;
            // the column is now updated. to reflect the header change, get the grid refresh the header
            _this.gridOptions.api.refreshHeader();
        });
        _this.pagingCall = (/**
         * @param {?} pageNumber
         * @param {?} action
         * @return {?}
         */
        function (pageNumber, action) {
            /** @type {?} */
            var recordFetchLink = {
                url: '',
                methodtype: EMethod.GET
            };
            switch (action) {
                case _this.pagingAction.First:
                    recordFetchLink.url = _this.links.first.href;
                    break;
                case _this.pagingAction.Next:
                    recordFetchLink.url = _this.links.next.href;
                    break;
                case _this.pagingAction.Prev:
                    recordFetchLink.url = _this.links.prev.href;
                    break;
                case _this.pagingAction.Last:
                    recordFetchLink.url = _this.links.last.href;
                    break;
                default:
                    break;
            }
            if (recordFetchLink.url === null) {
                return;
            }
            _this.page = pageNumber;
            _this.gridRequest = recordFetchLink;
            _this.nextRecord(_this.gridRequest);
        });
        _this.searchCall = (/**
         * @param {?} searchCriteria
         * @return {?}
         */
        function (searchCriteria) {
            if (_this.allowCleintSideFilter) {
                _this.gridOptions.api.setFilterModel(null);
                searchCriteria.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    /** @type {?} */
                    var filterInstance = _this.gridApi.getFilterInstance(col.field);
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
                _this.gridApi.onFilterChanged();
            }
            else if (_this.allowServerSideFilter) {
                /** @type {?} */
                var filterQuery_1 = new HttpParams();
                if (searchCriteria.length > 0) {
                    searchCriteria.forEach((/**
                     * @param {?} filter
                     * @return {?}
                     */
                    function (filter) {
                        filterQuery_1 = filterQuery_1.append(filter.field + '|^|filter', filter.value);
                    }));
                }
                /** @type {?} */
                var queryKeys = _this.gridRequest.params ? _this.gridRequest.params.keys() : [];
                queryKeys.forEach((/**
                 * @param {?} key
                 * @return {?}
                 */
                function (key) {
                    if (key.indexOf('|^|filter') < 0) {
                        /** @type {?} */
                        var value = _this.gridRequest.params.get(key);
                        filterQuery_1 = filterQuery_1.append(key, value);
                    }
                }));
                _this.gridRequest.params = filterQuery_1;
                _this.gridUpdateRequestCall(_this.gridRequest);
            }
        });
        _this.visibilityChange = (/**
         * @param {?} fields
         * @return {?}
         */
        function (fields) {
            _this.columnVisibiltyOptions.forEach((/**
             * @param {?} field
             * @return {?}
             */
            function (field) {
                _this.gridColumnApi.setColumnVisible(field.value, !(fields.indexOf(field.value) < 0));
            }));
        });
        _this.gridActionChange = (/**
         * @param {?} action
         * @return {?}
         */
        function (action) {
            // tslint:disable-next-line: radix
            switch (parseInt(action)) {
                case Action.SAVE:
                    _this.saveState();
                    break;
                case Action.REFRESH:
                    _this.gridRequestCall(_this.gridRequest);
                    break;
                case Action.EXCEL:
                    // const params = { processCellCallback: exportToColumn };
                    // this.gridApi.exportDataAsCsv(params);
                    _this.exportXLSX();
                    break;
                case Action.PDF:
                    ////this.generatePdf();
                    _this.pdfExport();
                    break;
                case Action.RESTORE:
                    _this.restorestate();
                    break;
                case Action.EDIT:
                    _this.gridColumnModalOpen = true;
                    break;
                case Action.VISIBILTY:
                    _this.gridColumnModalVisibilityOpen = true;
                    break;
                default:
                    break;
            }
            _this.actionSelected = '';
        });
        _this.exportXLSX = (/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var data = [
                [] // header row
            ];
            /** @type {?} */
            var rows = _this.gridOptions.rowData;
            /** @type {?} */
            var sheet = {};
            /** @type {?} */
            var j = 0;
            /** @type {?} */
            var columns = _this.gridOptions.columnDefs;
            /** @type {?} */
            var leftCol = [];
            /** @type {?} */
            var midCol = [];
            /** @type {?} */
            var rightCol = [];
            columns.forEach((/**
             * @param {?} col
             * @return {?}
             */
            function (col) {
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
            var fin = leftCol.concat(midCol).concat(rightCol);
            fin.forEach((/**
             * @param {?} col
             * @param {?} i
             * @return {?}
             */
            function (col, i) {
                // hide column header in export
                /** @type {?} */
                var showColHeader = true;
                if (col.exportToCol && col.exportToCol !== null
                    && col.exportToCol !== '' && col.exportToCol === false) {
                    showColHeader = false;
                }
                if (col.headerName) {
                    if (!col.hide && col.headerName !== '') {
                        /** @type {?} */
                        var loc = XLSX.utils.encode_cell({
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
            var endLoc;
            rows.forEach((/**
             * @param {?} row
             * @param {?} ri
             * @return {?}
             */
            function (row, ri) {
                ri += 1;
                /** @type {?} */
                var ci = 0;
                fin.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col.field !== 'selectionRowHeaderCol') {
                        // hide column from export to excel
                        /** @type {?} */
                        var showCol = true;
                        if (col.exportToCol
                            && col.exportToCol !== null &&
                            col.exportToCol !== ''
                            && col.exportToCol === false) {
                            showCol = false;
                        }
                        if (showCol && !col.hide) {
                            /** @type {?} */
                            var loc = XLSX.utils.encode_cell({
                                r: ri,
                                c: ci
                            });
                            if (col.exportToCol &&
                                col.exportToCol !== null &&
                                col.exportToCol !== '' &&
                                col.exportToCol.length > 0) {
                                /** @type {?} */
                                var val_1 = '';
                                col.exportToCol.forEach(col.exportToCol, (/**
                                 * @param {?} item
                                 * @return {?}
                                 */
                                function (item) {
                                    // val += row.entity[item.col];
                                    val_1 += (row.entity[item.col]
                                        && row.entity[item.col] != null) ? row.entity[item.col] + ' ' : '';
                                }));
                                sheet[loc] = {
                                    v: val_1,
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
            var aaa = 'A1';
            sheet['!ref'] = XLSX.utils.encode_range({
                s: aaa,
                e: endLoc
            });
            /** @type {?} */
            var workbook = {
                SheetNames: ['Sheet1'],
                Sheets: {
                    Sheet1: sheet
                }
            };
            /** @type {?} */
            var wopts = {};
            /** @type {?} */
            var wbout = XLSX.write(workbook, {
                bookType: 'xlsx',
                bookSST: false,
                type: 'binary'
            });
            saveAs(new Blob([s2ab(wbout)], {
                type: ''
            }), _this.gridId + '.xlsx');
            /**
             * @param {?} s
             * @return {?}
             */
            function s2ab(s) {
                /** @type {?} */
                var buf = new ArrayBuffer(s.length);
                /** @type {?} */
                var view = new Uint8Array(buf);
                for (var i = 0; i != s.length; ++i)
                    view[i] = s.charCodeAt(i) & 0xFF;
                return buf;
            }
        });
        // gridColumnModalClose = () => {
        // }
        _this.gridColumnModalClose = (/**
         * @return {?}
         */
        function () {
            _this.gridColumnModalOpen = !_this.gridColumnModalOpen;
        });
        _this.gridColumnModalVisibilityClose = (/**
         * @return {?}
         */
        function () {
            _this.gridColumnModalVisibilityOpen = !_this.gridColumnModalVisibilityOpen;
        });
        _this.pdfExport = (/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var exportColumnHeaders = _this.getColumnHeaders();
            /** @type {?} */
            var exportData = _this.getData();
            /** @type {?} */
            var docDefinition = _this.prepareAsPdf(exportColumnHeaders, exportData);
            /** @type {?} */
            var isIEOrEdge = /msie\s|trident\/|edge\//i.test(window.navigator.userAgent);
            if (isIEOrEdge) {
                _this.downloadPDF(_this.label, docDefinition);
            }
            else {
                pdfMake.createPdf(docDefinition).open();
            }
        });
        _this.downloadPDF = (/**
         * @param {?} fileName
         * @param {?} docDefinition
         * @return {?}
         */
        function (fileName, docDefinition) {
            /** @type {?} */
            var D = document;
            /** @type {?} */
            var a = D.createElement('a');
            /** @type {?} */
            var strMimeType = 'application/octet-stream;charset=utf-8';
            /** @type {?} */
            var rawFile;
            /** @type {?} */
            var ieVersion;
            ieVersion = /*@cc_on!@*/ false || !!document['documentMode'];
            /** @type {?} */
            var doc = pdfMake.createPdf(docDefinition);
            /** @type {?} */
            var blob;
            doc.getBuffer((/**
             * @param {?} buffer
             * @return {?}
             */
            function (buffer) {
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
                    var frame = D.createElement('iframe');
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
        _this.getColumnHeaders = (/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var headers = [];
            _this.gridOptions.columnDefs.forEach((/**
             * @param {?} gridCol
             * @param {?} index
             * @return {?}
             */
            function (gridCol, index) {
                headers.push({
                    name: gridCol.field,
                    displayName: gridCol.headerName,
                    width: gridCol.width,
                    align: gridCol.type === 'number' ? 'right' : 'left'
                });
            }));
            return headers;
        });
        _this.getData = (/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var data = [];
            _this.gridOptions.rowData.forEach((/**
             * @param {?} row
             * @param {?} index
             * @return {?}
             */
            function (row, index) {
                if (row.exporterEnableExporting !== false) {
                    /** @type {?} */
                    var extractedRow_1 = [];
                    _this.gridOptions.columnDefs.forEach((/**
                     * @param {?} gridCol
                     * @param {?} index
                     * @return {?}
                     */
                    function (gridCol, index) {
                        if ((!gridCol.hide) &&
                            gridCol.exporterSuppressExport !== true) {
                            /** @type {?} */
                            var cellValue = row[gridCol.field];
                            /** @type {?} */
                            var extractedField = {
                                value: _this.exporterFieldCallback(row, gridCol, cellValue)
                            };
                            extractedRow_1.push(extractedField);
                        }
                    }));
                    data.push(extractedRow_1);
                }
            }));
            return data;
        });
        _this.formatRowAsPdf = (/**
         * @return {?}
         */
        function () {
            return (/**
             * @param {?} row
             * @return {?}
             */
            function (row) {
                return row.map(_this.formatFieldAsPdfString);
            });
        });
        _this.prepareAsPdf = (/**
         * @param {?} exportColumnHeaders
         * @param {?} exportData
         * @return {?}
         */
        function (exportColumnHeaders, exportData) {
            /** @type {?} */
            var headerWidths = _this.calculatePdfHeaderWidths(exportColumnHeaders);
            /** @type {?} */
            var headerColumns = exportColumnHeaders.map((/**
             * @param {?} header
             * @return {?}
             */
            function (header) {
                return { text: header.headerName, style: 'tableHeader' };
            }));
            /** @type {?} */
            var stringData = exportData.map(_this.formatRowAsPdf());
            /** @type {?} */
            var allData = [headerColumns].concat(stringData);
            /** @type {?} */
            var docDefinition = {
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
                text: _this.label,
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
        _this.calculatePdfHeaderWidths = (/**
         * @param {?} exportHeaders
         * @return {?}
         */
        function (exportHeaders) {
            /** @type {?} */
            var baseGridWidth = 0;
            exportHeaders.forEach((/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                if (typeof (value.width) === 'number') {
                    baseGridWidth += value.width;
                }
            }));
            /** @type {?} */
            var extraColumns = 0;
            exportHeaders.forEach((/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                if (value.width === '*') {
                    extraColumns += 100;
                }
                if (typeof (value.width) === 'string' && value.width.match(/(\d)*%/)) {
                    // tslint:disable-next-line: radix
                    /** @type {?} */
                    var percent = parseInt(value.width.match(/(\d)*%/)[0]);
                    value.width = baseGridWidth * percent / 100;
                    extraColumns += value.width;
                }
            }));
            /** @type {?} */
            var gridWidth = baseGridWidth + extraColumns;
            return exportHeaders.map((/**
             * @param {?} header
             * @return {?}
             */
            function (header) {
                return header.width === '*' ? header.width : header.width *
                    675 / gridWidth;
            }));
        });
        _this.exporterFieldCallback = (/**
         * @param {?} row
         * @param {?} col
         * @param {?} value
         * @return {?}
         */
        function (row, col, value) {
            if (col.exportToCol && col.exportToCol !== null
                && col.exportToCol !== '') {
                /** @type {?} */
                var val_2 = '';
                col.exportToCol.forEach((/**
                 * @param {?} item
                 * @return {?}
                 */
                function (item) {
                    val_2 += row[item.col] ? row[item.col] + ' ' : '';
                }));
                value = val_2.trim();
            }
            return value;
        });
        _this.formatFieldAsPdfString = (/**
         * @param {?} field
         * @return {?}
         */
        function (field) {
            /** @type {?} */
            var returnVal;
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
        _this.gridUpdateRequestCall = (/**
         * @param {?} request
         * @return {?}
         */
        function (request) {
            _this.gridRequestCall(request);
        });
        _this.gridRequestCall = (/**
         * @param {?} gridRequest
         * @return {?}
         */
        function (gridRequest) {
            _this.watcherSubscription = _this.gridService.getData(gridRequest).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                _this.gridOptions.rowData = response._embedded[_this.node];
                ///this.gridId = response.additionalParams['gridId'];
                _this.gridOptions.api.setRowData(_this.gridOptions.rowData);
                /// this.additionalParams = response.additionalParams;
                ///this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
                _this.changeDetecorRef.markForCheck();
                _this.gridApi.api.sizeColumnsToFit();
                setTimeout((/**
                 * @return {?}
                 */
                function () {
                    _this.gridApi.api.resetRowHeights();
                }), 500);
                _this.watcherSubscription.unsubscribe();
            }));
        });
        _this.nextRecord = (/**
         * @param {?} pageRequest
         * @return {?}
         */
        function (pageRequest) {
            /** @type {?} */
            var filterQuery = new HttpParams();
            // filterQuery = filterQuery.append('PageNumber', pageNumber);
            // filterQuery = filterQuery.append('start', pageNumber);
            /** @type {?} */
            var queryKeys = _this.gridRequest.params ? _this.gridRequest.params.keys() : [];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            function (key) {
                if (((/** @type {?} */ (key)) !== 'start') && ((/** @type {?} */ (key)) !== 'PageNumber')) {
                    /** @type {?} */
                    var value = _this.gridRequest.params.get(key);
                    filterQuery = filterQuery.append(key, value);
                }
            }));
            pageRequest.params = filterQuery;
            _this.gridUpdateRequestCall(pageRequest);
        });
        _this.calcStyle = (/**
         * @param {?=} displayPanelV
         * @return {?}
         */
        function (displayPanelV) {
            if (displayPanelV === void 0) { displayPanelV = true; }
            if (_this.width === 0) {
                _this.width = _this.field.nativeElement.clientWidth;
            }
            /** @type {?} */
            var widthLeft = _this.width - _this.paginatorWidth;
            if (widthLeft < 400) {
                if (!displayPanelV) {
                    _this.searchBoxWidth = _this.width - 100;
                }
                else {
                    _this.searchBoxWidth = 350;
                }
                _this.displayPanel = displayPanelV;
            }
            else {
                _this.searchBoxWidth = widthLeft - 40;
            }
        });
        _this.gridEventCall = (/**
         * @param {?} colDef
         * @param {?} data
         * @param {?} eventType
         * @return {?}
         */
        function (colDef, data, eventType) {
            /** @type {?} */
            var arg = {
                cell: colDef,
                data: data,
                eventtype: EventType.CLICK
            };
            _this.gridEvent.emit(arg);
        });
        return _this;
    }
    /**
     * @return {?}
     */
    GridComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        var _this = this;
        this.resizeService.onResize$
            .pipe(delay(0))
            .subscribe((/**
         * @param {?} x
         * @return {?}
         */
        function (x) {
            if (x > 2) {
                _this.hideGridSection = false;
            }
            else {
                _this.hideGridSection = true;
            }
        }));
        this.gridOptions = this.commonServiceEvent.loadGridOptions(this);
        this.gridService.getState(this.gridStateRequest).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        function (response) {
            _this.gridOptions.columnDefs = JSON.parse(response).columns;
            _this.columnVisibiltyOptions =
                _this.processColumnVisibiltyState(_this.gridOptions.columnDefs);
            if (_this.gridOptions.rowData.length > 0) {
                _this.gridOptions.api.setColumnDefs(_this.gridOptions.columnDefs);
            }
        }));
        this.gridService.getResource(this.respourceAPI).subscribe((/**
         * @param {?} resource
         * @return {?}
         */
        function (resource) {
            _this.resource = resource;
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
        function (gridRequestEvent) {
            switch (gridRequestEvent.eventtype) {
                case EventType.RELOAD:
                    _this.gridRequestCall(gridRequestEvent.gridConfiguration);
                    break;
                default:
                    break;
            }
        }));
    };
    /**
     * @return {?}
     */
    GridComponent.prototype.onScroll = /**
     * @return {?}
     */
    function () {
        console.log('scrolled!!');
    };
    /**
     * @return {?}
     */
    GridComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        this.calcStyle();
        console.log(this.field);
    };
    /**
     * @return {?}
     */
    GridComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () {
        //this.gridid = '';
    };
    /**
     * @param {?} params
     * @return {?}
     */
    GridComponent.prototype.onGridReady = /**
     * @param {?} params
     * @return {?}
     */
    function (params) {
        var _this = this;
        this.gridApi = params.api;
        this.gridColumnApi = params.columnApi;
        this.gridService.getData(this.gridRequest).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        function (response) {
            _this.gridOptions.api.setColumnDefs(_this.gridOptions.columnDefs);
            _this.gridOptions.rowData = response._embedded[_this.node];
            //// this.gridId = (response.additionalParams && response.additionalParams['gridId']) ? response.additionalParams['gridId'] : this.gridId;
            _this.gridOptions.api.setRowData(_this.gridOptions.rowData);
            _this.additionalParams.totalCount = response.total;
            _this.additionalParams.pageSize = response.count;
            _this.links = response._links;
            //// this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
            _this.changeDetecorRef.markForCheck();
            if (_this.sharedParameter && response[_this.sharedParameter]) {
                _this.label = (response[_this.sharedParameter].label) ?
                    response[_this.sharedParameter].label : _this.label;
            }
            params.api.sizeColumnsToFit();
            setTimeout((/**
             * @return {?}
             */
            function () {
                params.api.resetRowHeights();
            }), 500);
        }));
    };
    /**
     * @param {?} column
     * @return {?}
     */
    GridComponent.prototype.columnSelection = /**
     * @param {?} column
     * @return {?}
     */
    function (column) {
        this.gridColumnApi.setColumnVisible(column.field, column.hide);
        column.hide = !column.hide;
    };
    /**
     * @param {?} params
     * @return {?}
     */
    GridComponent.prototype.onFirstDataRendered = /**
     * @param {?} params
     * @return {?}
     */
    function (params) {
        params.api.sizeColumnsToFit();
    };
    /**
     * @param {?} event
     * @return {?}
     */
    GridComponent.prototype.onSelectionChanged = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        /** @type {?} */
        var row = event.api.getSelectedNodes();
        this.commonServiceEvent.gridSelectedRow(row);
        /** @type {?} */
        var arg = {
            eventtype: EventType.SELECTION
        };
        this.gridEvent.emit(arg);
    };
    /**
     * @param {?} column
     * @param {?} key
     * @return {?}
     */
    GridComponent.prototype.pinSelection = /**
     * @param {?} column
     * @param {?} key
     * @return {?}
     */
    function (column, key) {
        this.gridColumnApi.setColumnPinned(column.field, key);
        column.pinned = key;
    };
    /**
     * @param {?} parms
     * @return {?}
     */
    GridComponent.prototype.onFilterChanged = /**
     * @param {?} parms
     * @return {?}
     */
    function (parms) {
        var _this = this;
        if (!this.allowServerSideFilter) {
            return;
        }
        /** @type {?} */
        var filterManager = parms.api.filterManager.allFilters;
        /** @type {?} */
        var columns = Object.keys(filterManager);
        /** @type {?} */
        var filterQuery = new HttpParams();
        if (columns.length > 0) {
            // tslint:disable-next-line: prefer-for-of
            for (var i = 0; i < columns.length; i++) {
                /** @type {?} */
                var filterVal = filterManager[columns[i]].filterPromise.resolution.getModel();
                if (filterVal && filterVal.filter && filterVal.filter !== '') {
                    filterQuery = filterQuery.append(columns[i] + '|^|filter', filterVal.filter);
                }
            }
            /** @type {?} */
            var queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            function (key) {
                if (key.indexOf('|^|filter') < 0) {
                    /** @type {?} */
                    var value = _this.gridRequest.params.get(key);
                    filterQuery = filterQuery.append(key, value);
                }
            }));
            this.gridUpdateRequestCall(this.gridRequest);
        }
    };
    /**
     * @param {?} parms
     * @return {?}
     */
    GridComponent.prototype.onFilterModified = /**
     * @param {?} parms
     * @return {?}
     */
    function (parms) {
    };
    /**
     * @param {?} event
     * @return {?}
     */
    GridComponent.prototype.onColumnResized = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        if (event.finished) {
            this.gridApi.resetRowHeights();
        }
    };
    /**
     * @param {?} parms
     * @return {?}
     */
    GridComponent.prototype.onSortChanged = /**
     * @param {?} parms
     * @return {?}
     */
    function (parms) {
        var _this = this;
        if (!this.allowServerSideSort) {
            return;
        }
        /** @type {?} */
        var sortinManager = parms.api.getSortModel();
        if (sortinManager.length > 0) {
            /** @type {?} */
            var filterQuery_2 = new HttpParams();
            filterQuery_2 = filterQuery_2.append(sortinManager[0].colId + '|^|sort', sortinManager[0].sort);
            /** @type {?} */
            var queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            function (key) {
                if (key.indexOf('|^|sort') < 0) {
                    /** @type {?} */
                    var value = _this.gridRequest.params.get(key);
                    filterQuery_2 = filterQuery_2.append(key, value);
                }
            }));
            this.gridRequest.params = filterQuery_2;
            this.gridUpdateRequestCall(this.gridRequest);
        }
    };
    /**
     * @param {?} colDef
     * @return {?}
     */
    GridComponent.prototype.processColumnVisibiltyState = /**
     * @param {?} colDef
     * @return {?}
     */
    function (colDef) {
        var _this = this;
        /** @type {?} */
        var options = [];
        colDef.forEach((/**
         * @param {?} col
         * @return {?}
         */
        function (col) {
            /** @type {?} */
            var option = { value: '' };
            option.value = col.field,
                option.label = col.headerName;
            if (!col.hide) {
                _this.visibilitySelected.push(col.field);
            }
            options.push(option);
        }));
        return options;
    };
    /**
     * @return {?}
     */
    GridComponent.prototype.generatePdf = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var keysArray = [];
        this.gridOptions.columnDefs.forEach((/**
         * @param {?} column
         * @return {?}
         */
        function (column) {
            keysArray.push(column['field']);
        }));
        /** @type {?} */
        var documentDefinition = {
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
        for (var i = 0; i < this.gridOptions.rowData.length; i++) {
            /** @type {?} */
            var row = [];
            for (var j = 0; j < keysArray.length; j++) {
                /** @type {?} */
                var key = keysArray[j];
                row.push(this.gridOptions.rowData[i][key]);
            }
            documentDefinition.content[0].table.body.push(row);
        }
        //const documentDefinition = { content: 'This is an sample PDF printed with pdfMake' };
        /** @type {?} */
        var tableLayouts = {
            exampleLayout: {
                hLineWidth: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                function (i, node) {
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
                function (i, node) {
                    return (i === 0 || i === node.table.widths.length) ? 2 : 1;
                }),
                hLineColor: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                function (i, node) {
                    return (i === 0 || i === node.table.body.length) ? 'black' : 'gray';
                }),
                paddingLeft: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                function (i, node) {
                    return (i === 0 || i === node.table.widths.length) ? 'black' : 'gray';
                }),
                paddingRight: (/**
                 * @param {?} i
                 * @param {?} node
                 * @return {?}
                 */
                function (i, node) {
                    return (i === node.table.widths.length - 1) ? 0 : 8;
                })
            }
        };
        this.pdfMake.createPdf(documentDefinition, tableLayouts).open();
    };
    GridComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-grid',
                    template: "<div *ngIf=\"!hideGridSection\" class=\"row mb-4\">\r\n  <div class=\"col-12 mb-4\">\r\n    <div class=\"card\">\r\n      <div class=\"card-body\">\r\n        <div class=\"paginator-container\" #assuregrid>\r\n          <div className=\"test-case\" id=\"fillParent-size\" class=\"outer-div\">\r\n            <dxc-box size=\"fillParent\" margin=\"\" padding=\"\">\r\n              <!-- <dxc-box size=\"fitcontent\" margin=\"small\" shadowDepth=2 style=\"background-color: #617888 !Important;\r\n        /* width: 50%; */\r\n        display: flex;\r\n        margin-top: 5px;\r\n        margin-bottom: 5px;\r\n        margin-right: 0px;\">\r\n\r\n      </dxc-box> -->\r\n              <div [style.width.px]=\"searchBoxWidth\">\r\n                <assureclaims-common-search [widthcontent]=\"searchBoxWidth\" [filterList]=\"gridOptions?.columnDefs\"\r\n                  (resultSet)=\"searchCall($event)\" (searchEvent)=\"searchChange($event)\">\r\n                </assureclaims-common-search>\r\n              </div>\r\n              <div [style.width.px]=\"paginatorWidth\">\r\n\r\n                <assureclaims-common-paginator *ngIf=\"allowPaging && displayPanel\"\r\n                  [totalItems]=\"additionalParams.totalCount\" [itemsPerPage]=\"additionalParams.pageSize\"\r\n                  [currentPage]=\"page\" (nextFunction)=\"pagingCall($event,  pagingAction.Next)\"\r\n                  (prevFunction)=\"pagingCall($event, pagingAction.Prev)\"\r\n                  (firstFunction)=\"pagingCall($event,  pagingAction.First)\"\r\n                  (lastFunction)=\"pagingCall($event,  pagingAction.Last)\" [paginationActions]=\"paginationActions\" style=\"display: flex;\r\n      /* width: 40%; */\r\n      margin-top: 7px;\r\n      margin-bottom: 5px;\r\n      margin-right: 0px;\r\n      margin-left: 0; float: right;\">\r\n                </assureclaims-common-paginator>\r\n\r\n              </div>\r\n\r\n              <div [hidden]=\"!displayPanel\" role=\"refresh\" matTooltip=\"resource?.reload\" class=\"bar-icon\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px; position: inherit;\">\r\n                <a target=\"_self\" (click)=\"gridActionChange(gridAction.REFRESH)\">\r\n                  <img mat-button class=\"prefixElement image-icon\" src=\"../assets/images/refresh-black-18dp.svg\" />\r\n                </a>\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"setting\" class=\"bar-icon2\" matTooltip=\"resource?.setting\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px;position: inherit;\">\r\n                <a target=\"_self\" [matMenuTriggerFor]=\"gridaction\">\r\n                  <img mat-button class=\"prefixElement image-icon\" src=\"../assets/images/settings-black-18dp (1).svg\" />\r\n                </a>\r\n                <mat-menu #gridaction=\"matMenu\">\r\n                  <ng-container *ngFor=\"let action of gridActionOptions\">\r\n                    <ng-template *ngIf=\"action.triggerFor;then showBlock; else notShowBlock\">\r\n                    </ng-template>\r\n                    <ng-template #showBlock>\r\n                      <dxc-select (valueChange)=\"visibilityChange($event)\" [(value)]=\"visibilitySelected\"\r\n                        multiple=\"true\" size=\"small\" label=\"\" [options]=\"columnVisibiltyOptions\"></dxc-select>\r\n                    </ng-template>\r\n                    <ng-template #notShowBlock>\r\n                      <span mat-menu-item (click)=\"gridActionChange(action.value)\">\r\n                        <mat-icon aria-hidden=\"false\" aria-label=\"action.label\">{{action.iconName}}</mat-icon>\r\n                        {{action.label}}\r\n                      </span>\r\n                    </ng-template>\r\n                  </ng-container>\r\n                </mat-menu>\r\n              </div>\r\n              <div [hidden]=\"displayPanel\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      margin-top: 20px;position: inherit;\">\r\n                <span (click)=\"openPanel()\">\r\n                  <a target=\"_self\">\r\n                    <span class=\"material-icons\">\r\n                      keyboard_backspace\r\n                    </span>\r\n                  </a>\r\n                </span>\r\n              </div>\r\n            </dxc-box>\r\n          </div>\r\n          <ag-grid-angular #agGrid style=\"width: 100%; height: 400px;\" id=\"myGrid\" class=\"ag-theme-balham\"\r\n            [gridOptions]=\"gridOptions\" (gridReady)=\"onGridReady($event)\" (columnResized)=\"onColumnResized($event)\"\r\n            (filterChanged)=\"onFilterChanged($event)\" (sortChanged)=\"onSortChanged($event)\"\r\n            (filterModified)=\"onFilterModified($event);\" [frameworkComponents]=\"frameworkComponents\"\r\n            [components]=\"components\" (selectionChanged)=\"onSelectionChanged($event)\" [rowSelection]=\"rowSelection\"\r\n            [defaultColDef]=\"defaultColDef\" (firstDataRendered)=\"onFirstDataRendered($event)\" [floatingFilter]=\"false\">\r\n          </ag-grid-angular>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n<div class=\"search-results\" infiniteScroll [infiniteScrollDistance]=\"2\" [infiniteScrollThrottle]=\"50\"\r\n  (scrolled)=\"onScroll()\">\r\n  <mat-card *ngFor=\"let row of gridOptions.rowData;\">\r\n    <mat-card-content>\r\n      <h2 class=\"example-h2\" *ngFor=\"let col of this.gridOptions.columnDefs\">{{col?.headerName}}:\r\n        {{row[col?.headerName]}}</h2>\r\n    </mat-card-content>\r\n  </mat-card>\r\n</div>\r\n\r\n\r\n\r\n\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalVisibilityOpen\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"gridColumnModalVisibilityClose()\">\r\n  <h3 matSubheader>{{resource?.columndisplaylabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columndisplaysave\">\r\n    <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <dxc-checkbox [(checked)]=\"!column.hide\" [label]=\"column.headerName\" labelPosition=\"after\"\r\n        (checkedChange)=\"columnSelection(column)\">\r\n      </dxc-checkbox>\r\n      <mat-label>{{column.headerName}}</mat-label>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalOpen\" isCloseVisible=\"true\" (onCloseClick)=\"gridColumnModalClose()\">\r\n  <h3 matSubheader>{{resource?.columneditlabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columneditsave\">\r\n    <!-- <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a> -->\r\n    <assureclaims-common-button iconname=\"save\" (onclick)=\"saveState()\"></assureclaims-common-button>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <mat-form-field class=\"example-full-width\">\r\n        <mat-label>{{column.headerName}}</mat-label>\r\n        <input matInput placeholder=\"column.headerName\" [(ngModel)]=\"column.headerName\" (blur)=\"onHeaderChange(column)\">\r\n      </mat-form-field>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n",
                    changeDetection: ChangeDetectionStrategy.OnPush,
                    styles: [".outer-div{background-color:#fff!important}.box-height{height:50px}.search-box{background-color:#617888!important;margin:2px}.paginator{float:right;position:absolute;right:4%}.bar-icon{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:4%;top:3%}.bar-icon2{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:2%;top:3%}.image-icon{display:block;margin-left:18px}dxc-paginator::ng-deep .paginator-container{display:-webkit-box;display:flex;height:50px;background-color:#d1d9e0!important}dxc-paginator::ng-deep .paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}dxc-paginator::ng-deep .labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:12px}dxc-paginator::ng-deep .mat-flat-button{padding:8px;min-width:calc(100% - 22px);border-radius:4px;width:100%;line-height:14px;font-size:8px;font-weight:500;white-space:normal;letter-spacing:1px}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}.nameSearch{width:100%;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;background:0 0;outline:initial!important;border-radius:15px;line-height:1;border:1px solid #8f8f8f;color:#3a3a3a;height:initial}.card{border:initial;background:#fff;border-radius:.75rem;box-shadow:0 1px 15px rgba(0,0,0,.04),0 1px 6px rgba(0,0,0,.04)}.buttonHover{background-color:rgba(60,64,67,.08);border-radius:50%;padding:8px;outline:0}.numbers{background-color:rgba(60,64,67,.08);border-radius:4px;height:36px;min-width:80px;outline:0}"]
                }] }
    ];
    /** @nocollapse */
    GridComponent.ctorParameters = function () { return [
        { type: GridService },
        { type: Helper },
        { type: ResizeService },
        { type: ChangeDetectorRef }
    ]; };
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
    return GridComponent;
}(BaseComponent));
export { GridComponent };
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
    var eDiv = document.createElement('div');
    eDiv.innerHTML = '<span class="my-css-class"><b><a class="btn-simple">' + params.data[params.colDef.field] + '</a ></b></span>';
    /** @type {?} */
    var eButton = eDiv.querySelectorAll('.btn-simple')[0];
    eButton.addEventListener('click', (/**
     * @return {?}
     */
    function () {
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
    var colDef = Immutable.List([]);
    var _loop_1 = function (i) {
        /** @type {?} */
        var column = originalColumnState.filter((/**
         * @param {?} x
         * @return {?}
         */
        function (x) { return x.field === columnState[i].colId; }))[0];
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
    };
    for (var i = 0; i < columnState.length; i++) {
        _loop_1(i);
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
        var val_3 = '';
        params.column.colDef.exportToCol.forEach((/**
         * @param {?} column
         * @return {?}
         */
        function (column) {
            val_3 += params.node.data[column.name] ? params.node.data[column.name] : '';
        }));
        return val_3;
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
    var displayedColumns = params.columnApi.getAllDisplayedColumns();
    /** @type {?} */
    var thisIsFirstColumn = displayedColumns[0] === params.column;
    return thisIsFirstColumn;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9ncmlkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDM0QsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGNBQWMsQ0FBQztBQUM1QyxPQUFPLEVBQ0wsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUM5Qyx1QkFBdUIsRUFBRSxpQkFBaUIsRUFBc0IsU0FBUyxFQUFFLFVBQVUsRUFDdEYsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxLQUFLLFNBQVMsTUFBTSxXQUFXLENBQUM7QUFFdkMsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLFlBQVksQ0FBQztBQUNwQyxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sa0NBQWtDLENBQUM7QUFDL0QsT0FBTyxFQUNVLFNBQVMsRUFDYixnQkFBZ0IsRUFDNUIsTUFBTSw4QkFBOEIsQ0FBQztBQUN0QyxPQUFPLEVBQVksT0FBTyxFQUFnQyxNQUFNLDBDQUEwQyxDQUFDO0FBQzNHLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQztBQUVuRCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFFbEQsT0FBTyxFQUFFLE9BQU8sRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBQ25FLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLE1BQU0sb0JBQW9CLENBQUM7QUFDeEQsT0FBTyxPQUFPLE1BQU0sdUJBQXVCLENBQUM7QUFDNUMsT0FBTyxRQUFRLE1BQU0seUJBQXlCLENBQUM7QUFDL0MsT0FBTyxDQUFDLEdBQUcsR0FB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QUFNO0lBQzVCLElBQUksTUFBTSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUMsV0FBVyxFQUFFOztZQUNoQyxLQUFHLEdBQUcsRUFBRTtRQUNaLE1BQU0sQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLFdBQVcsQ0FBQyxPQUFPOzs7O1FBQUMsVUFBQyxNQUFNO1lBQzlDLEtBQUcsSUFBSSxNQUFNLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsRUFBRSxDQUFDO1FBQzVFLENBQUMsRUFBQyxDQUFDO1FBQ0gsT0FBTyxLQUFHLENBQUM7S0FDWjtTQUFNO1FBQ0wsT0FBTyxNQUFNLENBQUMsS0FBSyxDQUFDO0tBQ3JCO0FBQ0gsQ0FBQzs7Ozs7QUFFRCxTQUFTLGFBQWEsQ0FBQyxNQUFNOztRQUNyQixnQkFBZ0IsR0FBRyxNQUFNLENBQUMsU0FBUyxDQUFDLHNCQUFzQixFQUFFOztRQUM1RCxpQkFBaUIsR0FBRyxnQkFBZ0IsQ0FBQyxDQUFDLENBQUMsS0FBSyxNQUFNLENBQUMsTUFBTTtJQUMvRCxPQUFPLGlCQUFpQixDQUFDO0FBQzNCLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBSZXNpemVTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zaXplLWRldGVjdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBQYWdpbmdBY3Rpb24gfSBmcm9tICcuL2dyaWRhY3Rpb24nO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsXHJcbiAgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksIENoYW5nZURldGVjdG9yUmVmLCBPbkNoYW5nZXMsIERvQ2hlY2ssIFZpZXdDaGlsZCwgRWxlbWVudFJlZiwgQWZ0ZXJWaWV3SW5pdFxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgKiBhcyBJbW11dGFibGUgZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgU3Vic2NyaXB0aW9uIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IHNhdmVBcyB9IGZyb20gJ2ZpbGUtc2F2ZXInO1xyXG5pbXBvcnQgeyBHcmlkU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2dyaWQvZ3JpZC5zZXJ2aWNlJztcclxuaW1wb3J0IHtcclxuICBJRXZlbnRSZXF1ZXN0LCBFdmVudFR5cGUsIElFdmVudFJlc3BvbnNlLFxyXG4gIElSZXNvdXJjZSwgUm93U2VsZWN0aW9uVHlwZVxyXG59IGZyb20gJy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCwgSVJlc3BvbnNlLCBJQWRkaXRpb25hbFBhcmFtcyB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDZWxscmVuZGVyQ29tcG9uZW50IH0gZnJvbSAnLi9jZWxscmVuZGVyL2NlbGxyZW5kZXIuY29tcG9uZW50JztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEdyaWRPcHRpb25zLCBDb2xEZWYsIE1vZHVsZSB9IGZyb20gJ2FnLWdyaWQtY29tbXVuaXR5JztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSUZpbHRlciB9IGZyb20gJy4uL3NlYXJjaC9zZWFyY2guY29tcG9uZW50JztcclxuaW1wb3J0IHsgRUFjdGlvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBncmlkYWN0aW9uLCBBY3Rpb24gfSBmcm9tICcuLi9ncmlkL2dyaWRhY3Rpb24nO1xyXG5pbXBvcnQgcGRmTWFrZSBmcm9tICdwZGZtYWtlL2J1aWxkL3BkZm1ha2UnO1xyXG5pbXBvcnQgcGRmRm9udHMgZnJvbSAncGRmbWFrZS9idWlsZC92ZnNfZm9udHMnO1xyXG5wZGZNYWtlLnZmcyA9IHBkZkZvbnRzLnBkZk1ha2UudmZzO1xyXG5pbXBvcnQgKiBhcyBYTFNYIGZyb20gJ3hsc3gnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IGRlbGF5IH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLWdyaWQnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9ncmlkLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9ncmlkLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2hcclxufSlcclxuZXhwb3J0IGNsYXNzIEdyaWRDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHMgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQFZpZXdDaGlsZCgnYXNzdXJlZ3JpZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcclxuXHJcbiAgZ3JpZEFwaTtcclxuICBncmlkQ29sdW1uQXBpO1xyXG4gIHBhZ2UgPSAxO1xyXG4gIGZyYW1ld29ya0NvbXBvbmVudHMgPSB7IGNlbGxSZW5kZXJlcjogQ2VsbHJlbmRlckNvbXBvbmVudCB9O1xyXG4gIGNvbXBvbmVudHMgPSB7IHNpbXBsZUNlbGxSZW5kZXJlcjogU2ltcGxlQ2VsbFJlbmRlcmVyIH07XHJcbiAgc2hvd21lbnUgPSBmYWxzZTtcclxuICB0b2dnbGUgPSBJbW11dGFibGUuTWFwKHt9KTtcclxuICBncmlkT3B0aW9uczogR3JpZE9wdGlvbnM7XHJcbiAgcHJpdmF0ZSB3YXRjaGVyU3Vic2NyaXB0aW9uO1xyXG4gIGdyaWRFdmVudFN1YnNjcmlwdGlvbjogU3Vic2NyaXB0aW9uO1xyXG4gIGFkZGl0aW9uYWxQYXJhbXM6IElBZGRpdGlvbmFsUGFyYW1zID0geyBncmlkSWQ6ICcnLCB0b3RhbENvdW50OiAtMSwgcGFnZVNpemU6IDAgfTtcclxuICBjaGVja2VkID0gdHJ1ZTtcclxuICBwYWdpbmF0aW9uQWN0aW9uczogQXJyYXk8c3RyaW5nPiA9IFsncHJldicsICduZXh0JywgJ2ZpcnN0JywgJ2xhc3QnXTtcclxuICB2aXNpYmlsaXR5U2VsZWN0ZWQgPSBbXTtcclxuICBhY3Rpb25TZWxlY3RlZCA9ICcnO1xyXG4gIGNvbHVtblZpc2liaWx0eU9wdGlvbnM6IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfVtdO1xyXG4gIGdyaWRBY3Rpb25PcHRpb25zID0gZ3JpZGFjdGlvbjtcclxuICBncmlkQ29sdW1uTW9kYWxPcGVuID0gZmFsc2U7XHJcbiAgZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSBmYWxzZTtcclxuICBncmlkQWN0aW9uID0gQWN0aW9uO1xyXG4gIHBkZk1ha2UgPSBwZGZNYWtlO1xyXG4gIHJlc291cmNlOiBJUmVzb3VyY2U7XHJcbiAgc2VhcmNoQm94V2lkdGggPSAwO1xyXG4gIHBhZ2luYXRvcldpZHRoID0gMzUwO1xyXG4gIGRlZmF1bHRDb2xEZWY7XHJcbiAgZGlzcGxheVBhbmVsID0gdHJ1ZTtcclxuICBsaW5rczogYW55O1xyXG4gIGhpZGVHcmlkU2VjdGlvbiA9IGZhbHNlO1xyXG4gIHBhZ2luZ0FjdGlvbiA9IFBhZ2luZ0FjdGlvbjtcclxuICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLWlucHV0LXJlbmFtZVxyXG4gIEBJbnB1dCgnZ3JpZGlkJykgZ3JpZElkOiBzdHJpbmc7XHJcbiAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1pbnB1dC1yZW5hbWVcclxuICBASW5wdXQoJ2dyaWRyZXF1ZXN0JykgZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncmVzb3VyY2UnKSByZXNwb3VyY2VBUEk6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JpZHN0YXRlcmVxdWVzdCcpIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncGFnaW5nJykgYWxsb3dQYWdpbmcgPSBmYWxzZTtcclxuICBASW5wdXQoJ3NlcnZlcnNpZGVmaWx0ZXInKSBhbGxvd1NlcnZlclNpZGVGaWx0ZXIgPSBmYWxzZTtcclxuICBASW5wdXQoJ2NsaWVudHNpZGVmaWx0ZXInKSBhbGxvd0NsZWludFNpZGVGaWx0ZXIgPSBmYWxzZTtcclxuICBASW5wdXQoJ3NlcnZlcnNpZGVzb3J0JykgYWxsb3dTZXJ2ZXJTaWRlU29ydCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnY2xpZW50c2lkZXNvcnQnKSBhbGxvd0NsaWVudFNpZGVTb3J0ID0gZmFsc2U7XHJcbiAgQElucHV0KCdhbGxvd3Jvd3NlbGVjdGlvbicpIGFsbG93Um93U2VsZWN0aW9uID0gZmFsc2U7XHJcbiAgQElucHV0KCdyb3dzZWxlY3Rpb24nKSByb3dTZWxlY3Rpb24gPSBSb3dTZWxlY3Rpb25UeXBlLlNJTkdMRTtcclxuICBASW5wdXQoJ3dpZHRoJykgd2lkdGggPSAwO1xyXG4gIEBJbnB1dCgnbGFiZWwnKSBsYWJlbCA9ICcnO1xyXG4gIEBJbnB1dCgnc2hhcmVkcGFyYW1ldGVyJykgc2hhcmVkUGFyYW1ldGVyID0gJyc7XHJcbiAgQElucHV0KCkgbm9kZSA9ICcnO1xyXG4gIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tb3V0cHV0LXJlbmFtZVxyXG4gIEBPdXRwdXQoJ2dyaWRFdmVudCcpIGdyaWRFdmVudDogRXZlbnRFbWl0dGVyPElFdmVudFJlc3BvbnNlPiA9IG5ldyBFdmVudEVtaXR0ZXI8SUV2ZW50UmVzcG9uc2U+KCk7XHJcbiAgaW5wdXRWYWx1ZSA9ICcnO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgZ3JpZFNlcnZpY2U6IEdyaWRTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb21tb25TZXJ2aWNlRXZlbnQ6IEhlbHBlcixcclxuICAgIHByaXZhdGUgcmVzaXplU2VydmljZTogUmVzaXplU2VydmljZSxcclxuICAgIHByaXZhdGUgY2hhbmdlRGV0ZWNvclJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMucmVzaXplU2VydmljZS5vblJlc2l6ZSRcclxuICAgICAgLnBpcGUoZGVsYXkoMCkpXHJcbiAgICAgIC5zdWJzY3JpYmUoeCA9PiB7XHJcbiAgICAgICAgaWYgKHggPiAyKSB7XHJcbiAgICAgICAgICB0aGlzLmhpZGVHcmlkU2VjdGlvbiA9IGZhbHNlO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICB0aGlzLmhpZGVHcmlkU2VjdGlvbiA9IHRydWU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMgPSB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5sb2FkR3JpZE9wdGlvbnModGhpcyk7XHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLmdldFN0YXRlKHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMgPSBKU09OLnBhcnNlKHJlc3BvbnNlKS5jb2x1bW5zO1xyXG4gICAgICB0aGlzLmNvbHVtblZpc2liaWx0eU9wdGlvbnMgPVxyXG4gICAgICAgIHRoaXMucHJvY2Vzc0NvbHVtblZpc2liaWx0eVN0YXRlKHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyk7XHJcbiAgICAgIGlmICh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldENvbHVtbkRlZnModGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzKTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgdGhpcy5ncmlkU2VydmljZS5nZXRSZXNvdXJjZSh0aGlzLnJlc3BvdXJjZUFQSSkuc3Vic2NyaWJlKChyZXNvdXJjZTogSVJlc291cmNlKSA9PiB7XHJcbiAgICAgIHRoaXMucmVzb3VyY2UgPSByZXNvdXJjZTtcclxuICAgIH0pO1xyXG5cclxuICAgIGlmICh0aGlzLmFsbG93Um93U2VsZWN0aW9uKSB7XHJcbiAgICAgIHRoaXMuZGVmYXVsdENvbERlZiA9IHtcclxuICAgICAgICBoZWFkZXJDaGVja2JveFNlbGVjdGlvbjogaXNGaXJzdENvbHVtbixcclxuICAgICAgICBjaGVja2JveFNlbGVjdGlvbjogaXNGaXJzdENvbHVtbixcclxuICAgICAgfTtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmdyaWRFdmVudFN1YnNjcmlwdGlvbiA9IHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRFdmVudFxyXG4gICAgICAuc3Vic2NyaWJlKChncmlkUmVxdWVzdEV2ZW50OiBJRXZlbnRSZXF1ZXN0KSA9PiB7XHJcbiAgICAgICAgc3dpdGNoIChncmlkUmVxdWVzdEV2ZW50LmV2ZW50dHlwZSkge1xyXG4gICAgICAgICAgY2FzZSBFdmVudFR5cGUuUkVMT0FEOlxyXG4gICAgICAgICAgICB0aGlzLmdyaWRSZXF1ZXN0Q2FsbChncmlkUmVxdWVzdEV2ZW50LmdyaWRDb25maWd1cmF0aW9uKTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgb25TY3JvbGwoKSB7XHJcbiAgICBjb25zb2xlLmxvZygnc2Nyb2xsZWQhIScpO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCkge1xyXG4gICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIGNvbnNvbGUubG9nKHRoaXMuZmllbGQpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoKTogdm9pZCB7XHJcbiAgICAvL3RoaXMuZ3JpZGlkID0gJyc7XHJcbiAgfVxyXG4gIHNlYXJjaENoYW5nZSA9IChhY3Rpb24pID0+IHtcclxuICAgIHN3aXRjaCAoYWN0aW9uKSB7XHJcbiAgICAgIGNhc2UgRUFjdGlvbi5GT0NVUzpcclxuICAgICAgICB0aGlzLmNhbGNTdHlsZShmYWxzZSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcGVuUGFuZWwgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmNhbGNTdHlsZSh0cnVlKTtcclxuICB9XHJcblxyXG4gIG9uR3JpZFJlYWR5KHBhcmFtcykge1xyXG4gICAgdGhpcy5ncmlkQXBpID0gcGFyYW1zLmFwaTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaSA9IHBhcmFtcy5jb2x1bW5BcGk7XHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLmdldERhdGEodGhpcy5ncmlkUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRDb2x1bW5EZWZzKHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyk7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdO1xyXG4gICAgICAvLy8vIHRoaXMuZ3JpZElkID0gKHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXMgJiYgcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtc1snZ3JpZElkJ10pID8gcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtc1snZ3JpZElkJ10gOiB0aGlzLmdyaWRJZDtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Um93RGF0YSh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEpO1xyXG4gICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMudG90YWxDb3VudCA9IHJlc3BvbnNlLnRvdGFsO1xyXG4gICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMucGFnZVNpemUgPSByZXNwb25zZS5jb3VudDtcclxuICAgICAgdGhpcy5saW5rcyA9IHJlc3BvbnNlLl9saW5rcztcclxuICAgICAgLy8vLyB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkQWRkaXRvbmFsUGFyYW1zKHRoaXMuZ3JpZElkLCByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zKTtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICBpZiAodGhpcy5zaGFyZWRQYXJhbWV0ZXIgJiYgcmVzcG9uc2VbdGhpcy5zaGFyZWRQYXJhbWV0ZXJdKSB7XHJcbiAgICAgICAgdGhpcy5sYWJlbCA9IChyZXNwb25zZVt0aGlzLnNoYXJlZFBhcmFtZXRlcl0ubGFiZWwpID9cclxuICAgICAgICAgIHJlc3BvbnNlW3RoaXMuc2hhcmVkUGFyYW1ldGVyXS5sYWJlbCA6IHRoaXMubGFiZWw7XHJcbiAgICAgIH1cclxuICAgICAgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KCk7XHJcbiAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgIHBhcmFtcy5hcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICAgIH0sIDUwMCk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG5cclxuICBjb2x1bW5TZWxlY3Rpb24oY29sdW1uOiBhbnkpIHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5WaXNpYmxlKGNvbHVtbi5maWVsZCwgY29sdW1uLmhpZGUpO1xyXG4gICAgY29sdW1uLmhpZGUgPSAhY29sdW1uLmhpZGU7XHJcbiAgfVxyXG5cclxuICBzYXZlU3RhdGUgPSAoKSA9PiB7XHJcbiAgICBjb25zdCBjb2x1bW5TdGF0ZSA9IHRoaXMuZ3JpZENvbHVtbkFwaS5nZXRDb2x1bW5TdGF0ZSgpO1xyXG4gICAgY29uc3Qgc29ydFN0YXRlID0gdGhpcy5ncmlkQXBpLmdldFNvcnRNb2RlbCgpO1xyXG4gICAgY29uc3Qgb3JpZ2luYWxDb2x1bW5TdGF0ZSA9IHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcztcclxuXHJcbiAgICBsZXQgY29sRGVmID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgY29sRGVmID0gYnVpbGRDb2x1bW5TdGF0ZShvcmlnaW5hbENvbHVtblN0YXRlLCBjb2x1bW5TdGF0ZSwgc29ydFN0YXRlKTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2Uuc2F2ZVN0YXRlKGNvbERlZi50b0FycmF5KCksIHRoaXMuZ3JpZElkKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGNvbnNvbGUubG9nKHJlc3BvbnNlKTtcclxuICAgIH0pO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblN0YXRlKGNvbERlZik7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuID0gZmFsc2U7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW4gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIG9uRmlyc3REYXRhUmVuZGVyZWQocGFyYW1zKSB7XHJcbiAgICBwYXJhbXMuYXBpLnNpemVDb2x1bW5zVG9GaXQoKTtcclxuICB9XHJcbiAgb25TZWxlY3Rpb25DaGFuZ2VkKGV2ZW50KSB7XHJcbiAgICBjb25zdCByb3cgPSBldmVudC5hcGkuZ2V0U2VsZWN0ZWROb2RlcygpO1xyXG4gICAgdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZFNlbGVjdGVkUm93KHJvdyk7XHJcbiAgICBjb25zdCBhcmcgPSB7XHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLlNFTEVDVElPTlxyXG4gICAgfTtcclxuICAgIHRoaXMuZ3JpZEV2ZW50LmVtaXQoYXJnKTtcclxuICB9XHJcblxyXG4gIHJlc3RvcmVzdGF0ZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UucmVzdG9yZVN0YXRlKHRoaXMuZ3JpZElkKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGNvbnN0IGdyaWRDb250ZXh0TWVudSA9IEltbXV0YWJsZS5NYXAoSlNPTi5wYXJzZShyZXNwb25zZSkpO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMgPSBKU09OLnBhcnNlKHJlc3BvbnNlKS5jb2x1bW5zO1xyXG4gICAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uU3RhdGUoSlNPTi5wYXJzZShyZXNwb25zZSkuY29sdW1ucyk7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcGluU2VsZWN0aW9uKGNvbHVtbjogYW55LCBrZXkpIHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5QaW5uZWQoY29sdW1uLmZpZWxkLCBrZXkpO1xyXG4gICAgY29sdW1uLnBpbm5lZCA9IGtleTtcclxuICB9XHJcblxyXG4gIG9uSGVhZGVyQ2hhbmdlID0gKGNvbHVtbjogYW55KSA9PiB7XHJcbiAgICBjb25zdCBjb2wgPSB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkFwaS5nZXRDb2x1bW4oY29sdW1uLmNvbElkKTtcclxuXHJcbiAgICAvLyBvYnRhaW4gdGhlIGNvbHVtbiBkZWZpbml0aW9uIGZyb20gdGhlIGNvbHVtblxyXG4gICAgY29uc3QgY29sRGVmID0gY29sLmdldENvbERlZigpO1xyXG5cclxuICAgIC8vIHVwZGF0ZSB0aGUgaGVhZGVyIG5hbWVcclxuICAgIGNvbERlZi5oZWFkZXJOYW1lID0gY29sdW1uLmhlYWRlck5hbWU7XHJcblxyXG4gICAgLy8gdGhlIGNvbHVtbiBpcyBub3cgdXBkYXRlZC4gdG8gcmVmbGVjdCB0aGUgaGVhZGVyIGNoYW5nZSwgZ2V0IHRoZSBncmlkIHJlZnJlc2ggdGhlIGhlYWRlclxyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkucmVmcmVzaEhlYWRlcigpO1xyXG4gIH1cclxuXHJcbiAgb25GaWx0ZXJDaGFuZ2VkKHBhcm1zKSB7XHJcbiAgICBpZiAoIXRoaXMuYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyKSB7XHJcbiAgICAgIHJldHVybjtcclxuICAgIH1cclxuICAgIGNvbnN0IGZpbHRlck1hbmFnZXIgPSBwYXJtcy5hcGkuZmlsdGVyTWFuYWdlci5hbGxGaWx0ZXJzO1xyXG4gICAgY29uc3QgY29sdW1uczogQXJyYXk8c3RyaW5nPiA9IE9iamVjdC5rZXlzKGZpbHRlck1hbmFnZXIpO1xyXG4gICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIGlmIChjb2x1bW5zLmxlbmd0aCA+IDApIHtcclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY29sdW1ucy5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNvbnN0IGZpbHRlclZhbCA9IGZpbHRlck1hbmFnZXJbY29sdW1uc1tpXV0uZmlsdGVyUHJvbWlzZS5yZXNvbHV0aW9uLmdldE1vZGVsKCk7XHJcbiAgICAgICAgaWYgKGZpbHRlclZhbCAmJiBmaWx0ZXJWYWwuZmlsdGVyICYmIGZpbHRlclZhbC5maWx0ZXIgIT09ICcnKSB7XHJcbiAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChjb2x1bW5zW2ldICsgJ3xefGZpbHRlcicsIGZpbHRlclZhbC5maWx0ZXIpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG5cclxuICAgICAgY29uc3QgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgICAgcXVlcnlLZXlzLmZvckVhY2goKGtleSkgPT4ge1xyXG4gICAgICAgIGlmIChrZXkuaW5kZXhPZignfF58ZmlsdGVyJykgPCAwKSB7XHJcbiAgICAgICAgICBjb25zdCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpO1xyXG4gICAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvbkZpbHRlck1vZGlmaWVkKHBhcm1zKSB7XHJcbiAgfVxyXG5cclxuICBvbkNvbHVtblJlc2l6ZWQoZXZlbnQpIHtcclxuICAgIGlmIChldmVudC5maW5pc2hlZCkge1xyXG4gICAgICB0aGlzLmdyaWRBcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvblNvcnRDaGFuZ2VkKHBhcm1zKSB7XHJcbiAgICBpZiAoIXRoaXMuYWxsb3dTZXJ2ZXJTaWRlU29ydCkge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcbiAgICBjb25zdCBzb3J0aW5NYW5hZ2VyID0gcGFybXMuYXBpLmdldFNvcnRNb2RlbCgpO1xyXG4gICAgaWYgKHNvcnRpbk1hbmFnZXIubGVuZ3RoID4gMCkge1xyXG4gICAgICBsZXQgZmlsdGVyUXVlcnkgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChzb3J0aW5NYW5hZ2VyWzBdLmNvbElkICsgJ3xefHNvcnQnLCBzb3J0aW5NYW5hZ2VyWzBdLnNvcnQpO1xyXG4gICAgICBjb25zdCBxdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG4gICAgICBxdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgICAgaWYgKGtleS5pbmRleE9mKCd8Xnxzb3J0JykgPCAwKSB7XHJcbiAgICAgICAgICBjb25zdCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpO1xyXG4gICAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPSBmaWx0ZXJRdWVyeTtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwYWdpbmdDYWxsID0gKHBhZ2VOdW1iZXI6IG51bWJlciwgYWN0aW9uOiBQYWdpbmdBY3Rpb24pID0+IHtcclxuICAgIGxldCByZWNvcmRGZXRjaExpbms6IElSZXF1ZXN0ID0ge1xyXG4gICAgICB1cmw6ICcnLFxyXG4gICAgICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG4gICAgfVxyXG4gICAgc3dpdGNoIChhY3Rpb24pIHtcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5GaXJzdDpcclxuICAgICAgICByZWNvcmRGZXRjaExpbmsudXJsID0gdGhpcy5saW5rcy5maXJzdC5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLk5leHQ6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MubmV4dC5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLlByZXY6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MucHJldi5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLkxhc3Q6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MubGFzdC5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChyZWNvcmRGZXRjaExpbmsudXJsID09PSBudWxsKSB7XHJcbiAgICAgIHJldHVybjtcclxuICAgIH1cclxuICAgIHRoaXMucGFnZSA9IHBhZ2VOdW1iZXI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gcmVjb3JkRmV0Y2hMaW5rO1xyXG4gICAgdGhpcy5uZXh0UmVjb3JkKHRoaXMuZ3JpZFJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoQ2FsbCA9IChzZWFyY2hDcml0ZXJpYTogQXJyYXk8SUZpbHRlcj4pID0+IHtcclxuICAgIGlmICh0aGlzLmFsbG93Q2xlaW50U2lkZUZpbHRlcikge1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRGaWx0ZXJNb2RlbChudWxsKTtcclxuICAgICAgc2VhcmNoQ3JpdGVyaWEuZm9yRWFjaCgoY29sOiBJRmlsdGVyKSA9PiB7XHJcbiAgICAgICAgY29uc3QgZmlsdGVySW5zdGFuY2UgPSB0aGlzLmdyaWRBcGkuZ2V0RmlsdGVySW5zdGFuY2UoY29sLmZpZWxkKTtcclxuICAgICAgICBzd2l0Y2ggKGNvbC50eXBlKSB7XHJcbiAgICAgICAgICBjYXNlICdzdHJpbmcnOlxyXG4gICAgICAgICAgICBmaWx0ZXJJbnN0YW5jZS5zZXRNb2RlbCh7IHR5cGU6ICdjb25zdGFpbnMnLCBmaWx0ZXI6IGNvbC52YWx1ZSB9KTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICdudW1iZXInOlxyXG4gICAgICAgICAgICBmaWx0ZXJJbnN0YW5jZS5zZXRNb2RlbCh7IHR5cGU6ICdlcXVhbHMnLCBmaWx0ZXI6IGNvbC52YWx1ZSB9KTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgICBmaWx0ZXJJbnN0YW5jZS5zZXRNb2RlbCh7IHR5cGU6ICdjb25zdGFpbnMnLCBmaWx0ZXI6IGNvbC52YWx1ZSB9KTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGZpbHRlckluc3RhbmNlLmFwcGx5TW9kZWwoKTtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZ3JpZEFwaS5vbkZpbHRlckNoYW5nZWQoKTtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5hbGxvd1NlcnZlclNpZGVGaWx0ZXIpIHtcclxuICAgICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgICAgaWYgKHNlYXJjaENyaXRlcmlhLmxlbmd0aCA+IDApIHtcclxuICAgICAgICBzZWFyY2hDcml0ZXJpYS5mb3JFYWNoKGZpbHRlciA9PiB7XHJcbiAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChmaWx0ZXIuZmllbGQgKyAnfF58ZmlsdGVyJywgZmlsdGVyLnZhbHVlKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgICBjb25zdCBxdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG4gICAgICBxdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgICAgaWYgKGtleS5pbmRleE9mKCd8XnxmaWx0ZXInKSA8IDApIHtcclxuICAgICAgICAgIGNvbnN0IHZhbHVlID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSk7XHJcbiAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChrZXksIHZhbHVlKTtcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG5cclxuICAgICAgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPSBmaWx0ZXJRdWVyeTtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuXHJcbiAgdmlzaWJpbGl0eUNoYW5nZSA9IChmaWVsZHM6IEFycmF5PHN0cmluZz4pID0+IHtcclxuICAgIHRoaXMuY29sdW1uVmlzaWJpbHR5T3B0aW9ucy5mb3JFYWNoKChmaWVsZCkgPT4ge1xyXG4gICAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uVmlzaWJsZShmaWVsZC52YWx1ZSwgIShmaWVsZHMuaW5kZXhPZihmaWVsZC52YWx1ZSkgPCAwKSk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIGdyaWRBY3Rpb25DaGFuZ2UgPSAoYWN0aW9uKSA9PiB7XHJcbiAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IHJhZGl4XHJcbiAgICBzd2l0Y2ggKHBhcnNlSW50KGFjdGlvbikpIHtcclxuICAgICAgY2FzZSBBY3Rpb24uU0FWRTpcclxuICAgICAgICB0aGlzLnNhdmVTdGF0ZSgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5SRUZSRVNIOlxyXG4gICAgICAgIHRoaXMuZ3JpZFJlcXVlc3RDYWxsKHRoaXMuZ3JpZFJlcXVlc3QpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5FWENFTDpcclxuICAgICAgICAvLyBjb25zdCBwYXJhbXMgPSB7IHByb2Nlc3NDZWxsQ2FsbGJhY2s6IGV4cG9ydFRvQ29sdW1uIH07XHJcbiAgICAgICAgLy8gdGhpcy5ncmlkQXBpLmV4cG9ydERhdGFBc0NzdihwYXJhbXMpO1xyXG4gICAgICAgIHRoaXMuZXhwb3J0WExTWCgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5QREY6XHJcbiAgICAgICAgLy8vL3RoaXMuZ2VuZXJhdGVQZGYoKTtcclxuICAgICAgICB0aGlzLnBkZkV4cG9ydCgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5SRVNUT1JFOlxyXG4gICAgICAgIHRoaXMucmVzdG9yZXN0YXRlKCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLkVESVQ6XHJcbiAgICAgICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuID0gdHJ1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uVklTSUJJTFRZOlxyXG4gICAgICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSB0cnVlO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5hY3Rpb25TZWxlY3RlZCA9ICcnO1xyXG4gIH1cclxuXHJcbiAgcHJvY2Vzc0NvbHVtblZpc2liaWx0eVN0YXRlKGNvbERlZjogQXJyYXk8Q29sRGVmPikge1xyXG4gICAgY29uc3Qgb3B0aW9uczogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9W10gPSBbXTtcclxuICAgIGNvbERlZi5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgY29uc3Qgb3B0aW9uOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH0gPSB7IHZhbHVlOiAnJyB9O1xyXG4gICAgICBvcHRpb24udmFsdWUgPSBjb2wuZmllbGQsXHJcbiAgICAgICAgb3B0aW9uLmxhYmVsID0gY29sLmhlYWRlck5hbWU7XHJcbiAgICAgIGlmICghY29sLmhpZGUpIHtcclxuICAgICAgICB0aGlzLnZpc2liaWxpdHlTZWxlY3RlZC5wdXNoKGNvbC5maWVsZCk7XHJcbiAgICAgIH1cclxuICAgICAgb3B0aW9ucy5wdXNoKG9wdGlvbik7XHJcbiAgICB9XHJcbiAgICApO1xyXG4gICAgcmV0dXJuIG9wdGlvbnM7XHJcbiAgfVxyXG5cclxuXHJcbiAgZXhwb3J0WExTWCA9ICgpID0+IHtcclxuICAgIGNvbnN0IGRhdGEgPSBbXHJcbiAgICAgIFtdIC8vIGhlYWRlciByb3dcclxuICAgIF07XHJcbiAgICBjb25zdCByb3dzID0gdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhO1xyXG4gICAgY29uc3Qgc2hlZXQgPSB7fTtcclxuICAgIGxldCBqID0gMDtcclxuICAgIGNvbnN0IGNvbHVtbnMgPSB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnM7XHJcbiAgICBjb25zdCBsZWZ0Q29sID0gW107XHJcbiAgICBjb25zdCBtaWRDb2wgPSBbXTtcclxuICAgIGNvbnN0IHJpZ2h0Q29sID0gW107XHJcbiAgICBjb2x1bW5zLmZvckVhY2goKGNvbDogYW55KSA9PiB7XHJcbiAgICAgIGlmICgoY29sLmhlYWRlck5hbWUpICYmIChjb2wuaGVhZGVyTmFtZSAhPT0gJycpKSB7XHJcbiAgICAgICAgaWYgKGNvbC5waW5uZWRMZWZ0ICYmIGNvbC5waW5uZWRMZWZ0ID09PSB0cnVlKSB7XHJcbiAgICAgICAgICBsZWZ0Q29sLnB1c2goY29sKTtcclxuICAgICAgICB9IGVsc2UgaWYgKGNvbC5waW5uZWRSaWdodCAmJiBjb2wucGlubmVkUmlnaHQgPT09IHRydWUpIHtcclxuICAgICAgICAgIHJpZ2h0Q29sLnB1c2goY29sKTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgbWlkQ29sLnB1c2goY29sKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGNvbnN0IGZpbiA9IGxlZnRDb2wuY29uY2F0KG1pZENvbCkuY29uY2F0KHJpZ2h0Q29sKTtcclxuXHJcbiAgICBmaW4uZm9yRWFjaCgoY29sLCBpKSA9PiB7XHJcbiAgICAgIC8vIGhpZGUgY29sdW1uIGhlYWRlciBpbiBleHBvcnRcclxuICAgICAgbGV0IHNob3dDb2xIZWFkZXIgPSB0cnVlO1xyXG4gICAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbFxyXG4gICAgICAgICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gJycgJiYgY29sLmV4cG9ydFRvQ29sID09PSBmYWxzZSkge1xyXG4gICAgICAgIHNob3dDb2xIZWFkZXIgPSBmYWxzZTtcclxuICAgICAgfVxyXG5cclxuICAgICAgaWYgKGNvbC5oZWFkZXJOYW1lKSB7XHJcbiAgICAgICAgaWYgKCFjb2wuaGlkZSAmJiBjb2wuaGVhZGVyTmFtZSAhPT0gJycpIHtcclxuICAgICAgICAgIGNvbnN0IGxvYyA9IFhMU1gudXRpbHMuZW5jb2RlX2NlbGwoe1xyXG4gICAgICAgICAgICByOiAwLFxyXG4gICAgICAgICAgICBjOiBqXHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICAgIGlmIChzaG93Q29sSGVhZGVyKSB7XHJcbiAgICAgICAgICAgIHNoZWV0W2xvY10gPSB7XHJcbiAgICAgICAgICAgICAgdjogY29sLmhlYWRlck5hbWVcclxuICAgICAgICAgICAgfTtcclxuICAgICAgICAgICAgaisrO1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gICAgbGV0IGVuZExvYztcclxuICAgIHJvd3MuZm9yRWFjaCgocm93LCByaSkgPT4ge1xyXG5cclxuICAgICAgcmkgKz0gMTtcclxuXHJcbiAgICAgIGxldCBjaSA9IDA7XHJcbiAgICAgIGZpbi5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICBpZiAoY29sLmZpZWxkICE9PSAnc2VsZWN0aW9uUm93SGVhZGVyQ29sJykge1xyXG5cclxuICAgICAgICAgIC8vIGhpZGUgY29sdW1uIGZyb20gZXhwb3J0IHRvIGV4Y2VsXHJcbiAgICAgICAgICBsZXQgc2hvd0NvbCA9IHRydWU7XHJcbiAgICAgICAgICBpZiAoY29sLmV4cG9ydFRvQ29sXHJcbiAgICAgICAgICAgICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbCAmJlxyXG4gICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wgIT09ICcnXHJcbiAgICAgICAgICAgICYmIGNvbC5leHBvcnRUb0NvbCA9PT0gZmFsc2UpIHtcclxuICAgICAgICAgICAgc2hvd0NvbCA9IGZhbHNlO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKHNob3dDb2wgJiYgIWNvbC5oaWRlKSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGxvYyA9IFhMU1gudXRpbHMuZW5jb2RlX2NlbGwoe1xyXG4gICAgICAgICAgICAgIHI6IHJpLFxyXG4gICAgICAgICAgICAgIGM6IGNpXHJcbiAgICAgICAgICAgIH0pO1xyXG5cclxuICAgICAgICAgICAgaWYgKGNvbC5leHBvcnRUb0NvbCAmJlxyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbCAmJlxyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbCAhPT0gJycgJiZcclxuICAgICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wubGVuZ3RoID4gMCkge1xyXG5cclxuICAgICAgICAgICAgICBsZXQgdmFsID0gJyc7XHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sLmZvckVhY2goY29sLmV4cG9ydFRvQ29sLCAoaXRlbSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgLy8gdmFsICs9IHJvdy5lbnRpdHlbaXRlbS5jb2xdO1xyXG4gICAgICAgICAgICAgICAgdmFsICs9IChyb3cuZW50aXR5W2l0ZW0uY29sXVxyXG4gICAgICAgICAgICAgICAgICAmJiByb3cuZW50aXR5W2l0ZW0uY29sXSAhPSBudWxsKSA/IHJvdy5lbnRpdHlbaXRlbS5jb2xdICsgJyAnIDogJyc7XHJcbiAgICAgICAgICAgICAgfSk7XHJcblxyXG4gICAgICAgICAgICAgIHNoZWV0W2xvY10gPSB7XHJcbiAgICAgICAgICAgICAgICB2OiB2YWwsXHJcbiAgICAgICAgICAgICAgICB0OiAncydcclxuICAgICAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgICAgfSBlbHNlIHtcclxuXHJcbiAgICAgICAgICAgICAgLy9pZiAoY29sLmNvbERlZi52aXNpYmxlKSB7XHJcbiAgICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICAgIHY6ICgocm93W2NvbC5maWVsZF0pXHJcbiAgICAgICAgICAgICAgICAgICYmIHJvd1tjb2wuZmllbGRdICE9IG51bGwpID9cclxuICAgICAgICAgICAgICAgICAgcm93W2NvbC5maWVsZF0gOiAnJyxcclxuICAgICAgICAgICAgICAgIHQ6ICdzJ1xyXG4gICAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgZW5kTG9jID0gbG9jO1xyXG4gICAgICAgICAgICBjaSArPSAxO1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICB9XHJcblxyXG4gICAgICB9KTtcclxuICAgIH0pO1xyXG4gICAgY29uc3QgYWFhOiBhbnkgPSAnQTEnO1xyXG4gICAgc2hlZXRbJyFyZWYnXSA9IFhMU1gudXRpbHMuZW5jb2RlX3JhbmdlKHtcclxuICAgICAgczogYWFhLFxyXG4gICAgICBlOiBlbmRMb2NcclxuICAgIH0pO1xyXG4gICAgY29uc3Qgd29ya2Jvb2sgPSB7XHJcbiAgICAgIFNoZWV0TmFtZXM6IFsnU2hlZXQxJ10sXHJcbiAgICAgIFNoZWV0czoge1xyXG4gICAgICAgIFNoZWV0MTogc2hlZXRcclxuICAgICAgfVxyXG4gICAgfTtcclxuICAgIGNvbnN0IHdvcHRzID0ge1xyXG4gICAgfTtcclxuICAgIGNvbnN0IHdib3V0ID0gWExTWC53cml0ZSh3b3JrYm9vaywge1xyXG4gICAgICBib29rVHlwZTogJ3hsc3gnLFxyXG4gICAgICBib29rU1NUOiBmYWxzZSxcclxuICAgICAgdHlwZTogJ2JpbmFyeSdcclxuICAgIH0pO1xyXG5cclxuICAgIHNhdmVBcyhuZXcgQmxvYihbczJhYih3Ym91dCldLCB7XHJcbiAgICAgIHR5cGU6ICcnXHJcbiAgICB9KSwgdGhpcy5ncmlkSWQgKyAnLnhsc3gnKTtcclxuXHJcbiAgICBmdW5jdGlvbiBzMmFiKHMpIHtcclxuICAgICAgY29uc3QgYnVmID0gbmV3IEFycmF5QnVmZmVyKHMubGVuZ3RoKTtcclxuICAgICAgY29uc3QgdmlldyA9IG5ldyBVaW50OEFycmF5KGJ1Zik7XHJcbiAgICAgIGZvciAodmFyIGkgPSAwOyBpICE9IHMubGVuZ3RoOyArK2kpIHZpZXdbaV0gPSBzLmNoYXJDb2RlQXQoaSkgJiAweEZGO1xyXG4gICAgICByZXR1cm4gYnVmO1xyXG4gICAgfVxyXG4gIH1cclxuICAvLyBncmlkQ29sdW1uTW9kYWxDbG9zZSA9ICgpID0+IHtcclxuXHJcbiAgLy8gfVxyXG5cclxuICBncmlkQ29sdW1uTW9kYWxDbG9zZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbiA9ICF0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW47XHJcbiAgfVxyXG5cclxuICBncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5Q2xvc2UgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuID0gIXRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW47XHJcbiAgfVxyXG5cclxuICBnZW5lcmF0ZVBkZigpIHtcclxuICAgIGxldCBrZXlzQXJyYXkgPSBbXTsvL09iamVjdC5rZXlzKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YVswXSk7XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMuZm9yRWFjaCgoY29sdW1uKSA9PiB7XHJcbiAgICAgIGtleXNBcnJheS5wdXNoKGNvbHVtblsnZmllbGQnXSk7XHJcbiAgICB9KTtcclxuICAgIGxldCBkb2N1bWVudERlZmluaXRpb24gPSB7XHJcbiAgICAgIGNvbnRlbnQ6IFtcclxuICAgICAgICB7XHJcbiAgICAgICAgICBsYXlvdXQ6ICdsaWdodEhvcml6b250YWxMaW5lcycsIC8vIG9wdGlvbmFsXHJcbiAgICAgICAgICB0YWJsZToge1xyXG4gICAgICAgICAgICAvLyBoZWFkZXJzIGFyZSBhdXRvbWF0aWNhbGx5IHJlcGVhdGVkIGlmIHRoZSB0YWJsZSBzcGFucyBvdmVyIG11bHRpcGxlIHBhZ2VzXHJcbiAgICAgICAgICAgIC8vIHlvdSBjYW4gZGVjbGFyZSBob3cgbWFueSByb3dzIHNob3VsZCBiZSB0cmVhdGVkIGFzIGhlYWRlcnNcclxuICAgICAgICAgICAgaGVhZGVyUm93czogMSxcclxuICAgICAgICAgICAgLy8gIHdpZHRoczogWyAnKicsICdhdXRvJywgMTAwLCAnKicgXSxcclxuXHJcbiAgICAgICAgICAgIGJvZHk6IFtcclxuICAgICAgICAgICAgXVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgXSxcclxuICAgICAgc3R5bGVzOiB7XHJcbiAgICAgICAgZm9vdGVyU3R5bGU6IHtcclxuICAgICAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgICAgIGJvbGQ6IHRydWUsXHJcbiAgICAgICAgICBtYXJnaW46IFs0MCwgMCwgMCwgMF1cclxuICAgICAgICB9LFxyXG4gICAgICAgIGhlYWRlcjoge1xyXG4gICAgICAgICAgZm9udFNpemU6IDIwLFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIG1hcmdpbjogWzQwLCAyMCwgMCwgMF1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH07XHJcbiAgICBkb2N1bWVudERlZmluaXRpb24uY29udGVudFswXS50YWJsZS5ib2R5LnB1c2goa2V5c0FycmF5KTtcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGNvbnN0IHJvdyA9IFtdO1xyXG4gICAgICBmb3IgKGxldCBqID0gMDsgaiA8IGtleXNBcnJheS5sZW5ndGg7IGorKykge1xyXG4gICAgICAgIGNvbnN0IGtleSA9IGtleXNBcnJheVtqXTtcclxuICAgICAgICByb3cucHVzaCh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGFbaV1ba2V5XSk7XHJcbiAgICAgIH1cclxuICAgICAgZG9jdW1lbnREZWZpbml0aW9uLmNvbnRlbnRbMF0udGFibGUuYm9keS5wdXNoKHJvdyk7XHJcbiAgICB9XHJcbiAgICAvL2NvbnN0IGRvY3VtZW50RGVmaW5pdGlvbiA9IHsgY29udGVudDogJ1RoaXMgaXMgYW4gc2FtcGxlIFBERiBwcmludGVkIHdpdGggcGRmTWFrZScgfTtcclxuICAgIGNvbnN0IHRhYmxlTGF5b3V0cyA9IHtcclxuICAgICAgZXhhbXBsZUxheW91dDoge1xyXG4gICAgICAgIGhMaW5lV2lkdGg6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICBpZiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLmJvZHkubGVuZ3RoKSB7XHJcbiAgICAgICAgICAgIHJldHVybiAwO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgcmV0dXJuIChpID09PSBub2RlLnRhYmxlLmhlYWRlclJvd3MpID8gMiA6IDE7XHJcbiAgICAgICAgfSxcclxuICAgICAgICB2TGluZVdpZHRoOiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUud2lkdGhzLmxlbmd0aCkgPyAyIDogMTtcclxuICAgICAgICB9LFxyXG4gICAgICAgIGhMaW5lQ29sb3I6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS5ib2R5Lmxlbmd0aCkgPyAnYmxhY2snIDogJ2dyYXknO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgcGFkZGluZ0xlZnQ6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoKSA/ICdibGFjaycgOiAnZ3JheSc7XHJcbiAgICAgICAgfSxcclxuICAgICAgICBwYWRkaW5nUmlnaHQ6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IG5vZGUudGFibGUud2lkdGhzLmxlbmd0aCAtIDEpID8gMCA6IDg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gICAgdGhpcy5wZGZNYWtlLmNyZWF0ZVBkZihkb2N1bWVudERlZmluaXRpb24sIHRhYmxlTGF5b3V0cykub3BlbigpO1xyXG4gIH1cclxuXHJcbiAgcGRmRXhwb3J0ID0gKCkgPT4ge1xyXG4gICAgY29uc3QgZXhwb3J0Q29sdW1uSGVhZGVycyA9IHRoaXMuZ2V0Q29sdW1uSGVhZGVycygpO1xyXG4gICAgY29uc3QgZXhwb3J0RGF0YSA9IHRoaXMuZ2V0RGF0YSgpO1xyXG4gICAgY29uc3QgZG9jRGVmaW5pdGlvbiA9IHRoaXMucHJlcGFyZUFzUGRmKGV4cG9ydENvbHVtbkhlYWRlcnMsIGV4cG9ydERhdGEpO1xyXG4gICAgY29uc3QgaXNJRU9yRWRnZSA9IC9tc2llXFxzfHRyaWRlbnRcXC98ZWRnZVxcLy9pLnRlc3Qod2luZG93Lm5hdmlnYXRvci51c2VyQWdlbnQpXHJcblxyXG4gICAgaWYgKGlzSUVPckVkZ2UpIHtcclxuICAgICAgdGhpcy5kb3dubG9hZFBERih0aGlzLmxhYmVsLCBkb2NEZWZpbml0aW9uKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHBkZk1ha2UuY3JlYXRlUGRmKGRvY0RlZmluaXRpb24pLm9wZW4oKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGRvd25sb2FkUERGID0gKGZpbGVOYW1lLCBkb2NEZWZpbml0aW9uKSA9PiB7XHJcbiAgICBjb25zdCBEID0gZG9jdW1lbnQ7XHJcbiAgICBjb25zdCBhID0gRC5jcmVhdGVFbGVtZW50KCdhJyk7XHJcbiAgICBjb25zdCBzdHJNaW1lVHlwZSA9ICdhcHBsaWNhdGlvbi9vY3RldC1zdHJlYW07Y2hhcnNldD11dGYtOCc7XHJcbiAgICBsZXQgcmF3RmlsZTtcclxuICAgIGxldCBpZVZlcnNpb247XHJcblxyXG4gICAgaWVWZXJzaW9uID0gLypAY2Nfb24hQCovZmFsc2UgfHwgISFkb2N1bWVudFsnZG9jdW1lbnRNb2RlJ107XHJcblxyXG4gICAgY29uc3QgZG9jID0gcGRmTWFrZS5jcmVhdGVQZGYoZG9jRGVmaW5pdGlvbik7XHJcbiAgICBsZXQgYmxvYjtcclxuXHJcbiAgICBkb2MuZ2V0QnVmZmVyKChidWZmZXIpID0+IHtcclxuICAgICAgYmxvYiA9IG5ldyBCbG9iKFtidWZmZXJdKTtcclxuXHJcbiAgICAgIC8vIElFMTArXHJcbiAgICAgIGlmIChuYXZpZ2F0b3IubXNTYXZlQmxvYikge1xyXG4gICAgICAgIHJldHVybiBuYXZpZ2F0b3IubXNTYXZlQmxvYihcclxuICAgICAgICAgIGJsb2IsIGZpbGVOYW1lXHJcbiAgICAgICAgKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgLy8gUHJldmlvdXNseTogICYmIGllVmVyc2lvbiA8IDEwXHJcbiAgICAgIC8vIGllVmVyc2lvbiBub3cgcmV0dXJucyBhIGJvb2xlYW4gZm9yIHRoZVxyXG4gICAgICAvLyBzYWtlIG9mIHNhbml0eS4gV2UganVzdCBjaGVjayBgbXNTYXZlQmxvYmAgZmlyc3QuXHJcbiAgICAgIGlmIChpZVZlcnNpb24pIHtcclxuICAgICAgICBjb25zdCBmcmFtZSA9IEQuY3JlYXRlRWxlbWVudCgnaWZyYW1lJyk7XHJcbiAgICAgICAgZG9jdW1lbnQuYm9keS5hcHBlbmRDaGlsZChmcmFtZSk7XHJcblxyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQub3BlbigndGV4dC9odG1sJywgJ3JlcGxhY2UnKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50LndyaXRlKGJsb2IpO1xyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQuY2xvc2UoKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmZvY3VzKCk7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5kb2N1bWVudC5leGVjQ29tbWFuZCgnU2F2ZUFzJywgdHJ1ZSwgZmlsZU5hbWUpO1xyXG5cclxuICAgICAgICBkb2N1bWVudC5ib2R5LnJlbW92ZUNoaWxkKGZyYW1lKTtcclxuICAgICAgICByZXR1cm4gdHJ1ZTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRDb2x1bW5IZWFkZXJzID0gKCkgPT4ge1xyXG4gICAgY29uc3QgaGVhZGVycyA9IFtdO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzLmZvckVhY2goKGdyaWRDb2w6IGFueSwgaW5kZXgpID0+IHtcclxuICAgICAgaGVhZGVycy5wdXNoKHtcclxuICAgICAgICBuYW1lOiBncmlkQ29sLmZpZWxkLFxyXG4gICAgICAgIGRpc3BsYXlOYW1lOiBncmlkQ29sLmhlYWRlck5hbWUsXHJcbiAgICAgICAgd2lkdGg6IGdyaWRDb2wud2lkdGgsXHJcbiAgICAgICAgYWxpZ246IGdyaWRDb2wudHlwZSA9PT0gJ251bWJlcicgPyAncmlnaHQnIDogJ2xlZnQnXHJcbiAgICAgIH0pO1xyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gaGVhZGVycztcclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoKSA9PiB7XHJcbiAgICBjb25zdCBkYXRhID0gW107XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEuZm9yRWFjaCgocm93LCBpbmRleCkgPT4ge1xyXG4gICAgICBpZiAocm93LmV4cG9ydGVyRW5hYmxlRXhwb3J0aW5nICE9PSBmYWxzZSkge1xyXG4gICAgICAgIGNvbnN0IGV4dHJhY3RlZFJvdyA9IFtdO1xyXG4gICAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcbiAgICAgICAgICBpZiAoKCFncmlkQ29sLmhpZGUpICYmXHJcbiAgICAgICAgICAgIGdyaWRDb2wuZXhwb3J0ZXJTdXBwcmVzc0V4cG9ydCAhPT0gdHJ1ZSkge1xyXG4gICAgICAgICAgICBjb25zdCBjZWxsVmFsdWUgPSByb3dbZ3JpZENvbC5maWVsZF07XHJcbiAgICAgICAgICAgIGNvbnN0IGV4dHJhY3RlZEZpZWxkID0ge1xyXG4gICAgICAgICAgICAgIHZhbHVlOlxyXG4gICAgICAgICAgICAgICAgdGhpcy5leHBvcnRlckZpZWxkQ2FsbGJhY2socm93LCBncmlkQ29sLCBjZWxsVmFsdWUpXHJcbiAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgIGV4dHJhY3RlZFJvdy5wdXNoKGV4dHJhY3RlZEZpZWxkKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgZGF0YS5wdXNoKGV4dHJhY3RlZFJvdyk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gICAgcmV0dXJuIGRhdGE7XHJcbiAgfVxyXG5cclxuICBmb3JtYXRSb3dBc1BkZiA9ICgpID0+IHtcclxuICAgIHJldHVybiAocm93KSA9PiB7XHJcbiAgICAgIHJldHVybiByb3cubWFwKHRoaXMuZm9ybWF0RmllbGRBc1BkZlN0cmluZyk7XHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgcHJlcGFyZUFzUGRmID0gKGV4cG9ydENvbHVtbkhlYWRlcnMsIGV4cG9ydERhdGEpID0+IHtcclxuICAgIGNvbnN0IGhlYWRlcldpZHRocyA9IHRoaXMuY2FsY3VsYXRlUGRmSGVhZGVyV2lkdGhzKGV4cG9ydENvbHVtbkhlYWRlcnMpO1xyXG5cclxuICAgIGNvbnN0IGhlYWRlckNvbHVtbnMgPSBleHBvcnRDb2x1bW5IZWFkZXJzLm1hcCgoaGVhZGVyKSA9PiB7XHJcbiAgICAgIHJldHVybiB7IHRleHQ6IGhlYWRlci5oZWFkZXJOYW1lLCBzdHlsZTogJ3RhYmxlSGVhZGVyJyB9O1xyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3Qgc3RyaW5nRGF0YSA9IGV4cG9ydERhdGEubWFwKHRoaXMuZm9ybWF0Um93QXNQZGYoKSk7XHJcblxyXG4gICAgY29uc3QgYWxsRGF0YSA9IFtoZWFkZXJDb2x1bW5zXS5jb25jYXQoc3RyaW5nRGF0YSk7XHJcblxyXG4gICAgbGV0IGRvY0RlZmluaXRpb246IGFueSA9IHtcclxuICAgICAgcGFnZU9yaWVudGF0aW9uOiAnbGFuZHNjYXBlJyxcclxuICAgICAgcGFnZVNpemU6ICdBNCcsXHJcbiAgICAgIGNvbnRlbnQ6IFt7XHJcbiAgICAgICAgc3R5bGU6ICd0YWJsZVN0eWxlJyxcclxuICAgICAgICB0YWJsZToge1xyXG4gICAgICAgICAgaGVhZGVyUm93czogMSxcclxuICAgICAgICAgIHdpZHRoczogaGVhZGVyV2lkdGhzLFxyXG4gICAgICAgICAgYm9keTogYWxsRGF0YVxyXG4gICAgICAgIH1cclxuICAgICAgfV0sXHJcbiAgICAgIHN0eWxlczoge1xyXG4gICAgICAgIHRhYmxlU3R5bGU6IHtcclxuICAgICAgICAgIHBhZGRpbmc6IFswLCAwLCAwLCAwXVxyXG4gICAgICAgIH0sXHJcbiAgICAgICAgdGFibGVIZWFkZXI6IHtcclxuICAgICAgICAgIGZvbnRTaXplOiA5LFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIGl0YWxpY3M6IGZhbHNlLFxyXG4gICAgICAgICAgY29sb3I6ICdibGFjaydcclxuICAgICAgICB9XHJcbiAgICAgIH0sXHJcbiAgICAgIGRlZmF1bHRTdHlsZToge1xyXG4gICAgICAgIGZvbnRTaXplOiA3XHJcbiAgICAgIH1cclxuICAgIH07XHJcblxyXG5cclxuXHJcbiAgICBkb2NEZWZpbml0aW9uLmhlYWRlciA9IHtcclxuICAgICAgdGV4dDogdGhpcy5sYWJlbCxcclxuICAgICAgc3R5bGU6ICdoZWFkZXJTdHlsZSdcclxuICAgIH07XHJcblxyXG4gICAgLy8vL2lmIChncmlkLm9wdGlvbnMuZXhwb3J0ZXJQZGZGb290ZXIpIHtcclxuICAgIGRvY0RlZmluaXRpb24uZm9vdGVyID0ge1xyXG4gICAgICB0ZXh0OiAnY3VycmVudFBhZ2UudG9TdHJpbmcoKSArIHBhZ2VDb3VudC50b1N0cmluZygpJyxcclxuICAgICAgc3R5bGU6ICdmb290ZXJTdHlsZSdcclxuICAgIH07XHJcbiAgICAvLy8vIH1cclxuXHJcbiAgICAvLy8vICBkb2NEZWZpbml0aW9uID0gKCkgPT4ge1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuZm9vdGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDAsIDAsIDBdXHJcbiAgICB9O1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuaGVhZGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDIwLCAwLCAwXVxyXG4gICAgfTtcclxuICAgIC8vLy8gcmV0dXJuIGRvY0RlZmluaXRpb247XHJcbiAgICAvLy8vIH07XHJcbiAgICByZXR1cm4gZG9jRGVmaW5pdGlvbjtcclxuXHJcbiAgfVxyXG5cclxuXHJcbiAgY2FsY3VsYXRlUGRmSGVhZGVyV2lkdGhzID0gKGV4cG9ydEhlYWRlcnMpID0+IHtcclxuICAgIGxldCBiYXNlR3JpZFdpZHRoID0gMDtcclxuICAgIGV4cG9ydEhlYWRlcnMuZm9yRWFjaCgodmFsdWUpID0+IHtcclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnbnVtYmVyJykge1xyXG4gICAgICAgIGJhc2VHcmlkV2lkdGggKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGxldCBleHRyYUNvbHVtbnMgPSAwO1xyXG4gICAgZXhwb3J0SGVhZGVycy5mb3JFYWNoKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodmFsdWUud2lkdGggPT09ICcqJykge1xyXG4gICAgICAgIGV4dHJhQ29sdW1ucyArPSAxMDA7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnc3RyaW5nJyAmJiB2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pKSB7XHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgICAgIGNvbnN0IHBlcmNlbnQgPSBwYXJzZUludCh2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pWzBdKTtcclxuXHJcbiAgICAgICAgdmFsdWUud2lkdGggPSBiYXNlR3JpZFdpZHRoICogcGVyY2VudCAvIDEwMDtcclxuICAgICAgICBleHRyYUNvbHVtbnMgKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGNvbnN0IGdyaWRXaWR0aCA9IGJhc2VHcmlkV2lkdGggKyBleHRyYUNvbHVtbnM7XHJcblxyXG4gICAgcmV0dXJuIGV4cG9ydEhlYWRlcnMubWFwKChoZWFkZXIpID0+IHtcclxuICAgICAgcmV0dXJuIGhlYWRlci53aWR0aCA9PT0gJyonID8gaGVhZGVyLndpZHRoIDogaGVhZGVyLndpZHRoICpcclxuICAgICAgICA2NzUgLyBncmlkV2lkdGg7XHJcbiAgICB9KTtcclxuXHJcbiAgfVxyXG5cclxuICBleHBvcnRlckZpZWxkQ2FsbGJhY2sgPSAocm93LCBjb2wsIHZhbHVlKSA9PiB7XHJcbiAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbFxyXG4gICAgICAmJiBjb2wuZXhwb3J0VG9Db2wgIT09ICcnKSB7XHJcbiAgICAgIGxldCB2YWwgPSAnJztcclxuXHJcbiAgICAgIGNvbC5leHBvcnRUb0NvbC5mb3JFYWNoKChpdGVtKSA9PiB7XHJcbiAgICAgICAgdmFsICs9IHJvd1tpdGVtLmNvbF0gPyByb3dbaXRlbS5jb2xdICsgJyAnIDogJyc7XHJcbiAgICAgIH0pO1xyXG4gICAgICB2YWx1ZSA9IHZhbC50cmltKCk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdmFsdWU7XHJcbiAgfVxyXG4gIGZvcm1hdEZpZWxkQXNQZGZTdHJpbmcgPSAoZmllbGQpID0+IHtcclxuICAgIGxldCByZXR1cm5WYWw7XHJcbiAgICBpZiAoZmllbGQudmFsdWUgPT0gbnVsbCkgeyAvLyB3ZSB3YW50IHRvIGNhdGNoIGFueXRoaW5nIG51bGwtaXNoLCBoZW5jZSBqdXN0ID09IG5vdCA9PT1cclxuICAgICAgcmV0dXJuVmFsID0gJyc7XHJcbiAgICB9IGVsc2UgaWYgKHR5cGVvZiAoZmllbGQudmFsdWUpID09PSAnbnVtYmVyJykge1xyXG4gICAgICByZXR1cm5WYWwgPSBmaWVsZC52YWx1ZS50b1N0cmluZygpO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ2Jvb2xlYW4nKSB7XHJcbiAgICAgIHJldHVyblZhbCA9IChmaWVsZC52YWx1ZSA/ICdUUlVFJyA6ICdGQUxTRScpO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ3N0cmluZycpIHtcclxuICAgICAgcmV0dXJuVmFsID0gZmllbGQudmFsdWUucmVwbGFjZSgvXCIvZywgJ1wiXCInKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVyblZhbCA9IEpTT04uc3RyaW5naWZ5KGZpZWxkLnZhbHVlKS5yZXBsYWNlKC9eXCIvLCAnJykucmVwbGFjZSgvXCIkLywgJycpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChmaWVsZC5hbGlnbm1lbnQgJiYgdHlwZW9mIChmaWVsZC5hbGlnbm1lbnQpID09PSAnc3RyaW5nJykge1xyXG4gICAgICByZXR1cm5WYWwgPSB7IHRleHQ6IHJldHVyblZhbCwgYWxpZ25tZW50OiBmaWVsZC5hbGlnbm1lbnQgfTtcclxuICAgIH1cclxuXHJcbiAgICByZXR1cm4gcmV0dXJuVmFsO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBncmlkVXBkYXRlUmVxdWVzdENhbGwgPSAocmVxdWVzdDogSVJlcXVlc3QpOiBhbnkgPT4ge1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdENhbGwocmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdyaWRSZXF1ZXN0Q2FsbCA9IChncmlkUmVxdWVzdDogSVJlcXVlc3QpID0+IHtcclxuICAgIHRoaXMud2F0Y2hlclN1YnNjcmlwdGlvbiA9IHRoaXMuZ3JpZFNlcnZpY2UuZ2V0RGF0YShncmlkUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEgPSByZXNwb25zZS5fZW1iZWRkZWRbdGhpcy5ub2RlXTtcclxuICAgICAgLy8vdGhpcy5ncmlkSWQgPSByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zWydncmlkSWQnXTtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Um93RGF0YSh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEpO1xyXG4gICAgICAvLy8gdGhpcy5hZGRpdGlvbmFsUGFyYW1zID0gcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcztcclxuICAgICAgLy8vdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZEFkZGl0b25hbFBhcmFtcyh0aGlzLmdyaWRJZCwgcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcyk7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgICAgdGhpcy5ncmlkQXBpLmFwaS5zaXplQ29sdW1uc1RvRml0KCk7XHJcbiAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgIHRoaXMuZ3JpZEFwaS5hcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICAgIH0sIDUwMCk7XHJcbiAgICAgIHRoaXMud2F0Y2hlclN1YnNjcmlwdGlvbi51bnN1YnNjcmliZSgpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgbmV4dFJlY29yZCA9IChwYWdlUmVxdWVzdDogSVJlcXVlc3QpID0+IHtcclxuICAgIGxldCBmaWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAvLyBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZCgnUGFnZU51bWJlcicsIHBhZ2VOdW1iZXIpO1xyXG4gICAgLy8gZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoJ3N0YXJ0JywgcGFnZU51bWJlcik7XHJcbiAgICBjb25zdCBxdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG5cclxuICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgaWYgKChrZXkgYXMgc3RyaW5nICE9PSAnc3RhcnQnKSAmJiAoa2V5IGFzIHN0cmluZyAhPT0gJ1BhZ2VOdW1iZXInKSkge1xyXG4gICAgICAgIGNvbnN0IHZhbHVlID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSk7XHJcbiAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gICAgcGFnZVJlcXVlc3QucGFyYW1zID0gZmlsdGVyUXVlcnk7XHJcbiAgICB0aGlzLmdyaWRVcGRhdGVSZXF1ZXN0Q2FsbChwYWdlUmVxdWVzdCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNhbGNTdHlsZSA9IChkaXNwbGF5UGFuZWxWOiBib29sZWFuID0gdHJ1ZSkgPT4ge1xyXG4gICAgaWYgKHRoaXMud2lkdGggPT09IDApIHtcclxuICAgICAgdGhpcy53aWR0aCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5jbGllbnRXaWR0aDtcclxuICAgIH1cclxuICAgIGNvbnN0IHdpZHRoTGVmdCA9IHRoaXMud2lkdGggLSB0aGlzLnBhZ2luYXRvcldpZHRoO1xyXG4gICAgaWYgKHdpZHRoTGVmdCA8IDQwMCkge1xyXG4gICAgICBpZiAoIWRpc3BsYXlQYW5lbFYpIHtcclxuICAgICAgICB0aGlzLnNlYXJjaEJveFdpZHRoID0gdGhpcy53aWR0aCAtIDEwMDtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLnNlYXJjaEJveFdpZHRoID0gMzUwO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuZGlzcGxheVBhbmVsID0gZGlzcGxheVBhbmVsVjtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSB3aWR0aExlZnQgLSA0MDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudENhbGwgPSAoY29sRGVmOiBhbnksIGRhdGE6IGFueSwgZXZlbnRUeXBlOiBhbnkpID0+IHtcclxuICAgIGNvbnN0IGFyZyA9IHtcclxuICAgICAgY2VsbDogY29sRGVmLFxyXG4gICAgICBkYXRhLFxyXG4gICAgICBldmVudHR5cGU6IEV2ZW50VHlwZS5DTElDS1xyXG4gICAgfTtcclxuICAgIHRoaXMuZ3JpZEV2ZW50LmVtaXQoYXJnKTtcclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIFNpbXBsZUNlbGxSZW5kZXJlcihwYXJhbXMpIHtcclxuICBjb25zdCBlRGl2ID0gZG9jdW1lbnQuY3JlYXRlRWxlbWVudCgnZGl2Jyk7XHJcbiAgZURpdi5pbm5lckhUTUwgPSAnPHNwYW4gY2xhc3M9XCJteS1jc3MtY2xhc3NcIj48Yj48YSBjbGFzcz1cImJ0bi1zaW1wbGVcIj4nICsgcGFyYW1zLmRhdGFbcGFyYW1zLmNvbERlZi5maWVsZF0gKyAnPC9hID48L2I+PC9zcGFuPic7XHJcbiAgY29uc3QgZUJ1dHRvbiA9IGVEaXYucXVlcnlTZWxlY3RvckFsbCgnLmJ0bi1zaW1wbGUnKVswXTtcclxuXHJcbiAgZUJ1dHRvbi5hZGRFdmVudExpc3RlbmVyKCdjbGljaycsICgpID0+IHtcclxuICAgIHBhcmFtcy5jb250ZXh0LmNvbXBvbmVudFBhcmVudC5ncmlkRXZlbnRDYWxsKHBhcmFtcy5jb2xEZWYsIHBhcmFtcy5kYXRhLCAnY2xpY2snKVxyXG4gIH0pO1xyXG5cclxuICByZXR1cm4gZURpdjtcclxufVxyXG5cclxuXHJcblxyXG5mdW5jdGlvbiBidWlsZENvbHVtblN0YXRlKG9yaWdpbmFsQ29sdW1uU3RhdGUsIGNvbHVtblN0YXRlLCBzb3J0U3RhdGUpIHtcclxuICBsZXQgY29sRGVmID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gIGZvciAobGV0IGkgPSAwOyBpIDwgY29sdW1uU3RhdGUubGVuZ3RoOyBpKyspIHtcclxuICAgIGNvbnN0IGNvbHVtbiA9IG9yaWdpbmFsQ29sdW1uU3RhdGUuZmlsdGVyKHggPT4geC5maWVsZCA9PT0gY29sdW1uU3RhdGVbaV0uY29sSWQpWzBdO1xyXG4gICAgaWYgKGNvbHVtbikge1xyXG4gICAgICBjb2xEZWYgPSBjb2xEZWYucHVzaCh7XHJcbiAgICAgICAgY29sSWQ6IGNvbHVtblN0YXRlW2ldLmNvbElkLFxyXG4gICAgICAgIGhlYWRlck5hbWU6IGNvbHVtbi5oZWFkZXJOYW1lID8gY29sdW1uLmhlYWRlck5hbWUucmVwbGFjZSgnOicsICcnKSA6ICcnLFxyXG4gICAgICAgIGZpZWxkOiBjb2x1bW5TdGF0ZVtpXS5jb2xJZCxcclxuICAgICAgICBtaW5XaWR0aDogY29sdW1uLm1pbldpZHRoLFxyXG4gICAgICAgIHdpZHRoOiBjb2x1bW5TdGF0ZVtpXS53aWR0aCxcclxuICAgICAgICBmaWx0ZXI6IGNvbHVtbi5maWx0ZXIsXHJcbiAgICAgICAgaGlkZTogY29sdW1uU3RhdGVbaV0uaGlkZSxcclxuICAgICAgICBjZWxsUmVuZGVyZXI6IGNvbHVtbi5jZWxsUmVuZGVyZXIsXHJcbiAgICAgICAgZmlsdGVyUGFyYW1zOiBjb2x1bW4uZmlsdGVyUGFyYW1zLFxyXG4gICAgICAgIHN1cHByZXNzRmlsdGVyOiBjb2x1bW4uc3VwcHJlc3NGaWx0ZXIsXHJcbiAgICAgICAgc29ydGFibGU6IGNvbHVtbi5zb3J0YWJsZSxcclxuICAgICAgICBhdXRvSGVpZ2h0OiBjb2x1bW4uYXV0b0hlaWdodCxcclxuICAgICAgICBjZWxsQ2xhc3M6IGNvbHVtbi5jZWxsQ2xhc3MsXHJcbiAgICAgICAgZHJhZ2dhYmxlOiBjb2x1bW4uZHJhZ2dhYmxlLFxyXG4gICAgICAgIHJlc2l6ZWFibGU6IGNvbHVtbi5yZXNpemVhYmxlLFxyXG4gICAgICAgIHBpbm5lZDogY29sdW1uU3RhdGVbaV0ucGlubmVkXHJcbiAgICAgIH0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmV0dXJuIGNvbERlZjtcclxufVxyXG5cclxuZnVuY3Rpb24gZXhwb3J0VG9Db2x1bW4ocGFyYW1zKSB7XHJcbiAgaWYgKHBhcmFtcy5jb2x1bW4uY29sRGVmLmV4cG9ydFRvQ29sKSB7XHJcbiAgICBsZXQgdmFsID0gJyc7XHJcbiAgICBwYXJhbXMuY29sdW1uLmNvbERlZi5leHBvcnRUb0NvbC5mb3JFYWNoKChjb2x1bW4pID0+IHtcclxuICAgICAgdmFsICs9IHBhcmFtcy5ub2RlLmRhdGFbY29sdW1uLm5hbWVdID8gcGFyYW1zLm5vZGUuZGF0YVtjb2x1bW4ubmFtZV0gOiAnJztcclxuICAgIH0pO1xyXG4gICAgcmV0dXJuIHZhbDtcclxuICB9IGVsc2Uge1xyXG4gICAgcmV0dXJuIHBhcmFtcy52YWx1ZTtcclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIGlzRmlyc3RDb2x1bW4ocGFyYW1zKSB7XHJcbiAgY29uc3QgZGlzcGxheWVkQ29sdW1ucyA9IHBhcmFtcy5jb2x1bW5BcGkuZ2V0QWxsRGlzcGxheWVkQ29sdW1ucygpO1xyXG4gIGNvbnN0IHRoaXNJc0ZpcnN0Q29sdW1uID0gZGlzcGxheWVkQ29sdW1uc1swXSA9PT0gcGFyYW1zLmNvbHVtbjtcclxuICByZXR1cm4gdGhpc0lzRmlyc3RDb2x1bW47XHJcbn1cclxuIl19