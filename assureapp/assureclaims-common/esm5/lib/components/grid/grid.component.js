/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/grid/grid.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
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
var GridComponent = /** @class */ (function (_super) {
    tslib_1.__extends(GridComponent, _super);
    function GridComponent(gridService, commonServiceEvent, resizeService, config, changeDetecorRef) {
        var _this = _super.call(this) || this;
        _this.gridService = gridService;
        _this.commonServiceEvent = commonServiceEvent;
        _this.resizeService = resizeService;
        _this.config = config;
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
        _this.searchCriteria = new Array();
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
                /** @type {?} */
                var queryKeys = _this.gridRequest.params ? _this.gridRequest.params.keys() : [];
                /** @type {?} */
                var filterQueryKeys = _this.filterQuery ? _this.filterQuery.keys() : [];
                queryKeys = tslib_1.__spread(queryKeys, filterQueryKeys);
                queryKeys.forEach((/**
                 * @param {?} key
                 * @return {?}
                 */
                function (key) {
                    /** @type {?} */
                    var isFilterKeyFound = false;
                    for (var i = 0; i < _this.searchCriteria.length; i++) {
                        if (_this.searchCriteria[i].field.toLowerCase() === key.toLowerCase()) {
                            isFilterKeyFound = true;
                            break;
                        }
                    }
                    if (!isFilterKeyFound) {
                        /** @type {?} */
                        var value = _this.gridRequest.params ? _this.gridRequest.params.get(key) : null;
                        if (value === undefined || value == null) {
                            value = _this.filterQuery.get(key);
                        }
                        if (filterQuery_1.get(key) === null) {
                            filterQuery_1 = filterQuery_1.set(key, value);
                        }
                    }
                }));
                if (searchCriteria.length > 0) {
                    searchCriteria.forEach((/**
                     * @param {?} filter
                     * @return {?}
                     */
                    function (filter) {
                        filterQuery_1 = filterQuery_1.set(filter.field, filter.value);
                    }));
                }
                // this.gridRequest.params = filterQuery;
                filterQuery_1 = filterQuery_1.set('start', '0');
                _this.filterQuery = filterQuery_1;
                _this.page = 1;
                // if (this.links.first && this.links.first.href !== null) {
                //   this.gridRequest.url = this.links.first.href;
                // }
                _this.gridRequest.url = removeURLParameter(_this.gridRequest.url, 'start');
                _this.gridUpdateRequestCall(_this.gridRequest, filterQuery_1);
                _this.searchCriteria = tslib_1.__spread(searchCriteria);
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
                    _this.gridApi.setSortModel(null);
                    _this.searchComp.removeAll();
                    _this.filterQuery = new HttpParams();
                    _this.filterQuery = _this.filterQuery.set('start', '0');
                    _this.page = 1;
                    // // if (this.links.first && this.links.first.href !== null) {
                    // //   this.gridRequest.url = this.links.first.href;
                    // // }
                    _this.gridRequest.url = removeURLParameter(_this.gridRequest.url, 'start');
                    _this.gridRequestCall(_this.gridRequest, _this.filterQuery);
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
            var exportData = _this.getData(exportColumnHeaders);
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
        _this.getData = (/**
         * @param {?} columnHeader
         * @return {?}
         */
        function (columnHeader) {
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
                    columnHeader.forEach((/**
                     * @param {?} gridCol
                     * @param {?} index
                     * @return {?}
                     */
                    function (gridCol, index) {
                        /** @type {?} */
                        var cellValue = row[gridCol.name];
                        /** @type {?} */
                        var extractedField = {
                            value: _this.exporterFieldCallback(row, gridCol, cellValue)
                        };
                        extractedRow_1.push(extractedField);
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
                return { text: header.headerName === undefined ? header.displayName : header.headerName, style: 'tableHeader' };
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
         * @param {?} filterQuery
         * @return {?}
         */
        function (request, filterQuery) {
            _this.gridRequestCall(request, filterQuery);
        });
        _this.gridRequestCall = (/**
         * @param {?} gridRequest
         * @param {?} filterQuery
         * @return {?}
         */
        function (gridRequest, filterQuery) {
            _this.watcherSubscription = _this.gridService.getData(gridRequest, filterQuery).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                _this.gridOptions.rowData = response._embedded[_this.node];
                ///this.gridId = response.additionalParams['gridId'];
                _this.additionalParams.totalCount = response.total;
                if (response._links !== null && response._links.self !== null &&
                    response._links.self._num !== undefined && response._links.self._num !== null) {
                    _this.additionalParams.pageSize = response._links.self._num;
                }
                else {
                    _this.additionalParams.pageSize = response.count;
                }
                _this.links = response._links;
                _this.gridOptions.api.setRowData(_this.gridOptions.rowData);
                /// this.additionalParams = response.additionalParams;
                ///this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
                _this.changeDetecorRef.markForCheck();
                if (_this.gridApi.api && _this.gridApi.api.sizeColumnsToFit) {
                    _this.gridApi.api.sizeColumnsToFit();
                }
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
            /** @type {?} */
            var filterQueryKeys = _this.filterQuery ? _this.filterQuery.keys() : [];
            queryKeys = tslib_1.__spread(queryKeys, filterQueryKeys);
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            function (key) {
                if (((/** @type {?} */ (key)) !== 'start') && ((/** @type {?} */ (key)) !== 'PageNumber')) {
                    /** @type {?} */
                    var value = _this.gridRequest.params ? _this.gridRequest.params.get(key) : null;
                    if (value === undefined || value == null) {
                        value = _this.filterQuery.get(key);
                    }
                    if (filterQuery.get(key) === null) {
                        filterQuery = filterQuery.append(key, value);
                    }
                }
            }));
            _this.filterQuery = filterQuery;
            _this.gridUpdateRequestCall(pageRequest, filterQuery);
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
        this.globalResource = this.config.configservice.Resource;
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
                    _this.gridRequestCall(gridRequestEvent.gridConfiguration, gridRequestEvent.gridConfiguration.params);
                    break;
                default:
                    break;
            }
        }));
    };
    /**
     * @return {?}
     */
    GridComponent.prototype.ngOnDestroy = /**
     * @return {?}
     */
    function () {
        this.filterQuery = null;
        this.gridRequest = null;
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
        this.gridService.getData(this.gridRequest, this.gridRequest.params).subscribe((/**
         * @param {?} response
         * @return {?}
         */
        function (response) {
            _this.commonServiceEvent.gridSelectedRows = Immutable.List([]);
            _this.gridOptions.api.setColumnDefs(_this.gridOptions.columnDefs);
            _this.gridOptions.rowData = response._embedded[_this.node];
            //// this.gridId = (response.additionalParams && response.additionalParams['gridId']) ? response.additionalParams['gridId'] : this.gridId;
            _this.gridOptions.api.setRowData(_this.gridOptions.rowData);
            _this.additionalParams.totalCount = response.total;
            if (response._links !== null && response._links.self !== null &&
                response._links.self._num !== undefined && response._links.self._num !== null) {
                _this.additionalParams.pageSize = response._links.self._num;
            }
            else {
                _this.additionalParams.pageSize = response.count;
            }
            _this.links = response._links;
            //// this.commonServiceEvent.gridAdditonalParams(this.gridId, response.additionalParams);
            _this.changeDetecorRef.markForCheck();
            if (_this.sharedParameter && response[_this.sharedParameter]) {
                _this.label = (response[_this.sharedParameter].label) ?
                    response[_this.sharedParameter].label : _this.label;
            }
            if (params.api && params.api.sizeColumnsToFit) {
                params.api.sizeColumnsToFit();
            }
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
        if (params.api && params.api.sizeColumnsToFit) {
            params.api.sizeColumnsToFit();
        }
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
            /** @type {?} */
            var queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            function (key) {
                /** @type {?} */
                var value = _this.gridRequest.params ? _this.gridRequest.params.get(key) : null;
                if (value === undefined || value == null) {
                    value = _this.filterQuery.get(key);
                }
                filterQuery = filterQuery.append(key, value);
            }));
            for (var i = 0; i < columns.length; i++) {
                /** @type {?} */
                var filterVal = filterManager[columns[i]].filterPromise.resolution.getModel();
                if (filterVal && filterVal.filter && filterVal.filter !== '') {
                    filterQuery = filterQuery.append(columns[i], filterVal.filter);
                }
            }
            this.gridUpdateRequestCall(this.gridRequest, this.gridRequest.params);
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
            filterQuery_2 = filterQuery_2.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
            /** @type {?} */
            var queryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            /** @type {?} */
            var filterQueryKeys = this.filterQuery ? this.filterQuery.keys() : [];
            queryKeys = tslib_1.__spread(queryKeys, filterQueryKeys);
            queryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            function (key) {
                if (key.indexOf('_sort') < 0) {
                    /** @type {?} */
                    var value = _this.gridRequest.params ? _this.gridRequest.params.get(key) : null;
                    if (value === undefined || value == null) {
                        value = _this.filterQuery.get(key);
                    }
                    if (filterQuery_2.get(key) === null) {
                        filterQuery_2 = filterQuery_2.append(key, value);
                    }
                }
            }));
            this.filterQuery = filterQuery_2;
            this.gridUpdateRequestCall(this.gridRequest, filterQuery_2);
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
                    template: "<div class=\"row mb-4 grid-margin\">\r\n  <div class=\"col-12 mb-4\">\r\n    <div class=\"card\">\r\n      <div class=\"card-body grid-card-body\">\r\n        <div class=\"paginator-container\" #assuregrid>\r\n          <div className=\"test-case\" id=\"fillParent-size\" class=\"outer-div\">\r\n            <dxc-box size=\"fillParent\" margin=\"\" padding=\"\">\r\n              <div [style.width.px]=\"searchBoxWidth\">\r\n                <assureclaims-common-search #searchcomp [widthcontent]=\"searchBoxWidth\" [filterList]=\"gridOptions?.columnDefs\"\r\n                  (resultSet)=\"searchCall($event)\" (searchEvent)=\"searchChange($event)\">\r\n                </assureclaims-common-search>\r\n              </div>\r\n              <div [style.width.px]=\"paginatorWidth\">\r\n                <assureclaims-common-paginator *ngIf=\"allowPaging && displayPanel\"\r\n                  [totalItems]=\"additionalParams.totalCount\" [itemsPerPage]=\"additionalParams.pageSize\"\r\n                  [currentPage]=\"page\" (nextFunction)=\"pagingCall($event,  pagingAction.Next)\"\r\n                  (prevFunction)=\"pagingCall($event, pagingAction.Prev)\"\r\n                  (firstFunction)=\"pagingCall($event,  pagingAction.First)\"\r\n                  (lastFunction)=\"pagingCall($event,  pagingAction.Last)\" [paginationActions]=\"paginationActions\" style=\"display: flex;\r\n      /* width: 40%; */\r\n      margin-top: 7px;\r\n      margin-bottom: 5px;\r\n      margin-right: 0px;\r\n      margin-left: 0; float: right;\">\r\n                </assureclaims-common-paginator>\r\n\r\n              </div>\r\n\r\n              <div [hidden]=\"!displayPanel\" role=\"refresh\" [matTooltip]=\"globalResource.tltrefresh\" class=\"bar-icon\"\r\n                style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px; position: inherit;\">\r\n                <a target=\"_self\" (click)=\"gridActionChange(gridAction.REFRESH)\">\r\n                  <mat-icon class=\"mat-icon material-icons\">refresh</mat-icon>\r\n                </a>\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"setting\" class=\"bar-icon2\"\r\n                [matTooltip]=\"globalResource['uxmdimenu.gridconfig']\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px;position: inherit;\">\r\n                <a target=\"_self\" [matMenuTriggerFor]=\"gridaction\">\r\n                  <mat-icon class=\"mat-icon material-icons\">settings</mat-icon>\r\n                </a>\r\n                <mat-menu #gridaction=\"matMenu\">\r\n                  <ng-container *ngFor=\"let action of gridActionOptions\">\r\n                    <ng-template *ngIf=\"action.triggerFor;then showBlock; else notShowBlock\">\r\n                    </ng-template>\r\n                    <ng-template #showBlock>\r\n                      <dxc-select (valueChange)=\"visibilityChange($event)\" [(value)]=\"visibilitySelected\"\r\n                        multiple=\"true\" size=\"small\" label=\"\" [options]=\"columnVisibiltyOptions\"></dxc-select>\r\n                    </ng-template>\r\n                    <ng-template #notShowBlock>\r\n                      <span mat-menu-item (click)=\"gridActionChange(action.value)\" *ngIf=\"!action.hide\">\r\n                        <mat-icon aria-hidden=\"false\" aria-label=\"action.label\">{{action.iconName}}</mat-icon>\r\n                        <ng-container\r\n                          *ngIf=\"globalResource[action.name] && globalResource[action.name] !== ''; else noresource\">\r\n                          {{globalResource[action.name]}}\r\n                        </ng-container>\r\n                        <ng-template #noresource>\r\n                          {{action.label}}\r\n                        </ng-template>\r\n                      </span>\r\n                    </ng-template>\r\n                  </ng-container>\r\n                </mat-menu>\r\n              </div>\r\n              <div [hidden]=\"displayPanel\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      margin-top: 20px;position: inherit;\">\r\n                <span (click)=\"openPanel()\">\r\n                  <a target=\"_self\">\r\n                    <span class=\"material-icons\">\r\n                      keyboard_backspace\r\n                    </span>\r\n                  </a>\r\n                </span>\r\n              </div>\r\n            </dxc-box>\r\n          </div>\r\n          <ag-grid-angular #agGrid style=\"max-height: calc(100vh - 370px); min-height: 200px; height: 240px;\" id=\"myGrid\"\r\n\t\t  class=\"ag-theme-balham ag-grid\" [gridOptions]=\"gridOptions\"\r\n            (gridReady)=\"onGridReady($event)\" (columnResized)=\"onColumnResized($event)\"\r\n            (filterChanged)=\"onFilterChanged($event)\" (sortChanged)=\"onSortChanged($event)\"\r\n            (filterModified)=\"onFilterModified($event);\" [frameworkComponents]=\"frameworkComponents\"\r\n            [components]=\"components\" (selectionChanged)=\"onSelectionChanged($event)\" [rowSelection]=\"rowSelection\"\r\n            [suppressRowClickSelection]=\"true\" [defaultColDef]=\"defaultColDef\"\r\n            (firstDataRendered)=\"onFirstDataRendered($event)\" [floatingFilter]=\"false\">\r\n          </ag-grid-angular>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalVisibilityOpen\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"gridColumnModalVisibilityClose()\">\r\n  <h3 matSubheader>{{resource?.columndisplaylabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columndisplaysave\">\r\n    <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <dxc-checkbox [(checked)]=\"!column.hide\" [label]=\"column.headerName\" labelPosition=\"after\"\r\n        (checkedChange)=\"columnSelection(column)\">\r\n      </dxc-checkbox>\r\n      <mat-label>{{column.headerName}}</mat-label>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalOpen\" isCloseVisible=\"true\" (onCloseClick)=\"gridColumnModalClose()\">\r\n  <h3 matSubheader>{{resource?.columneditlabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columneditsave\">\r\n    <!-- <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a> -->\r\n    <assureclaims-common-button iconname=\"save\" (onclick)=\"saveState()\"></assureclaims-common-button>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <mat-form-field class=\"example-full-width\">\r\n        <mat-label>{{column.headerName}}</mat-label>\r\n        <input matInput placeholder=\"column.headerName\" [(ngModel)]=\"column.headerName\" (blur)=\"onHeaderChange(column)\">\r\n      </mat-form-field>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n",
                    changeDetection: ChangeDetectionStrategy.OnPush,
                    styles: [".outer-div{background-color:#fff!important}.box-height{height:50px}.search-box{background-color:#617888!important;margin:2px}.paginator{float:right;position:absolute;right:4%}.bar-icon{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:4%;top:3%}.bar-icon2{display:-webkit-box;display:flex;float:right;height:50px;position:absolute;right:2%;top:3%}.image-icon{display:block;margin-left:18px}dxc-paginator::ng-deep .paginator-container{display:-webkit-box;display:flex;height:50px;background-color:#d1d9e0!important}dxc-paginator::ng-deep .paginator-container button:disabled{background-color:transparent!important;opacity:.3!important}dxc-paginator::ng-deep .labels-container{display:-webkit-box;display:flex;width:100%;-webkit-box-pack:end;justify-content:flex-end;-webkit-box-align:center;align-items:center;margin:0 40px 0 20px;font-size:12px}dxc-paginator::ng-deep .mat-flat-button{padding:8px;min-width:calc(100% - 22px);border-radius:4px;width:100%;line-height:14px;font-size:8px;font-weight:500;white-space:normal;letter-spacing:1px}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}.nameSearch{width:100%;font-size:13px;padding:7px 10px;-webkit-transition:.25s;transition:.25s;background:0 0;outline:initial!important;border-radius:15px;line-height:1;border:1px solid #8f8f8f;color:#3a3a3a;height:initial}.card{border:initial;background:#fff;border-radius:.75rem;box-shadow:0 1px 15px rgba(0,0,0,.04),0 1px 6px rgba(0,0,0,.04)}.buttonHover{background-color:rgba(60,64,67,.08);border-radius:50%;padding:8px;outline:0}.numbers{background-color:rgba(60,64,67,.08);border-radius:4px;height:36px;min-width:80px;outline:0}.grid-card-body{padding:0!important}.grid-margin{margin:0!important}"]
                }] }
    ];
    /** @nocollapse */
    GridComponent.ctorParameters = function () { return [
        { type: GridService },
        { type: Helper },
        { type: ResizeService },
        { type: ConfigurationsetupService },
        { type: ChangeDetectorRef }
    ]; };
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
    return GridComponent;
}(BaseComponent));
export { GridComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9ncmlkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFDL0QsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDRCQUE0QixDQUFDO0FBQzNELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxjQUFjLENBQUM7QUFDNUMsT0FBTyxFQUNMLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFDOUMsdUJBQXVCLEVBQUUsaUJBQWlCLEVBQzFDLFNBQVMsRUFBRSxVQUFVLEVBQ3RCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sS0FBSyxTQUFTLE1BQU0sV0FBVyxDQUFDO0FBRXZDLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxZQUFZLENBQUM7QUFDcEMsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGtDQUFrQyxDQUFDO0FBQy9ELE9BQU8sRUFDVSxTQUFTLEVBQ2IsZ0JBQWdCLEVBQzVCLE1BQU0sOEJBQThCLENBQUM7QUFDdEMsT0FBTyxFQUFZLE9BQU8sRUFBZ0MsTUFBTSwwQ0FBMEMsQ0FBQztBQUMzRyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFFbkQsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBRWxELE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUNuRSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxNQUFNLG9CQUFvQixDQUFDO0FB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QU0sQ0FBQyxTQUFTLENBQUMsc0JBQXNCLEVBQUU7O1FBQzVELGlCQUFpQixHQUFHLGdCQUFnQixDQUFDLENBQUMsQ0FBQyxLQUFLLE1BQU0sQ0FBQyxNQUFNO0lBQy9ELE9BQU8saUJBQWlCLENBQUM7QUFDM0IsQ0FBQzs7Ozs7O0FBR0QsU0FBUyxrQkFBa0IsQ0FBQyxHQUFHLEVBQUUsU0FBUzs7O1FBRXBDLFFBQVEsR0FBRyxHQUFHLENBQUMsS0FBSyxDQUFDLEdBQUcsQ0FBQztJQUM3QixJQUFJLFFBQVEsQ0FBQyxNQUFNLElBQUksQ0FBQyxFQUFFOztZQUVwQixNQUFNLEdBQUcsa0JBQWtCLENBQUMsU0FBUyxDQUFDLEdBQUcsR0FBRzs7WUFDNUMsSUFBSSxHQUFHLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxLQUFLLENBQUMsT0FBTyxDQUFDO1FBRXJDLHlDQUF5QztRQUN6QyxLQUFLLElBQUksQ0FBQyxHQUFHLElBQUksQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEdBQUcsQ0FBQyxHQUFHO1lBQ2xDLDZCQUE2QjtZQUM3QixJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsQ0FBQyxXQUFXLENBQUMsTUFBTSxFQUFFLENBQUMsQ0FBQyxLQUFLLENBQUMsQ0FBQyxFQUFFO2dCQUN6QyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsQ0FBQzthQUNuQjtTQUNGO1FBRUQsR0FBRyxHQUFHLFFBQVEsQ0FBQyxDQUFDLENBQUMsR0FBRyxHQUFHLEdBQUcsSUFBSSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUMsQ0FBQztRQUN6QyxPQUFPLEdBQUcsQ0FBQztLQUNaO1NBQU07UUFDTCxPQUFPLEdBQUcsQ0FBQztLQUNaO0FBQ0gsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IFNlYXJjaENvbXBvbmVudCB9IGZyb20gJy4vLi4vc2VhcmNoL3NlYXJjaC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgUmVzaXplU2VydmljZSB9IGZyb20gJy4vLi4vc2l6ZS1kZXRlY3Rvci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgUGFnaW5nQWN0aW9uIH0gZnJvbSAnLi9ncmlkYWN0aW9uJztcclxuaW1wb3J0IHtcclxuICBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLFxyXG4gIENoYW5nZURldGVjdGlvblN0cmF0ZWd5LCBDaGFuZ2VEZXRlY3RvclJlZiwgT25DaGFuZ2VzLCBEb0NoZWNrLFxyXG4gIFZpZXdDaGlsZCwgRWxlbWVudFJlZiwgQWZ0ZXJWaWV3SW5pdCwgT25EZXN0cm95XHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCAqIGFzIEltbXV0YWJsZSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBTdWJzY3JpcHRpb24gfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgc2F2ZUFzIH0gZnJvbSAnZmlsZS1zYXZlcic7XHJcbmltcG9ydCB7IEdyaWRTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UnO1xyXG5pbXBvcnQge1xyXG4gIElFdmVudFJlcXVlc3QsIEV2ZW50VHlwZSwgSUV2ZW50UmVzcG9uc2UsXHJcbiAgSVJlc291cmNlLCBSb3dTZWxlY3Rpb25UeXBlXHJcbn0gZnJvbSAnLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kLCBJUmVzcG9uc2UsIElBZGRpdGlvbmFsUGFyYW1zIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IENlbGxyZW5kZXJDb21wb25lbnQgfSBmcm9tICcuL2NlbGxyZW5kZXIvY2VsbHJlbmRlci5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcclxuaW1wb3J0IHsgR3JpZE9wdGlvbnMsIENvbERlZiwgTW9kdWxlIH0gZnJvbSAnYWctZ3JpZC1jb21tdW5pdHknO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBJRmlsdGVyIH0gZnJvbSAnLi4vc2VhcmNoL3NlYXJjaC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBFQWN0aW9uIH0gZnJvbSAnLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IGdyaWRhY3Rpb24sIEFjdGlvbiB9IGZyb20gJy4uL2dyaWQvZ3JpZGFjdGlvbic7XHJcbmltcG9ydCBwZGZNYWtlIGZyb20gJ3BkZm1ha2UvYnVpbGQvcGRmbWFrZSc7XHJcbmltcG9ydCBwZGZGb250cyBmcm9tICdwZGZtYWtlL2J1aWxkL3Zmc19mb250cyc7XHJcbnBkZk1ha2UudmZzID0gcGRmRm9udHMucGRmTWFrZS52ZnM7XHJcbmltcG9ydCAqIGFzIFhMU1ggZnJvbSAneGxzeCc7XHJcbmltcG9ydCB7IEJhc2VDb21wb25lbnQgfSBmcm9tICcuLi9iYXNlY29tcG9uZW50JztcclxuaW1wb3J0IHsgZGVsYXksIGZpbHRlciB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1ncmlkJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZ3JpZC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZ3JpZC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuT25QdXNoXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBHcmlkQ29tcG9uZW50IGV4dGVuZHMgQmFzZUNvbXBvbmVudCBpbXBsZW1lbnRzIEFmdGVyVmlld0luaXQsIE9uRGVzdHJveSB7XHJcbiAgQFZpZXdDaGlsZCgnYXNzdXJlZ3JpZCcsIHsgcmVhZDogRWxlbWVudFJlZiwgc3RhdGljOiBmYWxzZSB9KSBmaWVsZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdzZWFyY2hjb21wJywgeyBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaENvbXA6IFNlYXJjaENvbXBvbmVudDtcclxuXHJcbiAgZ3JpZEFwaTtcclxuICBncmlkQ29sdW1uQXBpO1xyXG4gIHBhZ2UgPSAxO1xyXG4gIGZyYW1ld29ya0NvbXBvbmVudHMgPSB7IGNlbGxSZW5kZXJlcjogQ2VsbHJlbmRlckNvbXBvbmVudCB9O1xyXG4gIGNvbXBvbmVudHMgPSB7IHNpbXBsZUNlbGxSZW5kZXJlcjogU2ltcGxlQ2VsbFJlbmRlcmVyIH07XHJcbiAgc2hvd21lbnUgPSBmYWxzZTtcclxuICB0b2dnbGUgPSBJbW11dGFibGUuTWFwKHt9KTtcclxuICBncmlkT3B0aW9uczogR3JpZE9wdGlvbnM7XHJcbiAgcHJpdmF0ZSB3YXRjaGVyU3Vic2NyaXB0aW9uO1xyXG4gIGdyaWRFdmVudFN1YnNjcmlwdGlvbjogU3Vic2NyaXB0aW9uO1xyXG4gIGFkZGl0aW9uYWxQYXJhbXM6IElBZGRpdGlvbmFsUGFyYW1zID0geyBncmlkSWQ6ICcnLCB0b3RhbENvdW50OiAtMSwgcGFnZVNpemU6IDAgfTtcclxuICBjaGVja2VkID0gdHJ1ZTtcclxuICBwYWdpbmF0aW9uQWN0aW9uczogQXJyYXk8c3RyaW5nPiA9IFsncHJldicsICduZXh0JywgJ2ZpcnN0JywgJ2xhc3QnXTtcclxuICB2aXNpYmlsaXR5U2VsZWN0ZWQgPSBbXTtcclxuICBhY3Rpb25TZWxlY3RlZCA9ICcnO1xyXG4gIGNvbHVtblZpc2liaWx0eU9wdGlvbnM6IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfVtdO1xyXG4gIGdyaWRBY3Rpb25PcHRpb25zID0gZ3JpZGFjdGlvbjtcclxuICBncmlkQ29sdW1uTW9kYWxPcGVuID0gZmFsc2U7XHJcbiAgZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSBmYWxzZTtcclxuICBncmlkQWN0aW9uID0gQWN0aW9uO1xyXG4gIHBkZk1ha2UgPSBwZGZNYWtlO1xyXG4gIHJlc291cmNlOiBJUmVzb3VyY2U7XHJcbiAgc2VhcmNoQm94V2lkdGggPSAwO1xyXG4gIHBhZ2luYXRvcldpZHRoID0gMzUwO1xyXG4gIGRlZmF1bHRDb2xEZWY7XHJcbiAgZGlzcGxheVBhbmVsID0gdHJ1ZTtcclxuICBsaW5rczogYW55O1xyXG4gIGZpbHRlclF1ZXJ5OiBIdHRwUGFyYW1zO1xyXG4gIGhpZGVHcmlkU2VjdGlvbiA9IGZhbHNlO1xyXG4gIHBhZ2luZ0FjdGlvbiA9IFBhZ2luZ0FjdGlvbjtcclxuICBzZWFyY2hDcml0ZXJpYTogQXJyYXk8SUZpbHRlcj4gPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICBnbG9iYWxSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLWlucHV0LXJlbmFtZVxyXG4gIEBJbnB1dCgnZ3JpZGlkJykgZ3JpZElkOiBzdHJpbmc7XHJcbiAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1pbnB1dC1yZW5hbWVcclxuICBASW5wdXQoJ2dyaWRyZXF1ZXN0JykgZ3JpZFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncmVzb3VyY2UnKSByZXNwb3VyY2VBUEk6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZ3JpZHN0YXRlcmVxdWVzdCcpIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncGFnaW5nJykgYWxsb3dQYWdpbmcgPSBmYWxzZTtcclxuICBASW5wdXQoJ3NlcnZlcnNpZGVmaWx0ZXInKSBhbGxvd1NlcnZlclNpZGVGaWx0ZXIgPSBmYWxzZTtcclxuICBASW5wdXQoJ2NsaWVudHNpZGVmaWx0ZXInKSBhbGxvd0NsZWludFNpZGVGaWx0ZXIgPSBmYWxzZTtcclxuICBASW5wdXQoJ3NlcnZlcnNpZGVzb3J0JykgYWxsb3dTZXJ2ZXJTaWRlU29ydCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnY2xpZW50c2lkZXNvcnQnKSBhbGxvd0NsaWVudFNpZGVTb3J0ID0gZmFsc2U7XHJcbiAgQElucHV0KCdhbGxvd3Jvd3NlbGVjdGlvbicpIGFsbG93Um93U2VsZWN0aW9uID0gZmFsc2U7XHJcbiAgQElucHV0KCdyb3dzZWxlY3Rpb24nKSByb3dTZWxlY3Rpb24gPSBSb3dTZWxlY3Rpb25UeXBlLlNJTkdMRTtcclxuICBASW5wdXQoJ3dpZHRoJykgd2lkdGggPSAwO1xyXG4gIEBJbnB1dCgnbGFiZWwnKSBsYWJlbCA9ICcnO1xyXG4gIEBJbnB1dCgnc2hhcmVkcGFyYW1ldGVyJykgc2hhcmVkUGFyYW1ldGVyID0gJyc7XHJcbiAgQElucHV0KCkgbm9kZSA9ICcnO1xyXG4gIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tb3V0cHV0LXJlbmFtZVxyXG4gIEBPdXRwdXQoJ2dyaWRFdmVudCcpIGdyaWRFdmVudDogRXZlbnRFbWl0dGVyPElFdmVudFJlc3BvbnNlPiA9IG5ldyBFdmVudEVtaXR0ZXI8SUV2ZW50UmVzcG9uc2U+KCk7XHJcbiAgaW5wdXRWYWx1ZSA9ICcnO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgZ3JpZFNlcnZpY2U6IEdyaWRTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb21tb25TZXJ2aWNlRXZlbnQ6IEhlbHBlcixcclxuICAgIHByaXZhdGUgcmVzaXplU2VydmljZTogUmVzaXplU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjaGFuZ2VEZXRlY29yUmVmOiBDaGFuZ2VEZXRlY3RvclJlZikge1xyXG4gICAgc3VwZXIoKTtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5nbG9iYWxSZXNvdXJjZSA9IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2U7XHJcbiAgICB0aGlzLnJlc2l6ZVNlcnZpY2Uub25SZXNpemUkXHJcbiAgICAgIC5waXBlKGRlbGF5KDApKVxyXG4gICAgICAuc3Vic2NyaWJlKHggPT4ge1xyXG4gICAgICAgIGlmICh4ID4gMikge1xyXG4gICAgICAgICAgdGhpcy5oaWRlR3JpZFNlY3Rpb24gPSBmYWxzZTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5oaWRlR3JpZFNlY3Rpb24gPSB0cnVlO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zID0gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQubG9hZEdyaWRPcHRpb25zKHRoaXMpO1xyXG4gICAgdGhpcy5ncmlkU2VydmljZS5nZXRTdGF0ZSh0aGlzLmdyaWRTdGF0ZVJlcXVlc3QpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzID0gSlNPTi5wYXJzZShyZXNwb25zZSkuY29sdW1ucztcclxuICAgICAgdGhpcy5jb2x1bW5WaXNpYmlsdHlPcHRpb25zID1cclxuICAgICAgICB0aGlzLnByb2Nlc3NDb2x1bW5WaXNpYmlsdHlTdGF0ZSh0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMpO1xyXG4gICAgICBpZiAodGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhLmxlbmd0aCA+IDApIHtcclxuICAgICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRDb2x1bW5EZWZzKHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0UmVzb3VyY2UodGhpcy5yZXNwb3VyY2VBUEkpLnN1YnNjcmliZSgocmVzb3VyY2U6IElSZXNvdXJjZSkgPT4ge1xyXG4gICAgICB0aGlzLnJlc291cmNlID0gcmVzb3VyY2U7XHJcbiAgICB9KTtcclxuXHJcbiAgICBpZiAodGhpcy5hbGxvd1Jvd1NlbGVjdGlvbikge1xyXG4gICAgICB0aGlzLmRlZmF1bHRDb2xEZWYgPSB7XHJcbiAgICAgICAgaGVhZGVyQ2hlY2tib3hTZWxlY3Rpb246IGlzRmlyc3RDb2x1bW4sXHJcbiAgICAgICAgY2hlY2tib3hTZWxlY3Rpb246IGlzRmlyc3RDb2x1bW4sXHJcbiAgICAgIH07XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5ncmlkRXZlbnRTdWJzY3JpcHRpb24gPSB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkRXZlbnRcclxuICAgICAgLnN1YnNjcmliZSgoZ3JpZFJlcXVlc3RFdmVudDogSUV2ZW50UmVxdWVzdCkgPT4ge1xyXG4gICAgICAgIHN3aXRjaCAoZ3JpZFJlcXVlc3RFdmVudC5ldmVudHR5cGUpIHtcclxuICAgICAgICAgIGNhc2UgRXZlbnRUeXBlLlJFTE9BRDpcclxuICAgICAgICAgICAgdGhpcy5ncmlkUmVxdWVzdENhbGwoZ3JpZFJlcXVlc3RFdmVudC5ncmlkQ29uZmlndXJhdGlvbiwgZ3JpZFJlcXVlc3RFdmVudC5ncmlkQ29uZmlndXJhdGlvbi5wYXJhbXMpO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgfVxyXG5cclxuICBuZ09uRGVzdHJveSgpIHtcclxuICAgIHRoaXMuZmlsdGVyUXVlcnkgPSBudWxsO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IG51bGw7XHJcbiAgfVxyXG4gIG9uU2Nyb2xsKCkge1xyXG4gICAgY29uc29sZS5sb2coJ3Njcm9sbGVkISEnKTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuY2FsY1N0eWxlKCk7XHJcbiAgICBjb25zb2xlLmxvZyh0aGlzLmZpZWxkKTtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKCk6IHZvaWQge1xyXG4gICAgLy90aGlzLmdyaWRpZCA9ICcnO1xyXG4gIH1cclxuICBzZWFyY2hDaGFuZ2UgPSAoYWN0aW9uKSA9PiB7XHJcbiAgICBzd2l0Y2ggKGFjdGlvbikge1xyXG4gICAgICBjYXNlIEVBY3Rpb24uRk9DVVM6XHJcbiAgICAgICAgdGhpcy5jYWxjU3R5bGUoZmFsc2UpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3BlblBhbmVsID0gKCkgPT4ge1xyXG4gICAgdGhpcy5jYWxjU3R5bGUodHJ1ZSk7XHJcbiAgfVxyXG5cclxuICBvbkdyaWRSZWFkeShwYXJhbXMpIHtcclxuICAgIHRoaXMuZ3JpZEFwaSA9IHBhcmFtcy5hcGk7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkgPSBwYXJhbXMuY29sdW1uQXBpO1xyXG4gICAgdGhpcy5ncmlkU2VydmljZS5nZXREYXRhKHRoaXMuZ3JpZFJlcXVlc3QsIHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRTZWxlY3RlZFJvd3MgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldENvbHVtbkRlZnModGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzKTtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhID0gcmVzcG9uc2UuX2VtYmVkZGVkW3RoaXMubm9kZV07XHJcbiAgICAgIC8vLy8gdGhpcy5ncmlkSWQgPSAocmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcyAmJiByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zWydncmlkSWQnXSkgPyByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zWydncmlkSWQnXSA6IHRoaXMuZ3JpZElkO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRSb3dEYXRhKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSk7XHJcbiAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy50b3RhbENvdW50ID0gcmVzcG9uc2UudG90YWw7XHJcbiAgICAgIGlmIChyZXNwb25zZS5fbGlua3MgIT09IG51bGwgJiYgcmVzcG9uc2UuX2xpbmtzLnNlbGYgIT09IG51bGwgJiZcclxuICAgICAgICByZXNwb25zZS5fbGlua3Muc2VsZi5fbnVtICE9PSB1bmRlZmluZWQgJiYgcmVzcG9uc2UuX2xpbmtzLnNlbGYuX251bSAhPT0gbnVsbCkge1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLl9saW5rcy5zZWxmLl9udW07XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5hZGRpdGlvbmFsUGFyYW1zLnBhZ2VTaXplID0gcmVzcG9uc2UuY291bnQ7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5saW5rcyA9IHJlc3BvbnNlLl9saW5rcztcclxuICAgICAgLy8vLyB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkQWRkaXRvbmFsUGFyYW1zKHRoaXMuZ3JpZElkLCByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zKTtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICBpZiAodGhpcy5zaGFyZWRQYXJhbWV0ZXIgJiYgcmVzcG9uc2VbdGhpcy5zaGFyZWRQYXJhbWV0ZXJdKSB7XHJcbiAgICAgICAgdGhpcy5sYWJlbCA9IChyZXNwb25zZVt0aGlzLnNoYXJlZFBhcmFtZXRlcl0ubGFiZWwpID9cclxuICAgICAgICAgIHJlc3BvbnNlW3RoaXMuc2hhcmVkUGFyYW1ldGVyXS5sYWJlbCA6IHRoaXMubGFiZWw7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHBhcmFtcy5hcGkgJiYgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KSB7XHJcbiAgICAgICAgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KCk7XHJcbiAgICAgIH1cclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgcGFyYW1zLmFwaS5yZXNldFJvd0hlaWdodHMoKTtcclxuICAgICAgfSwgNTAwKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcblxyXG4gIGNvbHVtblNlbGVjdGlvbihjb2x1bW46IGFueSkge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblZpc2libGUoY29sdW1uLmZpZWxkLCBjb2x1bW4uaGlkZSk7XHJcbiAgICBjb2x1bW4uaGlkZSA9ICFjb2x1bW4uaGlkZTtcclxuICB9XHJcblxyXG4gIHNhdmVTdGF0ZSA9ICgpID0+IHtcclxuICAgIGNvbnN0IGNvbHVtblN0YXRlID0gdGhpcy5ncmlkQ29sdW1uQXBpLmdldENvbHVtblN0YXRlKCk7XHJcbiAgICBjb25zdCBzb3J0U3RhdGUgPSB0aGlzLmdyaWRBcGkuZ2V0U29ydE1vZGVsKCk7XHJcbiAgICBjb25zdCBvcmlnaW5hbENvbHVtblN0YXRlID0gdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzO1xyXG5cclxuICAgIGxldCBjb2xEZWYgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgICBjb2xEZWYgPSBidWlsZENvbHVtblN0YXRlKG9yaWdpbmFsQ29sdW1uU3RhdGUsIGNvbHVtblN0YXRlLCBzb3J0U3RhdGUpO1xyXG4gICAgdGhpcy5ncmlkU2VydmljZS5zYXZlU3RhdGUoY29sRGVmLnRvQXJyYXkoKSwgdGhpcy5ncmlkSWQpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgY29uc29sZS5sb2cocmVzcG9uc2UpO1xyXG4gICAgfSk7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uU3RhdGUoY29sRGVmKTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSBmYWxzZTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgb25GaXJzdERhdGFSZW5kZXJlZChwYXJhbXMpIHtcclxuICAgIGlmIChwYXJhbXMuYXBpICYmIHBhcmFtcy5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCkge1xyXG4gICAgICBwYXJhbXMuYXBpLnNpemVDb2x1bW5zVG9GaXQoKTtcclxuICAgIH1cclxuICB9XHJcbiAgb25TZWxlY3Rpb25DaGFuZ2VkKGV2ZW50KSB7XHJcbiAgICBjb25zdCByb3cgPSBldmVudC5hcGkuZ2V0U2VsZWN0ZWROb2RlcygpO1xyXG4gICAgdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZFNlbGVjdGVkUm93KHJvdyk7XHJcbiAgICBjb25zdCBhcmcgPSB7XHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLlNFTEVDVElPTlxyXG4gICAgfTtcclxuICAgIHRoaXMuZ3JpZEV2ZW50LmVtaXQoYXJnKTtcclxuICB9XHJcblxyXG4gIHJlc3RvcmVzdGF0ZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UucmVzdG9yZVN0YXRlKHRoaXMuZ3JpZElkKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGNvbnN0IGdyaWRDb250ZXh0TWVudSA9IEltbXV0YWJsZS5NYXAoSlNPTi5wYXJzZShyZXNwb25zZSkpO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMgPSBKU09OLnBhcnNlKHJlc3BvbnNlKS5jb2x1bW5zO1xyXG4gICAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uU3RhdGUoSlNPTi5wYXJzZShyZXNwb25zZSkuY29sdW1ucyk7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcGluU2VsZWN0aW9uKGNvbHVtbjogYW55LCBrZXkpIHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5QaW5uZWQoY29sdW1uLmZpZWxkLCBrZXkpO1xyXG4gICAgY29sdW1uLnBpbm5lZCA9IGtleTtcclxuICB9XHJcblxyXG4gIG9uSGVhZGVyQ2hhbmdlID0gKGNvbHVtbjogYW55KSA9PiB7XHJcbiAgICBjb25zdCBjb2wgPSB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkFwaS5nZXRDb2x1bW4oY29sdW1uLmNvbElkKTtcclxuXHJcbiAgICAvLyBvYnRhaW4gdGhlIGNvbHVtbiBkZWZpbml0aW9uIGZyb20gdGhlIGNvbHVtblxyXG4gICAgY29uc3QgY29sRGVmID0gY29sLmdldENvbERlZigpO1xyXG5cclxuICAgIC8vIHVwZGF0ZSB0aGUgaGVhZGVyIG5hbWVcclxuICAgIGNvbERlZi5oZWFkZXJOYW1lID0gY29sdW1uLmhlYWRlck5hbWU7XHJcblxyXG4gICAgLy8gdGhlIGNvbHVtbiBpcyBub3cgdXBkYXRlZC4gdG8gcmVmbGVjdCB0aGUgaGVhZGVyIGNoYW5nZSwgZ2V0IHRoZSBncmlkIHJlZnJlc2ggdGhlIGhlYWRlclxyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkucmVmcmVzaEhlYWRlcigpO1xyXG4gIH1cclxuXHJcbiAgb25GaWx0ZXJDaGFuZ2VkKHBhcm1zKSB7XHJcbiAgICBpZiAoIXRoaXMuYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyKSB7XHJcbiAgICAgIHJldHVybjtcclxuICAgIH1cclxuICAgIGNvbnN0IGZpbHRlck1hbmFnZXIgPSBwYXJtcy5hcGkuZmlsdGVyTWFuYWdlci5hbGxGaWx0ZXJzO1xyXG4gICAgY29uc3QgY29sdW1uczogQXJyYXk8c3RyaW5nPiA9IE9iamVjdC5rZXlzKGZpbHRlck1hbmFnZXIpO1xyXG4gICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIGlmIChjb2x1bW5zLmxlbmd0aCA+IDApIHtcclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGNvbnN0IHF1ZXJ5S2V5cyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMua2V5cygpIDogW107XHJcbiAgICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgICBsZXQgdmFsdWUgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpIDogbnVsbDtcclxuICAgICAgICBpZiAodmFsdWUgPT09IHVuZGVmaW5lZCB8fCB2YWx1ZSA9PSBudWxsKSB7XHJcbiAgICAgICAgICB2YWx1ZSA9IHRoaXMuZmlsdGVyUXVlcnkuZ2V0KGtleSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKGtleSwgdmFsdWUpO1xyXG4gICAgICB9KTtcclxuXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY29sdW1ucy5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNvbnN0IGZpbHRlclZhbCA9IGZpbHRlck1hbmFnZXJbY29sdW1uc1tpXV0uZmlsdGVyUHJvbWlzZS5yZXNvbHV0aW9uLmdldE1vZGVsKCk7XHJcbiAgICAgICAgaWYgKGZpbHRlclZhbCAmJiBmaWx0ZXJWYWwuZmlsdGVyICYmIGZpbHRlclZhbC5maWx0ZXIgIT09ICcnKSB7XHJcbiAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChjb2x1bW5zW2ldLCBmaWx0ZXJWYWwuZmlsdGVyKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25GaWx0ZXJNb2RpZmllZChwYXJtcykge1xyXG4gIH1cclxuXHJcbiAgb25Db2x1bW5SZXNpemVkKGV2ZW50KSB7XHJcbiAgICBpZiAoZXZlbnQuZmluaXNoZWQpIHtcclxuICAgICAgdGhpcy5ncmlkQXBpLnJlc2V0Um93SGVpZ2h0cygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25Tb3J0Q2hhbmdlZChwYXJtcykge1xyXG4gICAgaWYgKCF0aGlzLmFsbG93U2VydmVyU2lkZVNvcnQpIHtcclxuICAgICAgcmV0dXJuO1xyXG4gICAgfVxyXG4gICAgY29uc3Qgc29ydGluTWFuYWdlciA9IHBhcm1zLmFwaS5nZXRTb3J0TW9kZWwoKTtcclxuICAgIGlmIChzb3J0aW5NYW5hZ2VyLmxlbmd0aCA+IDApIHtcclxuICAgICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoJ19zb3J0JywgKHNvcnRpbk1hbmFnZXJbMF0uc29ydCA9PT0gJ2Rlc2MnID8gJy0nIDogJycpICsgc29ydGluTWFuYWdlclswXS5jb2xJZCk7XHJcbiAgICAgIGxldCBxdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG4gICAgICBjb25zdCBmaWx0ZXJRdWVyeUtleXMgPSB0aGlzLmZpbHRlclF1ZXJ5ID8gdGhpcy5maWx0ZXJRdWVyeS5rZXlzKCkgOiBbXTtcclxuICAgICAgcXVlcnlLZXlzID0gWy4uLnF1ZXJ5S2V5cywgLi4uZmlsdGVyUXVlcnlLZXlzXTtcclxuICAgICAgcXVlcnlLZXlzLmZvckVhY2goKGtleSkgPT4ge1xyXG4gICAgICAgIGlmIChrZXkuaW5kZXhPZignX3NvcnQnKSA8IDApIHtcclxuICAgICAgICAgIGxldCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkgOiBudWxsO1xyXG4gICAgICAgICAgaWYgKHZhbHVlID09PSB1bmRlZmluZWQgfHwgdmFsdWUgPT0gbnVsbCkge1xyXG4gICAgICAgICAgICB2YWx1ZSA9IHRoaXMuZmlsdGVyUXVlcnkuZ2V0KGtleSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoZmlsdGVyUXVlcnkuZ2V0KGtleSkgPT09IG51bGwpIHtcclxuICAgICAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5maWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5O1xyXG4gICAgICB0aGlzLmdyaWRVcGRhdGVSZXF1ZXN0Q2FsbCh0aGlzLmdyaWRSZXF1ZXN0LCBmaWx0ZXJRdWVyeSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwYWdpbmdDYWxsID0gKHBhZ2VOdW1iZXI6IG51bWJlciwgYWN0aW9uOiBQYWdpbmdBY3Rpb24pID0+IHtcclxuICAgIGxldCByZWNvcmRGZXRjaExpbms6IElSZXF1ZXN0ID0ge1xyXG4gICAgICB1cmw6ICcnLFxyXG4gICAgICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG4gICAgfVxyXG4gICAgc3dpdGNoIChhY3Rpb24pIHtcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5GaXJzdDpcclxuICAgICAgICByZWNvcmRGZXRjaExpbmsudXJsID0gdGhpcy5saW5rcy5maXJzdC5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLk5leHQ6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MubmV4dC5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLlByZXY6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MucHJldi5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLkxhc3Q6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MubGFzdC5ocmVmO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChyZWNvcmRGZXRjaExpbmsudXJsID09PSBudWxsKSB7XHJcbiAgICAgIHJldHVybjtcclxuICAgIH1cclxuICAgIHRoaXMucGFnZSA9IHBhZ2VOdW1iZXI7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gcmVjb3JkRmV0Y2hMaW5rO1xyXG4gICAgdGhpcy5uZXh0UmVjb3JkKHRoaXMuZ3JpZFJlcXVlc3QpO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoQ2FsbCA9IChzZWFyY2hDcml0ZXJpYTogQXJyYXk8SUZpbHRlcj4pID0+IHtcclxuICAgIGlmICh0aGlzLmFsbG93Q2xlaW50U2lkZUZpbHRlcikge1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRGaWx0ZXJNb2RlbChudWxsKTtcclxuICAgICAgc2VhcmNoQ3JpdGVyaWEuZm9yRWFjaCgoY29sOiBJRmlsdGVyKSA9PiB7XHJcbiAgICAgICAgY29uc3QgZmlsdGVySW5zdGFuY2UgPSB0aGlzLmdyaWRBcGkuZ2V0RmlsdGVySW5zdGFuY2UoY29sLmZpZWxkKTtcclxuICAgICAgICBzd2l0Y2ggKGNvbC50eXBlKSB7XHJcbiAgICAgICAgICBjYXNlICdzdHJpbmcnOlxyXG4gICAgICAgICAgICBmaWx0ZXJJbnN0YW5jZS5zZXRNb2RlbCh7IHR5cGU6ICdjb25zdGFpbnMnLCBmaWx0ZXI6IGNvbC52YWx1ZSB9KTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBjYXNlICdudW1iZXInOlxyXG4gICAgICAgICAgICBmaWx0ZXJJbnN0YW5jZS5zZXRNb2RlbCh7IHR5cGU6ICdlcXVhbHMnLCBmaWx0ZXI6IGNvbC52YWx1ZSB9KTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgICBmaWx0ZXJJbnN0YW5jZS5zZXRNb2RlbCh7IHR5cGU6ICdjb25zdGFpbnMnLCBmaWx0ZXI6IGNvbC52YWx1ZSB9KTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGZpbHRlckluc3RhbmNlLmFwcGx5TW9kZWwoKTtcclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZ3JpZEFwaS5vbkZpbHRlckNoYW5nZWQoKTtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5hbGxvd1NlcnZlclNpZGVGaWx0ZXIpIHtcclxuICAgICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgICAgbGV0IHF1ZXJ5S2V5cyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMua2V5cygpIDogW107XHJcbiAgICAgIGNvbnN0IGZpbHRlclF1ZXJ5S2V5cyA9IHRoaXMuZmlsdGVyUXVlcnkgPyB0aGlzLmZpbHRlclF1ZXJ5LmtleXMoKSA6IFtdO1xyXG4gICAgICBxdWVyeUtleXMgPSBbLi4ucXVlcnlLZXlzLCAuLi5maWx0ZXJRdWVyeUtleXNdO1xyXG4gICAgICBxdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgICAgbGV0IGlzRmlsdGVyS2V5Rm91bmQgPSBmYWxzZTtcclxuICAgICAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMuc2VhcmNoQ3JpdGVyaWEubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICAgIGlmICh0aGlzLnNlYXJjaENyaXRlcmlhW2ldLmZpZWxkLnRvTG93ZXJDYXNlKCkgPT09IGtleS50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICAgIGlzRmlsdGVyS2V5Rm91bmQgPSB0cnVlO1xyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKCFpc0ZpbHRlcktleUZvdW5kKSB7XHJcbiAgICAgICAgICBsZXQgdmFsdWUgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpIDogbnVsbDtcclxuICAgICAgICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHZhbHVlID09IG51bGwpIHtcclxuICAgICAgICAgICAgdmFsdWUgPSB0aGlzLmZpbHRlclF1ZXJ5LmdldChrZXkpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKGZpbHRlclF1ZXJ5LmdldChrZXkpID09PSBudWxsKSB7XHJcbiAgICAgICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuc2V0KGtleSwgdmFsdWUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIGlmIChzZWFyY2hDcml0ZXJpYS5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgc2VhcmNoQ3JpdGVyaWEuZm9yRWFjaChmaWx0ZXIgPT4ge1xyXG4gICAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5zZXQoZmlsdGVyLmZpZWxkLCBmaWx0ZXIudmFsdWUpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIC8vIHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID0gZmlsdGVyUXVlcnk7XHJcbiAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuc2V0KCdzdGFydCcsICcwJyk7XHJcbiAgICAgIHRoaXMuZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeTtcclxuICAgICAgdGhpcy5wYWdlID0gMTtcclxuICAgICAgLy8gaWYgKHRoaXMubGlua3MuZmlyc3QgJiYgdGhpcy5saW5rcy5maXJzdC5ocmVmICE9PSBudWxsKSB7XHJcbiAgICAgIC8vICAgdGhpcy5ncmlkUmVxdWVzdC51cmwgPSB0aGlzLmxpbmtzLmZpcnN0LmhyZWY7XHJcbiAgICAgIC8vIH1cclxuICAgICAgdGhpcy5ncmlkUmVxdWVzdC51cmwgPSByZW1vdmVVUkxQYXJhbWV0ZXIodGhpcy5ncmlkUmVxdWVzdC51cmwsICdzdGFydCcpO1xyXG4gICAgICB0aGlzLmdyaWRVcGRhdGVSZXF1ZXN0Q2FsbCh0aGlzLmdyaWRSZXF1ZXN0LCBmaWx0ZXJRdWVyeSk7XHJcbiAgICAgIHRoaXMuc2VhcmNoQ3JpdGVyaWEgPSBbLi4uc2VhcmNoQ3JpdGVyaWFdO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG4gIHZpc2liaWxpdHlDaGFuZ2UgPSAoZmllbGRzOiBBcnJheTxzdHJpbmc+KSA9PiB7XHJcbiAgICB0aGlzLmNvbHVtblZpc2liaWx0eU9wdGlvbnMuZm9yRWFjaCgoZmllbGQpID0+IHtcclxuICAgICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblZpc2libGUoZmllbGQudmFsdWUsICEoZmllbGRzLmluZGV4T2YoZmllbGQudmFsdWUpIDwgMCkpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBncmlkQWN0aW9uQ2hhbmdlID0gKGFjdGlvbikgPT4ge1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgc3dpdGNoIChwYXJzZUludChhY3Rpb24pKSB7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlNBVkU6XHJcbiAgICAgICAgdGhpcy5zYXZlU3RhdGUoKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uUkVGUkVTSDpcclxuICAgICAgICB0aGlzLmdyaWRBcGkuc2V0U29ydE1vZGVsKG51bGwpO1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQ29tcC5yZW1vdmVBbGwoKTtcclxuICAgICAgICB0aGlzLmZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgICAgICB0aGlzLmZpbHRlclF1ZXJ5ID0gdGhpcy5maWx0ZXJRdWVyeS5zZXQoJ3N0YXJ0JywgJzAnKTtcclxuXHJcbiAgICAgICAgdGhpcy5wYWdlID0gMTtcclxuICAgICAgICAvLyAvLyBpZiAodGhpcy5saW5rcy5maXJzdCAmJiB0aGlzLmxpbmtzLmZpcnN0LmhyZWYgIT09IG51bGwpIHtcclxuICAgICAgICAvLyAvLyAgIHRoaXMuZ3JpZFJlcXVlc3QudXJsID0gdGhpcy5saW5rcy5maXJzdC5ocmVmO1xyXG4gICAgICAgIC8vIC8vIH1cclxuICAgICAgICB0aGlzLmdyaWRSZXF1ZXN0LnVybCA9IHJlbW92ZVVSTFBhcmFtZXRlcih0aGlzLmdyaWRSZXF1ZXN0LnVybCwgJ3N0YXJ0Jyk7XHJcbiAgICAgICAgdGhpcy5ncmlkUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgdGhpcy5maWx0ZXJRdWVyeSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLkVYQ0VMOlxyXG4gICAgICAgIC8vIGNvbnN0IHBhcmFtcyA9IHsgcHJvY2Vzc0NlbGxDYWxsYmFjazogZXhwb3J0VG9Db2x1bW4gfTtcclxuICAgICAgICAvLyB0aGlzLmdyaWRBcGkuZXhwb3J0RGF0YUFzQ3N2KHBhcmFtcyk7XHJcbiAgICAgICAgdGhpcy5leHBvcnRYTFNYKCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlBERjpcclxuICAgICAgICAvLy8vdGhpcy5nZW5lcmF0ZVBkZigpO1xyXG4gICAgICAgIHRoaXMucGRmRXhwb3J0KCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlJFU1RPUkU6XHJcbiAgICAgICAgdGhpcy5yZXN0b3Jlc3RhdGUoKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uRURJVDpcclxuICAgICAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW4gPSB0cnVlO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5WSVNJQklMVFk6XHJcbiAgICAgICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbiA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmFjdGlvblNlbGVjdGVkID0gJyc7XHJcbiAgfVxyXG5cclxuICBwcm9jZXNzQ29sdW1uVmlzaWJpbHR5U3RhdGUoY29sRGVmOiBBcnJheTxDb2xEZWY+KSB7XHJcbiAgICBjb25zdCBvcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH1bXSA9IFtdO1xyXG4gICAgY29sRGVmLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICBjb25zdCBvcHRpb246IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfSA9IHsgdmFsdWU6ICcnIH07XHJcbiAgICAgIG9wdGlvbi52YWx1ZSA9IGNvbC5maWVsZCxcclxuICAgICAgICBvcHRpb24ubGFiZWwgPSBjb2wuaGVhZGVyTmFtZTtcclxuICAgICAgaWYgKCFjb2wuaGlkZSkge1xyXG4gICAgICAgIHRoaXMudmlzaWJpbGl0eVNlbGVjdGVkLnB1c2goY29sLmZpZWxkKTtcclxuICAgICAgfVxyXG4gICAgICBvcHRpb25zLnB1c2gob3B0aW9uKTtcclxuICAgIH1cclxuICAgICk7XHJcbiAgICByZXR1cm4gb3B0aW9ucztcclxuICB9XHJcblxyXG5cclxuICBleHBvcnRYTFNYID0gKCkgPT4ge1xyXG4gICAgY29uc3QgZGF0YSA9IFtcclxuICAgICAgW10gLy8gaGVhZGVyIHJvd1xyXG4gICAgXTtcclxuICAgIGNvbnN0IHJvd3MgPSB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGE7XHJcbiAgICBjb25zdCBzaGVldCA9IHt9O1xyXG4gICAgbGV0IGogPSAwO1xyXG4gICAgY29uc3QgY29sdW1ucyA9IHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcztcclxuICAgIGNvbnN0IGxlZnRDb2wgPSBbXTtcclxuICAgIGNvbnN0IG1pZENvbCA9IFtdO1xyXG4gICAgY29uc3QgcmlnaHRDb2wgPSBbXTtcclxuICAgIGNvbHVtbnMuZm9yRWFjaCgoY29sOiBhbnkpID0+IHtcclxuICAgICAgaWYgKChjb2wuaGVhZGVyTmFtZSkgJiYgKGNvbC5oZWFkZXJOYW1lICE9PSAnJykpIHtcclxuICAgICAgICBpZiAoY29sLnBpbm5lZExlZnQgJiYgY29sLnBpbm5lZExlZnQgPT09IHRydWUpIHtcclxuICAgICAgICAgIGxlZnRDb2wucHVzaChjb2wpO1xyXG4gICAgICAgIH0gZWxzZSBpZiAoY29sLnBpbm5lZFJpZ2h0ICYmIGNvbC5waW5uZWRSaWdodCA9PT0gdHJ1ZSkge1xyXG4gICAgICAgICAgcmlnaHRDb2wucHVzaChjb2wpO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICBtaWRDb2wucHVzaChjb2wpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3QgZmluID0gbGVmdENvbC5jb25jYXQobWlkQ29sKS5jb25jYXQocmlnaHRDb2wpO1xyXG5cclxuICAgIGZpbi5mb3JFYWNoKChjb2wsIGkpID0+IHtcclxuICAgICAgLy8gaGlkZSBjb2x1bW4gaGVhZGVyIGluIGV4cG9ydFxyXG4gICAgICBsZXQgc2hvd0NvbEhlYWRlciA9IHRydWU7XHJcbiAgICAgIGlmIChjb2wuZXhwb3J0VG9Db2wgJiYgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsXHJcbiAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sICE9PSAnJyAmJiBjb2wuZXhwb3J0VG9Db2wgPT09IGZhbHNlKSB7XHJcbiAgICAgICAgc2hvd0NvbEhlYWRlciA9IGZhbHNlO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBpZiAoY29sLmhlYWRlck5hbWUpIHtcclxuICAgICAgICBpZiAoIWNvbC5oaWRlICYmIGNvbC5oZWFkZXJOYW1lICE9PSAnJykge1xyXG4gICAgICAgICAgY29uc3QgbG9jID0gWExTWC51dGlscy5lbmNvZGVfY2VsbCh7XHJcbiAgICAgICAgICAgIHI6IDAsXHJcbiAgICAgICAgICAgIGM6IGpcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgaWYgKHNob3dDb2xIZWFkZXIpIHtcclxuICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICB2OiBjb2wuaGVhZGVyTmFtZVxyXG4gICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICBqKys7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBsZXQgZW5kTG9jO1xyXG4gICAgcm93cy5mb3JFYWNoKChyb3csIHJpKSA9PiB7XHJcblxyXG4gICAgICByaSArPSAxO1xyXG5cclxuICAgICAgbGV0IGNpID0gMDtcclxuICAgICAgZmluLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wuZmllbGQgIT09ICdzZWxlY3Rpb25Sb3dIZWFkZXJDb2wnKSB7XHJcblxyXG4gICAgICAgICAgLy8gaGlkZSBjb2x1bW4gZnJvbSBleHBvcnQgdG8gZXhjZWxcclxuICAgICAgICAgIGxldCBzaG93Q29sID0gdHJ1ZTtcclxuICAgICAgICAgIGlmIChjb2wuZXhwb3J0VG9Db2xcclxuICAgICAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsICYmXHJcbiAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbCAhPT0gJydcclxuICAgICAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sID09PSBmYWxzZSkge1xyXG4gICAgICAgICAgICBzaG93Q29sID0gZmFsc2U7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoc2hvd0NvbCAmJiAhY29sLmhpZGUpIHtcclxuICAgICAgICAgICAgY29uc3QgbG9jID0gWExTWC51dGlscy5lbmNvZGVfY2VsbCh7XHJcbiAgICAgICAgICAgICAgcjogcmksXHJcbiAgICAgICAgICAgICAgYzogY2lcclxuICAgICAgICAgICAgfSk7XHJcblxyXG4gICAgICAgICAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmXHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsICYmXHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sICE9PSAnJyAmJlxyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbC5sZW5ndGggPiAwKSB7XHJcblxyXG4gICAgICAgICAgICAgIGxldCB2YWwgPSAnJztcclxuICAgICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wuZm9yRWFjaChjb2wuZXhwb3J0VG9Db2wsIChpdGVtKSA9PiB7XHJcbiAgICAgICAgICAgICAgICAvLyB2YWwgKz0gcm93LmVudGl0eVtpdGVtLmNvbF07XHJcbiAgICAgICAgICAgICAgICB2YWwgKz0gKHJvdy5lbnRpdHlbaXRlbS5jb2xdXHJcbiAgICAgICAgICAgICAgICAgICYmIHJvdy5lbnRpdHlbaXRlbS5jb2xdICE9IG51bGwpID8gcm93LmVudGl0eVtpdGVtLmNvbF0gKyAnICcgOiAnJztcclxuICAgICAgICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICAgIHY6IHZhbCxcclxuICAgICAgICAgICAgICAgIHQ6ICdzJ1xyXG4gICAgICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgICB9IGVsc2Uge1xyXG5cclxuICAgICAgICAgICAgICAvL2lmIChjb2wuY29sRGVmLnZpc2libGUpIHtcclxuICAgICAgICAgICAgICBzaGVldFtsb2NdID0ge1xyXG4gICAgICAgICAgICAgICAgdjogKChyb3dbY29sLmZpZWxkXSlcclxuICAgICAgICAgICAgICAgICAgJiYgcm93W2NvbC5maWVsZF0gIT0gbnVsbCkgP1xyXG4gICAgICAgICAgICAgICAgICByb3dbY29sLmZpZWxkXSA6ICcnLFxyXG4gICAgICAgICAgICAgICAgdDogJ3MnXHJcbiAgICAgICAgICAgICAgfTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICBlbmRMb2MgPSBsb2M7XHJcbiAgICAgICAgICAgIGNpICs9IDE7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgIH0pO1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCBhYWE6IGFueSA9ICdBMSc7XHJcbiAgICBzaGVldFsnIXJlZiddID0gWExTWC51dGlscy5lbmNvZGVfcmFuZ2Uoe1xyXG4gICAgICBzOiBhYWEsXHJcbiAgICAgIGU6IGVuZExvY1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCB3b3JrYm9vayA9IHtcclxuICAgICAgU2hlZXROYW1lczogWydTaGVldDEnXSxcclxuICAgICAgU2hlZXRzOiB7XHJcbiAgICAgICAgU2hlZXQxOiBzaGVldFxyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gICAgY29uc3Qgd29wdHMgPSB7XHJcbiAgICB9O1xyXG4gICAgY29uc3Qgd2JvdXQgPSBYTFNYLndyaXRlKHdvcmtib29rLCB7XHJcbiAgICAgIGJvb2tUeXBlOiAneGxzeCcsXHJcbiAgICAgIGJvb2tTU1Q6IGZhbHNlLFxyXG4gICAgICB0eXBlOiAnYmluYXJ5J1xyXG4gICAgfSk7XHJcblxyXG4gICAgc2F2ZUFzKG5ldyBCbG9iKFtzMmFiKHdib3V0KV0sIHtcclxuICAgICAgdHlwZTogJydcclxuICAgIH0pLCB0aGlzLmdyaWRJZCArICcueGxzeCcpO1xyXG5cclxuICAgIGZ1bmN0aW9uIHMyYWIocykge1xyXG4gICAgICBjb25zdCBidWYgPSBuZXcgQXJyYXlCdWZmZXIocy5sZW5ndGgpO1xyXG4gICAgICBjb25zdCB2aWV3ID0gbmV3IFVpbnQ4QXJyYXkoYnVmKTtcclxuICAgICAgZm9yICh2YXIgaSA9IDA7IGkgIT0gcy5sZW5ndGg7ICsraSkgdmlld1tpXSA9IHMuY2hhckNvZGVBdChpKSAmIDB4RkY7XHJcbiAgICAgIHJldHVybiBidWY7XHJcbiAgICB9XHJcbiAgfVxyXG4gIC8vIGdyaWRDb2x1bW5Nb2RhbENsb3NlID0gKCkgPT4ge1xyXG5cclxuICAvLyB9XHJcblxyXG4gIGdyaWRDb2x1bW5Nb2RhbENsb3NlID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuID0gIXRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbjtcclxuICB9XHJcblxyXG4gIGdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlDbG9zZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSAhdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbjtcclxuICB9XHJcblxyXG4gIGdlbmVyYXRlUGRmKCkge1xyXG4gICAgbGV0IGtleXNBcnJheSA9IFtdOy8vT2JqZWN0LmtleXModGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhWzBdKTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChjb2x1bW4pID0+IHtcclxuICAgICAga2V5c0FycmF5LnB1c2goY29sdW1uWydmaWVsZCddKTtcclxuICAgIH0pO1xyXG4gICAgbGV0IGRvY3VtZW50RGVmaW5pdGlvbiA9IHtcclxuICAgICAgY29udGVudDogW1xyXG4gICAgICAgIHtcclxuICAgICAgICAgIGxheW91dDogJ2xpZ2h0SG9yaXpvbnRhbExpbmVzJywgLy8gb3B0aW9uYWxcclxuICAgICAgICAgIHRhYmxlOiB7XHJcbiAgICAgICAgICAgIC8vIGhlYWRlcnMgYXJlIGF1dG9tYXRpY2FsbHkgcmVwZWF0ZWQgaWYgdGhlIHRhYmxlIHNwYW5zIG92ZXIgbXVsdGlwbGUgcGFnZXNcclxuICAgICAgICAgICAgLy8geW91IGNhbiBkZWNsYXJlIGhvdyBtYW55IHJvd3Mgc2hvdWxkIGJlIHRyZWF0ZWQgYXMgaGVhZGVyc1xyXG4gICAgICAgICAgICBoZWFkZXJSb3dzOiAxLFxyXG4gICAgICAgICAgICAvLyAgd2lkdGhzOiBbICcqJywgJ2F1dG8nLCAxMDAsICcqJyBdLFxyXG5cclxuICAgICAgICAgICAgYm9keTogW1xyXG4gICAgICAgICAgICBdXHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICBdLFxyXG4gICAgICBzdHlsZXM6IHtcclxuICAgICAgICBmb290ZXJTdHlsZToge1xyXG4gICAgICAgICAgZm9udFNpemU6IDEwLFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIG1hcmdpbjogWzQwLCAwLCAwLCAwXVxyXG4gICAgICAgIH0sXHJcbiAgICAgICAgaGVhZGVyOiB7XHJcbiAgICAgICAgICBmb250U2l6ZTogMjAsXHJcbiAgICAgICAgICBib2xkOiB0cnVlLFxyXG4gICAgICAgICAgbWFyZ2luOiBbNDAsIDIwLCAwLCAwXVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfTtcclxuICAgIGRvY3VtZW50RGVmaW5pdGlvbi5jb250ZW50WzBdLnRhYmxlLmJvZHkucHVzaChrZXlzQXJyYXkpO1xyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3Qgcm93ID0gW107XHJcbiAgICAgIGZvciAobGV0IGogPSAwOyBqIDwga2V5c0FycmF5Lmxlbmd0aDsgaisrKSB7XHJcbiAgICAgICAgY29uc3Qga2V5ID0ga2V5c0FycmF5W2pdO1xyXG4gICAgICAgIHJvdy5wdXNoKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YVtpXVtrZXldKTtcclxuICAgICAgfVxyXG4gICAgICBkb2N1bWVudERlZmluaXRpb24uY29udGVudFswXS50YWJsZS5ib2R5LnB1c2gocm93KTtcclxuICAgIH1cclxuICAgIC8vY29uc3QgZG9jdW1lbnREZWZpbml0aW9uID0geyBjb250ZW50OiAnVGhpcyBpcyBhbiBzYW1wbGUgUERGIHByaW50ZWQgd2l0aCBwZGZNYWtlJyB9O1xyXG4gICAgY29uc3QgdGFibGVMYXlvdXRzID0ge1xyXG4gICAgICBleGFtcGxlTGF5b3V0OiB7XHJcbiAgICAgICAgaExpbmVXaWR0aDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIGlmIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUuYm9keS5sZW5ndGgpIHtcclxuICAgICAgICAgICAgcmV0dXJuIDA7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IG5vZGUudGFibGUuaGVhZGVyUm93cykgPyAyIDogMTtcclxuICAgICAgICB9LFxyXG4gICAgICAgIHZMaW5lV2lkdGg6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoKSA/IDIgOiAxO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgaExpbmVDb2xvcjogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLmJvZHkubGVuZ3RoKSA/ICdibGFjaycgOiAnZ3JheSc7XHJcbiAgICAgICAgfSxcclxuICAgICAgICBwYWRkaW5nTGVmdDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLndpZHRocy5sZW5ndGgpID8gJ2JsYWNrJyA6ICdncmF5JztcclxuICAgICAgICB9LFxyXG4gICAgICAgIHBhZGRpbmdSaWdodDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoIC0gMSkgPyAwIDogODtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH07XHJcbiAgICB0aGlzLnBkZk1ha2UuY3JlYXRlUGRmKGRvY3VtZW50RGVmaW5pdGlvbiwgdGFibGVMYXlvdXRzKS5vcGVuKCk7XHJcbiAgfVxyXG5cclxuICBwZGZFeHBvcnQgPSAoKSA9PiB7XHJcbiAgICBjb25zdCBleHBvcnRDb2x1bW5IZWFkZXJzID0gdGhpcy5nZXRDb2x1bW5IZWFkZXJzKCk7XHJcbiAgICBjb25zdCBleHBvcnREYXRhID0gdGhpcy5nZXREYXRhKGV4cG9ydENvbHVtbkhlYWRlcnMpO1xyXG4gICAgY29uc3QgZG9jRGVmaW5pdGlvbiA9IHRoaXMucHJlcGFyZUFzUGRmKGV4cG9ydENvbHVtbkhlYWRlcnMsIGV4cG9ydERhdGEpO1xyXG4gICAgY29uc3QgaXNJRU9yRWRnZSA9IC9tc2llXFxzfHRyaWRlbnRcXC98ZWRnZVxcLy9pLnRlc3Qod2luZG93Lm5hdmlnYXRvci51c2VyQWdlbnQpXHJcblxyXG4gICAgaWYgKGlzSUVPckVkZ2UpIHtcclxuICAgICAgdGhpcy5kb3dubG9hZFBERih0aGlzLmxhYmVsLCBkb2NEZWZpbml0aW9uKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHBkZk1ha2UuY3JlYXRlUGRmKGRvY0RlZmluaXRpb24pLm9wZW4oKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGRvd25sb2FkUERGID0gKGZpbGVOYW1lLCBkb2NEZWZpbml0aW9uKSA9PiB7XHJcbiAgICBjb25zdCBEID0gZG9jdW1lbnQ7XHJcbiAgICBjb25zdCBhID0gRC5jcmVhdGVFbGVtZW50KCdhJyk7XHJcbiAgICBjb25zdCBzdHJNaW1lVHlwZSA9ICdhcHBsaWNhdGlvbi9vY3RldC1zdHJlYW07Y2hhcnNldD11dGYtOCc7XHJcbiAgICBsZXQgcmF3RmlsZTtcclxuICAgIGxldCBpZVZlcnNpb247XHJcblxyXG4gICAgaWVWZXJzaW9uID0gLypAY2Nfb24hQCovZmFsc2UgfHwgISFkb2N1bWVudFsnZG9jdW1lbnRNb2RlJ107XHJcblxyXG4gICAgY29uc3QgZG9jID0gcGRmTWFrZS5jcmVhdGVQZGYoZG9jRGVmaW5pdGlvbik7XHJcbiAgICBsZXQgYmxvYjtcclxuXHJcbiAgICBkb2MuZ2V0QnVmZmVyKChidWZmZXIpID0+IHtcclxuICAgICAgYmxvYiA9IG5ldyBCbG9iKFtidWZmZXJdKTtcclxuXHJcbiAgICAgIC8vIElFMTArXHJcbiAgICAgIGlmIChuYXZpZ2F0b3IubXNTYXZlQmxvYikge1xyXG4gICAgICAgIHJldHVybiBuYXZpZ2F0b3IubXNTYXZlQmxvYihcclxuICAgICAgICAgIGJsb2IsIGZpbGVOYW1lXHJcbiAgICAgICAgKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgLy8gUHJldmlvdXNseTogICYmIGllVmVyc2lvbiA8IDEwXHJcbiAgICAgIC8vIGllVmVyc2lvbiBub3cgcmV0dXJucyBhIGJvb2xlYW4gZm9yIHRoZVxyXG4gICAgICAvLyBzYWtlIG9mIHNhbml0eS4gV2UganVzdCBjaGVjayBgbXNTYXZlQmxvYmAgZmlyc3QuXHJcbiAgICAgIGlmIChpZVZlcnNpb24pIHtcclxuICAgICAgICBjb25zdCBmcmFtZSA9IEQuY3JlYXRlRWxlbWVudCgnaWZyYW1lJyk7XHJcbiAgICAgICAgZG9jdW1lbnQuYm9keS5hcHBlbmRDaGlsZChmcmFtZSk7XHJcblxyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQub3BlbigndGV4dC9odG1sJywgJ3JlcGxhY2UnKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50LndyaXRlKGJsb2IpO1xyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQuY2xvc2UoKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmZvY3VzKCk7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5kb2N1bWVudC5leGVjQ29tbWFuZCgnU2F2ZUFzJywgdHJ1ZSwgZmlsZU5hbWUpO1xyXG5cclxuICAgICAgICBkb2N1bWVudC5ib2R5LnJlbW92ZUNoaWxkKGZyYW1lKTtcclxuICAgICAgICByZXR1cm4gdHJ1ZTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRDb2x1bW5IZWFkZXJzID0gKCkgPT4ge1xyXG4gICAgbGV0IGhlYWRlcnMgPSBbXTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcbiAgICAgIGlmICgoIWdyaWRDb2wuaGlkZSkgJiZcclxuICAgICAgICBncmlkQ29sLmV4cG9ydGVyU3VwcHJlc3NFeHBvcnQgIT09IHRydWUpIHtcclxuICAgICAgICBoZWFkZXJzLnB1c2goe1xyXG4gICAgICAgICAgbmFtZTogZ3JpZENvbC5maWVsZCxcclxuICAgICAgICAgIGRpc3BsYXlOYW1lOiBncmlkQ29sLmhlYWRlck5hbWUsXHJcbiAgICAgICAgICB3aWR0aDogZ3JpZENvbC53aWR0aCxcclxuICAgICAgICAgIGV4cG9ydFRvQ29sOiBncmlkQ29sLmdyaWRDb2wsXHJcbiAgICAgICAgICBhbGlnbjogZ3JpZENvbC50eXBlID09PSAnbnVtYmVyJyA/ICdyaWdodCcgOiAnbGVmdCdcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBoZWFkZXJzID0gaGVhZGVycy5zbGljZSgwLCAxMCk7XHJcbiAgICByZXR1cm4gaGVhZGVycztcclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoY29sdW1uSGVhZGVyKSA9PiB7XHJcbiAgICBjb25zdCBkYXRhID0gW107XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEuZm9yRWFjaCgocm93LCBpbmRleCkgPT4ge1xyXG4gICAgICBpZiAocm93LmV4cG9ydGVyRW5hYmxlRXhwb3J0aW5nICE9PSBmYWxzZSkge1xyXG4gICAgICAgIGNvbnN0IGV4dHJhY3RlZFJvdyA9IFtdO1xyXG4gICAgICAgIGNvbHVtbkhlYWRlci5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcblxyXG4gICAgICAgICAgY29uc3QgY2VsbFZhbHVlID0gcm93W2dyaWRDb2wubmFtZV07XHJcbiAgICAgICAgICBjb25zdCBleHRyYWN0ZWRGaWVsZCA9IHtcclxuICAgICAgICAgICAgdmFsdWU6XHJcbiAgICAgICAgICAgICAgdGhpcy5leHBvcnRlckZpZWxkQ2FsbGJhY2socm93LCBncmlkQ29sLCBjZWxsVmFsdWUpXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgZXh0cmFjdGVkUm93LnB1c2goZXh0cmFjdGVkRmllbGQpO1xyXG4gICAgICAgIH0pO1xyXG5cclxuICAgICAgICBkYXRhLnB1c2goZXh0cmFjdGVkUm93KTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gZGF0YTtcclxuICB9XHJcblxyXG4gIGZvcm1hdFJvd0FzUGRmID0gKCkgPT4ge1xyXG4gICAgcmV0dXJuIChyb3cpID0+IHtcclxuICAgICAgcmV0dXJuIHJvdy5tYXAodGhpcy5mb3JtYXRGaWVsZEFzUGRmU3RyaW5nKTtcclxuICAgIH07XHJcbiAgfVxyXG5cclxuICBwcmVwYXJlQXNQZGYgPSAoZXhwb3J0Q29sdW1uSGVhZGVycywgZXhwb3J0RGF0YSkgPT4ge1xyXG4gICAgY29uc3QgaGVhZGVyV2lkdGhzID0gdGhpcy5jYWxjdWxhdGVQZGZIZWFkZXJXaWR0aHMoZXhwb3J0Q29sdW1uSGVhZGVycyk7XHJcblxyXG4gICAgY29uc3QgaGVhZGVyQ29sdW1ucyA9IGV4cG9ydENvbHVtbkhlYWRlcnMubWFwKChoZWFkZXIpID0+IHtcclxuICAgICAgcmV0dXJuIHsgdGV4dDogaGVhZGVyLmhlYWRlck5hbWUgPT09IHVuZGVmaW5lZCA/IGhlYWRlci5kaXNwbGF5TmFtZSA6IGhlYWRlci5oZWFkZXJOYW1lLCBzdHlsZTogJ3RhYmxlSGVhZGVyJyB9O1xyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3Qgc3RyaW5nRGF0YSA9IGV4cG9ydERhdGEubWFwKHRoaXMuZm9ybWF0Um93QXNQZGYoKSk7XHJcblxyXG4gICAgY29uc3QgYWxsRGF0YSA9IFtoZWFkZXJDb2x1bW5zXS5jb25jYXQoc3RyaW5nRGF0YSk7XHJcblxyXG4gICAgbGV0IGRvY0RlZmluaXRpb246IGFueSA9IHtcclxuICAgICAgcGFnZU9yaWVudGF0aW9uOiAnbGFuZHNjYXBlJyxcclxuICAgICAgcGFnZVNpemU6ICdBNCcsXHJcbiAgICAgIGNvbnRlbnQ6IFt7XHJcbiAgICAgICAgc3R5bGU6ICd0YWJsZVN0eWxlJyxcclxuICAgICAgICB0YWJsZToge1xyXG4gICAgICAgICAgaGVhZGVyUm93czogMSxcclxuICAgICAgICAgIHdpZHRoczogaGVhZGVyV2lkdGhzLFxyXG4gICAgICAgICAgYm9keTogYWxsRGF0YVxyXG4gICAgICAgIH1cclxuICAgICAgfV0sXHJcbiAgICAgIHN0eWxlczoge1xyXG4gICAgICAgIHRhYmxlU3R5bGU6IHtcclxuICAgICAgICAgIHBhZGRpbmc6IFswLCAwLCAwLCAwXVxyXG4gICAgICAgIH0sXHJcbiAgICAgICAgdGFibGVIZWFkZXI6IHtcclxuICAgICAgICAgIGZvbnRTaXplOiA5LFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIGl0YWxpY3M6IGZhbHNlLFxyXG4gICAgICAgICAgY29sb3I6ICdibGFjaydcclxuICAgICAgICB9XHJcbiAgICAgIH0sXHJcbiAgICAgIGRlZmF1bHRTdHlsZToge1xyXG4gICAgICAgIGZvbnRTaXplOiA3XHJcbiAgICAgIH1cclxuICAgIH07XHJcblxyXG5cclxuXHJcbiAgICBkb2NEZWZpbml0aW9uLmhlYWRlciA9IHtcclxuICAgICAgdGV4dDogdGhpcy5sYWJlbCxcclxuICAgICAgc3R5bGU6ICdoZWFkZXJTdHlsZSdcclxuICAgIH07XHJcblxyXG4gICAgLy8vL2lmIChncmlkLm9wdGlvbnMuZXhwb3J0ZXJQZGZGb290ZXIpIHtcclxuICAgIGRvY0RlZmluaXRpb24uZm9vdGVyID0ge1xyXG4gICAgICB0ZXh0OiAnY3VycmVudFBhZ2UudG9TdHJpbmcoKSArIHBhZ2VDb3VudC50b1N0cmluZygpJyxcclxuICAgICAgc3R5bGU6ICdmb290ZXJTdHlsZSdcclxuICAgIH07XHJcbiAgICAvLy8vIH1cclxuXHJcbiAgICAvLy8vICBkb2NEZWZpbml0aW9uID0gKCkgPT4ge1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuZm9vdGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDAsIDAsIDBdXHJcbiAgICB9O1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuaGVhZGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDIwLCAwLCAwXVxyXG4gICAgfTtcclxuICAgIC8vLy8gcmV0dXJuIGRvY0RlZmluaXRpb247XHJcbiAgICAvLy8vIH07XHJcbiAgICByZXR1cm4gZG9jRGVmaW5pdGlvbjtcclxuXHJcbiAgfVxyXG5cclxuXHJcbiAgY2FsY3VsYXRlUGRmSGVhZGVyV2lkdGhzID0gKGV4cG9ydEhlYWRlcnMpID0+IHtcclxuICAgIGxldCBiYXNlR3JpZFdpZHRoID0gMDtcclxuICAgIGV4cG9ydEhlYWRlcnMuZm9yRWFjaCgodmFsdWUpID0+IHtcclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnbnVtYmVyJykge1xyXG4gICAgICAgIGJhc2VHcmlkV2lkdGggKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGxldCBleHRyYUNvbHVtbnMgPSAwO1xyXG4gICAgZXhwb3J0SGVhZGVycy5mb3JFYWNoKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodmFsdWUud2lkdGggPT09ICcqJykge1xyXG4gICAgICAgIGV4dHJhQ29sdW1ucyArPSAxMDA7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnc3RyaW5nJyAmJiB2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pKSB7XHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgICAgIGNvbnN0IHBlcmNlbnQgPSBwYXJzZUludCh2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pWzBdKTtcclxuXHJcbiAgICAgICAgdmFsdWUud2lkdGggPSBiYXNlR3JpZFdpZHRoICogcGVyY2VudCAvIDEwMDtcclxuICAgICAgICBleHRyYUNvbHVtbnMgKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGNvbnN0IGdyaWRXaWR0aCA9IGJhc2VHcmlkV2lkdGggKyBleHRyYUNvbHVtbnM7XHJcblxyXG4gICAgcmV0dXJuIGV4cG9ydEhlYWRlcnMubWFwKChoZWFkZXIpID0+IHtcclxuICAgICAgcmV0dXJuIGhlYWRlci53aWR0aCA9PT0gJyonID8gaGVhZGVyLndpZHRoIDogaGVhZGVyLndpZHRoICpcclxuICAgICAgICA2NzUgLyBncmlkV2lkdGg7XHJcbiAgICB9KTtcclxuXHJcbiAgfVxyXG5cclxuICBleHBvcnRlckZpZWxkQ2FsbGJhY2sgPSAocm93LCBjb2wsIHZhbHVlKSA9PiB7XHJcbiAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbFxyXG4gICAgICAmJiBjb2wuZXhwb3J0VG9Db2wgIT09ICcnKSB7XHJcbiAgICAgIGxldCB2YWwgPSAnJztcclxuXHJcbiAgICAgIGNvbC5leHBvcnRUb0NvbC5mb3JFYWNoKChpdGVtKSA9PiB7XHJcbiAgICAgICAgdmFsICs9IHJvd1tpdGVtLmNvbF0gPyByb3dbaXRlbS5jb2xdICsgJyAnIDogJyc7XHJcbiAgICAgIH0pO1xyXG4gICAgICB2YWx1ZSA9IHZhbC50cmltKCk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdmFsdWU7XHJcbiAgfVxyXG4gIGZvcm1hdEZpZWxkQXNQZGZTdHJpbmcgPSAoZmllbGQpID0+IHtcclxuICAgIGxldCByZXR1cm5WYWw7XHJcbiAgICBpZiAoZmllbGQudmFsdWUgPT0gbnVsbCkgeyAvLyB3ZSB3YW50IHRvIGNhdGNoIGFueXRoaW5nIG51bGwtaXNoLCBoZW5jZSBqdXN0ID09IG5vdCA9PT1cclxuICAgICAgcmV0dXJuVmFsID0gJyc7XHJcbiAgICB9IGVsc2UgaWYgKHR5cGVvZiAoZmllbGQudmFsdWUpID09PSAnbnVtYmVyJykge1xyXG4gICAgICByZXR1cm5WYWwgPSBmaWVsZC52YWx1ZS50b1N0cmluZygpO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ2Jvb2xlYW4nKSB7XHJcbiAgICAgIHJldHVyblZhbCA9IChmaWVsZC52YWx1ZSA/ICdUUlVFJyA6ICdGQUxTRScpO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ3N0cmluZycpIHtcclxuICAgICAgcmV0dXJuVmFsID0gZmllbGQudmFsdWUucmVwbGFjZSgvXCIvZywgJ1wiXCInKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVyblZhbCA9IEpTT04uc3RyaW5naWZ5KGZpZWxkLnZhbHVlKS5yZXBsYWNlKC9eXCIvLCAnJykucmVwbGFjZSgvXCIkLywgJycpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChmaWVsZC5hbGlnbm1lbnQgJiYgdHlwZW9mIChmaWVsZC5hbGlnbm1lbnQpID09PSAnc3RyaW5nJykge1xyXG4gICAgICByZXR1cm5WYWwgPSB7IHRleHQ6IHJldHVyblZhbCwgYWxpZ25tZW50OiBmaWVsZC5hbGlnbm1lbnQgfTtcclxuICAgIH1cclxuXHJcbiAgICByZXR1cm4gcmV0dXJuVmFsO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBncmlkVXBkYXRlUmVxdWVzdENhbGwgPSAocmVxdWVzdDogSVJlcXVlc3QsIGZpbHRlclF1ZXJ5OiBIdHRwUGFyYW1zKTogYW55ID0+IHtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3RDYWxsKHJlcXVlc3QsIGZpbHRlclF1ZXJ5KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ3JpZFJlcXVlc3RDYWxsID0gKGdyaWRSZXF1ZXN0OiBJUmVxdWVzdCwgZmlsdGVyUXVlcnk6IEh0dHBQYXJhbXMpID0+IHtcclxuICAgIHRoaXMud2F0Y2hlclN1YnNjcmlwdGlvbiA9IHRoaXMuZ3JpZFNlcnZpY2UuZ2V0RGF0YShncmlkUmVxdWVzdCwgZmlsdGVyUXVlcnkpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhID0gcmVzcG9uc2UuX2VtYmVkZGVkW3RoaXMubm9kZV07XHJcbiAgICAgIC8vL3RoaXMuZ3JpZElkID0gcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtc1snZ3JpZElkJ107XHJcbiAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy50b3RhbENvdW50ID0gcmVzcG9uc2UudG90YWw7XHJcbiAgICAgIGlmIChyZXNwb25zZS5fbGlua3MgIT09IG51bGwgJiYgcmVzcG9uc2UuX2xpbmtzLnNlbGYgIT09IG51bGwgJiZcclxuICAgICAgICByZXNwb25zZS5fbGlua3Muc2VsZi5fbnVtICE9PSB1bmRlZmluZWQgJiYgcmVzcG9uc2UuX2xpbmtzLnNlbGYuX251bSAhPT0gbnVsbCkge1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLl9saW5rcy5zZWxmLl9udW07XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5hZGRpdGlvbmFsUGFyYW1zLnBhZ2VTaXplID0gcmVzcG9uc2UuY291bnQ7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5saW5rcyA9IHJlc3BvbnNlLl9saW5rcztcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Um93RGF0YSh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEpO1xyXG4gICAgICAvLy8gdGhpcy5hZGRpdGlvbmFsUGFyYW1zID0gcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcztcclxuICAgICAgLy8vdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZEFkZGl0b25hbFBhcmFtcyh0aGlzLmdyaWRJZCwgcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcyk7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgICAgaWYgKHRoaXMuZ3JpZEFwaS5hcGkgJiYgdGhpcy5ncmlkQXBpLmFwaS5zaXplQ29sdW1uc1RvRml0KSB7XHJcbiAgICAgICAgdGhpcy5ncmlkQXBpLmFwaS5zaXplQ29sdW1uc1RvRml0KCk7XHJcbiAgICAgIH1cclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgdGhpcy5ncmlkQXBpLmFwaS5yZXNldFJvd0hlaWdodHMoKTtcclxuICAgICAgfSwgNTAwKTtcclxuICAgICAgdGhpcy53YXRjaGVyU3Vic2NyaXB0aW9uLnVuc3Vic2NyaWJlKCk7XHJcbiAgICB9KTtcclxuICB9XHJcbiAgcHJpdmF0ZSBuZXh0UmVjb3JkID0gKHBhZ2VSZXF1ZXN0OiBJUmVxdWVzdCkgPT4ge1xyXG4gICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIC8vIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKCdQYWdlTnVtYmVyJywgcGFnZU51bWJlcik7XHJcbiAgICAvLyBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZCgnc3RhcnQnLCBwYWdlTnVtYmVyKTtcclxuXHJcbiAgICBsZXQgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgIGNvbnN0IGZpbHRlclF1ZXJ5S2V5cyA9IHRoaXMuZmlsdGVyUXVlcnkgPyB0aGlzLmZpbHRlclF1ZXJ5LmtleXMoKSA6IFtdO1xyXG4gICAgcXVlcnlLZXlzID0gWy4uLnF1ZXJ5S2V5cywgLi4uZmlsdGVyUXVlcnlLZXlzXTtcclxuICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgaWYgKChrZXkgYXMgc3RyaW5nICE9PSAnc3RhcnQnKSAmJiAoa2V5IGFzIHN0cmluZyAhPT0gJ1BhZ2VOdW1iZXInKSkge1xyXG4gICAgICAgIGxldCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkgOiBudWxsO1xyXG4gICAgICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHZhbHVlID09IG51bGwpIHtcclxuICAgICAgICAgIHZhbHVlID0gdGhpcy5maWx0ZXJRdWVyeS5nZXQoa2V5KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKGZpbHRlclF1ZXJ5LmdldChrZXkpID09PSBudWxsKSB7XHJcbiAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChrZXksIHZhbHVlKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gICAgdGhpcy5maWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5O1xyXG4gICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwocGFnZVJlcXVlc3QsIGZpbHRlclF1ZXJ5KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgY2FsY1N0eWxlID0gKGRpc3BsYXlQYW5lbFY6IGJvb2xlYW4gPSB0cnVlKSA9PiB7XHJcbiAgICBpZiAodGhpcy53aWR0aCA9PT0gMCkge1xyXG4gICAgICB0aGlzLndpZHRoID0gdGhpcy5maWVsZC5uYXRpdmVFbGVtZW50LmNsaWVudFdpZHRoO1xyXG4gICAgfVxyXG4gICAgY29uc3Qgd2lkdGhMZWZ0ID0gdGhpcy53aWR0aCAtIHRoaXMucGFnaW5hdG9yV2lkdGg7XHJcbiAgICBpZiAod2lkdGhMZWZ0IDwgNDAwKSB7XHJcbiAgICAgIGlmICghZGlzcGxheVBhbmVsVikge1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSB0aGlzLndpZHRoIC0gMTAwO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSAzNTA7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5kaXNwbGF5UGFuZWwgPSBkaXNwbGF5UGFuZWxWO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5zZWFyY2hCb3hXaWR0aCA9IHdpZHRoTGVmdCAtIDQwO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50Q2FsbCA9IChjb2xEZWY6IGFueSwgZGF0YTogYW55LCBldmVudFR5cGU6IGFueSkgPT4ge1xyXG4gICAgY29uc3QgYXJnID0ge1xyXG4gICAgICBjZWxsOiBjb2xEZWYsXHJcbiAgICAgIGRhdGEsXHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLkNMSUNLXHJcbiAgICB9O1xyXG4gICAgdGhpcy5ncmlkRXZlbnQuZW1pdChhcmcpO1xyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gU2ltcGxlQ2VsbFJlbmRlcmVyKHBhcmFtcykge1xyXG4gIGNvbnN0IGVEaXYgPSBkb2N1bWVudC5jcmVhdGVFbGVtZW50KCdkaXYnKTtcclxuICBlRGl2LmlubmVySFRNTCA9ICc8c3BhbiBjbGFzcz1cIm15LWNzcy1jbGFzc1wiPjxiPjxhIGNsYXNzPVwiYnRuLXNpbXBsZVwiPicgKyBwYXJhbXMuZGF0YVtwYXJhbXMuY29sRGVmLmZpZWxkXSArICc8L2EgPjwvYj48L3NwYW4+JztcclxuICBjb25zdCBlQnV0dG9uID0gZURpdi5xdWVyeVNlbGVjdG9yQWxsKCcuYnRuLXNpbXBsZScpWzBdO1xyXG5cclxuICBlQnV0dG9uLmFkZEV2ZW50TGlzdGVuZXIoJ2NsaWNrJywgKCkgPT4ge1xyXG4gICAgcGFyYW1zLmNvbnRleHQuY29tcG9uZW50UGFyZW50LmdyaWRFdmVudENhbGwocGFyYW1zLmNvbERlZiwgcGFyYW1zLmRhdGEsICdjbGljaycpXHJcbiAgfSk7XHJcblxyXG4gIHJldHVybiBlRGl2O1xyXG59XHJcblxyXG5cclxuXHJcbmZ1bmN0aW9uIGJ1aWxkQ29sdW1uU3RhdGUob3JpZ2luYWxDb2x1bW5TdGF0ZSwgY29sdW1uU3RhdGUsIHNvcnRTdGF0ZSkge1xyXG4gIGxldCBjb2xEZWYgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgZm9yIChsZXQgaSA9IDA7IGkgPCBjb2x1bW5TdGF0ZS5sZW5ndGg7IGkrKykge1xyXG4gICAgY29uc3QgY29sdW1uID0gb3JpZ2luYWxDb2x1bW5TdGF0ZS5maWx0ZXIoeCA9PiB4LmZpZWxkID09PSBjb2x1bW5TdGF0ZVtpXS5jb2xJZClbMF07XHJcbiAgICBpZiAoY29sdW1uKSB7XHJcbiAgICAgIGNvbERlZiA9IGNvbERlZi5wdXNoKHtcclxuICAgICAgICBjb2xJZDogY29sdW1uU3RhdGVbaV0uY29sSWQsXHJcbiAgICAgICAgaGVhZGVyTmFtZTogY29sdW1uLmhlYWRlck5hbWUgPyBjb2x1bW4uaGVhZGVyTmFtZS5yZXBsYWNlKCc6JywgJycpIDogJycsXHJcbiAgICAgICAgZmllbGQ6IGNvbHVtblN0YXRlW2ldLmNvbElkLFxyXG4gICAgICAgIG1pbldpZHRoOiBjb2x1bW4ubWluV2lkdGgsXHJcbiAgICAgICAgd2lkdGg6IGNvbHVtblN0YXRlW2ldLndpZHRoLFxyXG4gICAgICAgIGZpbHRlcjogY29sdW1uLmZpbHRlcixcclxuICAgICAgICBoaWRlOiBjb2x1bW5TdGF0ZVtpXS5oaWRlLFxyXG4gICAgICAgIGNlbGxSZW5kZXJlcjogY29sdW1uLmNlbGxSZW5kZXJlcixcclxuICAgICAgICBmaWx0ZXJQYXJhbXM6IGNvbHVtbi5maWx0ZXJQYXJhbXMsXHJcbiAgICAgICAgc3VwcHJlc3NGaWx0ZXI6IGNvbHVtbi5zdXBwcmVzc0ZpbHRlcixcclxuICAgICAgICBzb3J0YWJsZTogY29sdW1uLnNvcnRhYmxlLFxyXG4gICAgICAgIGF1dG9IZWlnaHQ6IGNvbHVtbi5hdXRvSGVpZ2h0LFxyXG4gICAgICAgIGNlbGxDbGFzczogY29sdW1uLmNlbGxDbGFzcyxcclxuICAgICAgICBkcmFnZ2FibGU6IGNvbHVtbi5kcmFnZ2FibGUsXHJcbiAgICAgICAgcmVzaXplYWJsZTogY29sdW1uLnJlc2l6ZWFibGUsXHJcbiAgICAgICAgcGlubmVkOiBjb2x1bW5TdGF0ZVtpXS5waW5uZWRcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZXR1cm4gY29sRGVmO1xyXG59XHJcblxyXG5mdW5jdGlvbiBleHBvcnRUb0NvbHVtbihwYXJhbXMpIHtcclxuICBpZiAocGFyYW1zLmNvbHVtbi5jb2xEZWYuZXhwb3J0VG9Db2wpIHtcclxuICAgIGxldCB2YWwgPSAnJztcclxuICAgIHBhcmFtcy5jb2x1bW4uY29sRGVmLmV4cG9ydFRvQ29sLmZvckVhY2goKGNvbHVtbikgPT4ge1xyXG4gICAgICB2YWwgKz0gcGFyYW1zLm5vZGUuZGF0YVtjb2x1bW4ubmFtZV0gPyBwYXJhbXMubm9kZS5kYXRhW2NvbHVtbi5uYW1lXSA6ICcnO1xyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gdmFsO1xyXG4gIH0gZWxzZSB7XHJcbiAgICByZXR1cm4gcGFyYW1zLnZhbHVlO1xyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gaXNGaXJzdENvbHVtbihwYXJhbXMpIHtcclxuICBjb25zdCBkaXNwbGF5ZWRDb2x1bW5zID0gcGFyYW1zLmNvbHVtbkFwaS5nZXRBbGxEaXNwbGF5ZWRDb2x1bW5zKCk7XHJcbiAgY29uc3QgdGhpc0lzRmlyc3RDb2x1bW4gPSBkaXNwbGF5ZWRDb2x1bW5zWzBdID09PSBwYXJhbXMuY29sdW1uO1xyXG4gIHJldHVybiB0aGlzSXNGaXJzdENvbHVtbjtcclxufVxyXG5cclxuXHJcbmZ1bmN0aW9uIHJlbW92ZVVSTFBhcmFtZXRlcih1cmwsIHBhcmFtZXRlcikge1xyXG4gIC8vcHJlZmVyIHRvIHVzZSBsLnNlYXJjaCBpZiB5b3UgaGF2ZSBhIGxvY2F0aW9uL2xpbmsgb2JqZWN0XHJcbiAgdmFyIHVybHBhcnRzID0gdXJsLnNwbGl0KCc/Jyk7XHJcbiAgaWYgKHVybHBhcnRzLmxlbmd0aCA+PSAyKSB7XHJcblxyXG4gICAgdmFyIHByZWZpeCA9IGVuY29kZVVSSUNvbXBvbmVudChwYXJhbWV0ZXIpICsgJz0nO1xyXG4gICAgdmFyIHBhcnMgPSB1cmxwYXJ0c1sxXS5zcGxpdCgvWyY7XS9nKTtcclxuXHJcbiAgICAvL3JldmVyc2UgaXRlcmF0aW9uIGFzIG1heSBiZSBkZXN0cnVjdGl2ZVxyXG4gICAgZm9yICh2YXIgaSA9IHBhcnMubGVuZ3RoOyBpLS0gPiAwOykge1xyXG4gICAgICAvL2lkaW9tIGZvciBzdHJpbmcuc3RhcnRzV2l0aFxyXG4gICAgICBpZiAocGFyc1tpXS5sYXN0SW5kZXhPZihwcmVmaXgsIDApICE9PSAtMSkge1xyXG4gICAgICAgIHBhcnMuc3BsaWNlKGksIDEpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgdXJsID0gdXJscGFydHNbMF0gKyAnPycgKyBwYXJzLmpvaW4oJyYnKTtcclxuICAgIHJldHVybiB1cmw7XHJcbiAgfSBlbHNlIHtcclxuICAgIHJldHVybiB1cmw7XHJcbiAgfVxyXG59XHJcbiJdfQ==