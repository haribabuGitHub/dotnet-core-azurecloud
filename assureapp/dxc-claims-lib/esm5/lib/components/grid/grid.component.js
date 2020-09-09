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
        _this.gridReqURL = '';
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
            _this.gridRequest.methodtype = recordFetchLink.methodtype;
            _this.gridRequest.url = _this.gridReqURL;
            _this.nextRecord(_this.gridRequest, pageNumber);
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
                _this.searchCriteria = tslib_1.__spread(searchCriteria);
                /** @type {?} */
                var parmsQueryReq_1 = new HttpParams();
                /** @type {?} */
                var initialQueryKeys = _this.gridRequest.params ? _this.gridRequest.params.keys() : [];
                initialQueryKeys.forEach((/**
                 * @param {?} key
                 * @return {?}
                 */
                function (key) {
                    if (key.indexOf('_sort') < 0) {
                        parmsQueryReq_1 = parmsQueryReq_1.append(key, _this.gridRequest.params.get(key));
                    }
                }));
                if (searchCriteria.length > 0) {
                    searchCriteria.forEach((/**
                     * @param {?} filter
                     * @return {?}
                     */
                    function (filter) {
                        if (parmsQueryReq_1.has(filter.field)) {
                            parmsQueryReq_1 = parmsQueryReq_1.delete(filter.field);
                        }
                        parmsQueryReq_1 = parmsQueryReq_1.set(filter.field, filter.value);
                    }));
                }
                /** @type {?} */
                var sortinManager = _this.gridApi.getSortModel();
                if (sortinManager !== null && sortinManager.length > 0) {
                    if (parmsQueryReq_1.has('_sort')) {
                        parmsQueryReq_1.delete('_sort');
                    }
                    parmsQueryReq_1 = parmsQueryReq_1.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
                }
                if (parmsQueryReq_1.has('start')) {
                    parmsQueryReq_1.delete('start');
                }
                parmsQueryReq_1 = parmsQueryReq_1.set('start', '0');
                _this.page = 1;
                _this.gridRequest.url = _this.gridReqURL;
                _this.gridUpdateRequestCall(_this.gridRequest, parmsQueryReq_1);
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
                    _this.searchCriteria = new Array();
                    _this.searchComp.removeAll();
                    _this.filterQuery = new HttpParams();
                    /** @type {?} */
                    var queryKeys = _this.gridRequest.params ? _this.gridRequest.params.keys() : [];
                    if (queryKeys.length > 0) {
                        queryKeys.forEach((/**
                         * @param {?} key
                         * @return {?}
                         */
                        function (key) {
                            /** @type {?} */
                            var value = _this.gridRequest.params ? _this.gridRequest.params.get(key) : null;
                            _this.filterQuery = _this.filterQuery.set(key, value);
                        }));
                    }
                    _this.filterQuery = _this.filterQuery.set('start', '0');
                    _this.page = 1;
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
            headers = headers.slice(0, 11);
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
         * @param {?} pageNumber
         * @return {?}
         */
        function (pageRequest, pageNumber) {
            /** @type {?} */
            var parmsQueryReq = new HttpParams();
            /** @type {?} */
            var initialQueryKeys = _this.gridRequest.params ? _this.gridRequest.params.keys() : [];
            initialQueryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            function (key) {
                if (key.indexOf('_sort') < 0) {
                    parmsQueryReq = parmsQueryReq.append(key, _this.gridRequest.params.get(key));
                }
            }));
            if (_this.searchCriteria.length > 0) {
                _this.searchCriteria.forEach((/**
                 * @param {?} filter
                 * @return {?}
                 */
                function (filter) {
                    if (parmsQueryReq.has(filter.field)) {
                        parmsQueryReq = parmsQueryReq.delete(filter.field);
                    }
                    parmsQueryReq = parmsQueryReq.set(filter.field, filter.value);
                }));
            }
            /** @type {?} */
            var sortinManager = _this.gridApi.getSortModel();
            if (sortinManager !== null && sortinManager.length > 0) {
                if (parmsQueryReq.has('_sort')) {
                    parmsQueryReq.delete('_sort');
                }
                parmsQueryReq = parmsQueryReq.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
            }
            if (parmsQueryReq.has('start')) {
                parmsQueryReq = parmsQueryReq.delete('start');
            }
            parmsQueryReq = parmsQueryReq.set('start', (pageNumber - 1).toString());
            _this.gridUpdateRequestCall(pageRequest, parmsQueryReq);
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
        this.gridReqURL = this.gridRequest.url;
        // this.gridReqParams = this.gridRequest.params;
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
            var parmsQueryReq_2 = new HttpParams();
            parmsQueryReq_2 = parmsQueryReq_2.append('_sort', (sortinManager[0].sort === 'desc' ? '-' : '') + sortinManager[0].colId);
            /** @type {?} */
            var initialQueryKeys = this.gridRequest.params ? this.gridRequest.params.keys() : [];
            // // const filterQueryKeys = this.filterQuery ? this.filterQuery.keys() : [];
            initialQueryKeys.forEach((/**
             * @param {?} key
             * @return {?}
             */
            function (key) {
                if (key.indexOf('_sort') < 0) {
                    parmsQueryReq_2 = parmsQueryReq_2.append(key, _this.gridRequest.params.get(key));
                }
            }));
            if (this.searchCriteria.length > 0) {
                this.searchCriteria.forEach((/**
                 * @param {?} filter
                 * @return {?}
                 */
                function (filter) {
                    if (parmsQueryReq_2.has(filter.field)) {
                        parmsQueryReq_2 = parmsQueryReq_2.delete(filter.field);
                    }
                    parmsQueryReq_2 = parmsQueryReq_2.set(filter.field, filter.value);
                }));
            }
            if (parmsQueryReq_2.has('start')) {
                parmsQueryReq_2.delete('start');
            }
            parmsQueryReq_2 = parmsQueryReq_2.set('start', (this.page - 1).toString());
            this.gridUpdateRequestCall(this.gridRequest, parmsQueryReq_2);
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
                    selector: 'dxc-claims-grid',
                    template: "<div class=\"row mb-4 grid-margin\">\r\n  <div class=\"col-12 mb-4\">\r\n    <div class=\"card\">\r\n      <div class=\"card-body grid-card-body\">\r\n        <div class=\"paginator-container\" #assuregrid>\r\n          <div className=\"test-case\" id=\"fillParent-size\" class=\"outer-div\">\r\n            <dxc-box size=\"fillParent\" margin=\"\" padding=\"\">\r\n              <div [style.width.px]=\"searchBoxWidth\">\r\n                <dxc-claims-search #searchcomp [widthcontent]=\"searchBoxWidth\" [filterList]=\"gridOptions?.columnDefs\"\r\n                  (resultSet)=\"searchCall($event)\" (searchEvent)=\"searchChange($event)\">\r\n                </dxc-claims-search>\r\n              </div>\r\n              <div [style.width.px]=\"paginatorWidth\">\r\n                <dxc-claims-paginator *ngIf=\"allowPaging && displayPanel\"\r\n                  [totalItems]=\"additionalParams.totalCount\" [itemsPerPage]=\"additionalParams.pageSize\"\r\n                  [currentPage]=\"page\" (nextFunction)=\"pagingCall($event,  pagingAction.Next)\"\r\n                  (prevFunction)=\"pagingCall($event, pagingAction.Prev)\"\r\n                  (firstFunction)=\"pagingCall($event,  pagingAction.First)\"\r\n                  (lastFunction)=\"pagingCall($event,  pagingAction.Last)\" [paginationActions]=\"paginationActions\" style=\"display: flex;\r\n      /* width: 40%; */\r\n      margin-top: 7px;\r\n      margin-bottom: 5px;\r\n      margin-right: 0px;\r\n      margin-left: 0; float: right;\">\r\n                </dxc-claims-paginator>\r\n\r\n              </div>\r\n\r\n              <div [hidden]=\"!displayPanel\" role=\"refresh\" [matTooltip]=\"globalResource.tltrefresh\" class=\"bar-icon\"\r\n                style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px; position: inherit;\">\r\n                <a target=\"_self\" (click)=\"gridActionChange(gridAction.REFRESH)\">\r\n                  <mat-icon class=\"mat-icon material-icons\">refresh</mat-icon>\r\n                </a>\r\n              </div>\r\n              <div [hidden]=\"!displayPanel\" role=\"setting\" class=\"bar-icon2\"\r\n                [matTooltip]=\"globalResource['uxmdimenu.gridconfig']\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      right:0;\r\n      float: right;\r\n      margin-top: 20px;position: inherit;\">\r\n                <a target=\"_self\" [matMenuTriggerFor]=\"gridaction\">\r\n                  <mat-icon class=\"mat-icon material-icons\">settings</mat-icon>\r\n                </a>\r\n                <mat-menu #gridaction=\"matMenu\">\r\n                  <ng-container *ngFor=\"let action of gridActionOptions\">\r\n                    <ng-template *ngIf=\"action.triggerFor;then showBlock; else notShowBlock\">\r\n                    </ng-template>\r\n                    <ng-template #showBlock>\r\n                      <dxc-select (valueChange)=\"visibilityChange($event)\" [(value)]=\"visibilitySelected\"\r\n                        multiple=\"true\" size=\"small\" label=\"\" [options]=\"columnVisibiltyOptions\"></dxc-select>\r\n                    </ng-template>\r\n                    <ng-template #notShowBlock>\r\n                      <span mat-menu-item (click)=\"gridActionChange(action.value)\" *ngIf=\"!action.hide\">\r\n                        <mat-icon aria-hidden=\"false\" aria-label=\"action.label\">{{action.iconName}}</mat-icon>\r\n                        <ng-container\r\n                          *ngIf=\"globalResource[action.name] && globalResource[action.name] !== ''; else noresource\">\r\n                          {{globalResource[action.name]}}\r\n                        </ng-container>\r\n                        <ng-template #noresource>\r\n                          {{action.label}}\r\n                        </ng-template>\r\n                      </span>\r\n                    </ng-template>\r\n                  </ng-container>\r\n                </mat-menu>\r\n              </div>\r\n              <div [hidden]=\"displayPanel\" style=\"display: flex;\r\n      /* width: 5%; */\r\n      text-align: center;\r\n      margin-right: 15px;\r\n      margin-top: 20px;position: inherit;\">\r\n                <span (click)=\"openPanel()\">\r\n                  <a target=\"_self\">\r\n                    <span class=\"material-icons\">\r\n                      keyboard_backspace\r\n                    </span>\r\n                  </a>\r\n                </span>\r\n              </div>\r\n            </dxc-box>\r\n          </div>\r\n          <ag-grid-angular #agGrid style=\"max-height: calc(100vh - 370px); min-height: 200px; height: 240px;\" id=\"myGrid\"\r\n\t\t  class=\"ag-theme-balham ag-grid\" [gridOptions]=\"gridOptions\"\r\n            (gridReady)=\"onGridReady($event)\" (columnResized)=\"onColumnResized($event)\"\r\n            (filterChanged)=\"onFilterChanged($event)\" (sortChanged)=\"onSortChanged($event)\"\r\n            (filterModified)=\"onFilterModified($event);\" [frameworkComponents]=\"frameworkComponents\"\r\n            [components]=\"components\" (selectionChanged)=\"onSelectionChanged($event)\" [rowSelection]=\"rowSelection\"\r\n            [suppressRowClickSelection]=\"true\" [defaultColDef]=\"defaultColDef\"\r\n            (firstDataRendered)=\"onFirstDataRendered($event)\" [floatingFilter]=\"false\">\r\n          </ag-grid-angular>\r\n        </div>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</div>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalVisibilityOpen\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"gridColumnModalVisibilityClose()\">\r\n  <h3 matSubheader>{{resource?.columndisplaylabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columndisplaysave\">\r\n    <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <dxc-checkbox [(checked)]=\"!column.hide\" [label]=\"column.headerName\" labelPosition=\"after\"\r\n        (checkedChange)=\"columnSelection(column)\">\r\n      </dxc-checkbox>\r\n      <mat-label>{{column.headerName}}</mat-label>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n\r\n<dxc-dialog *ngIf=\"gridColumnModalOpen\" isCloseVisible=\"true\" (onCloseClick)=\"gridColumnModalClose()\">\r\n  <h3 matSubheader>{{resource?.columneditlabel}}</h3>\r\n  <mat-divider></mat-divider>\r\n  <span matTooltip=\"resource?.columneditsave\">\r\n    <!-- <a target=\"_self\" (click)=\"saveState()\">\r\n      <img matPrefix class=\"prefixElement image-icon\" src=\"../assets/images/save-black-36dp.svg\" />\r\n    </a> -->\r\n    <dxc-claims-button iconname=\"save\" (onclick)=\"saveState()\"></dxc-claims-button>\r\n  </span>\r\n  <mat-list>\r\n    <mat-list-item *ngFor=\"let column of gridOptions.columnDefs\">\r\n      <mat-icon matListIcon>class</mat-icon>\r\n      <mat-form-field class=\"example-full-width\">\r\n        <mat-label>{{column.headerName}}</mat-label>\r\n        <input matInput placeholder=\"column.headerName\" [(ngModel)]=\"column.headerName\" (blur)=\"onHeaderChange(column)\">\r\n      </mat-form-field>\r\n    </mat-list-item>\r\n  </mat-list>\r\n</dxc-dialog>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2dyaWQvZ3JpZC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLGVBQWUsRUFBVyxNQUFNLDhCQUE4QixDQUFDO0FBQ3hFLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHFEQUFxRCxDQUFDO0FBQ2hHLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUMzRCxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sY0FBYyxDQUFDO0FBQzVDLE9BQU8sRUFDTCxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQzlDLHVCQUF1QixFQUFFLGlCQUFpQixFQUMxQyxTQUFTLEVBQUUsVUFBVSxFQUN0QixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEtBQUssU0FBUyxNQUFNLFdBQVcsQ0FBQztBQUV2QyxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sWUFBWSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxrQ0FBa0MsQ0FBQztBQUMvRCxPQUFPLEVBQ1UsU0FBUyxFQUNiLGdCQUFnQixFQUM1QixNQUFNLDhCQUE4QixDQUFDO0FBQ3RDLE9BQU8sRUFBWSxPQUFPLEVBQWdDLE1BQU0sMENBQTBDLENBQUM7QUFDM0csT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDeEUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBRW5ELE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFDbkUsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUsTUFBTSxvQkFBb0IsQ0FBQztBQUN4RCxPQUFPLE9BQU8sTUFBTSx1QkFBdUIsQ0FBQztBQUM1QyxPQUFPLFFBQVEsTUFBTSx5QkFBeUIsQ0FBQztBQUMvQyxPQUFPLENBQUMsR0FBRyxHQUFHLFFBQVEsQ0FBQyxPQUFPLENBQUMsR0FBRyxDQUFDO0FBQ25DLE9BQU8sS0FBSyxJQUFJLE1BQU0sTUFBTSxDQUFDO0FBQzdCLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUNqRCxPQUFPLEVBQUUsS0FBSyxFQUFVLE1BQU0sZ0JBQWdCLENBQUM7QUFFL0M7SUFNbUMseUNBQWE7SUEyRDlDLHVCQUNVLFdBQXdCLEVBQ3hCLGtCQUEwQixFQUMxQixhQUE0QixFQUM1QixNQUFpQyxFQUNqQyxnQkFBbUM7UUFMN0MsWUFNRSxpQkFBTyxTQUNSO1FBTlMsaUJBQVcsR0FBWCxXQUFXLENBQWE7UUFDeEIsd0JBQWtCLEdBQWxCLGtCQUFrQixDQUFRO1FBQzFCLG1CQUFhLEdBQWIsYUFBYSxDQUFlO1FBQzVCLFlBQU0sR0FBTixNQUFNLENBQTJCO1FBQ2pDLHNCQUFnQixHQUFoQixnQkFBZ0IsQ0FBbUI7UUExRDdDLFVBQUksR0FBRyxDQUFDLENBQUM7UUFDVCx5QkFBbUIsR0FBRyxFQUFFLFlBQVksRUFBRSxtQkFBbUIsRUFBRSxDQUFDO1FBQzVELGdCQUFVLEdBQUcsRUFBRSxrQkFBa0IsRUFBRSxrQkFBa0IsRUFBRSxDQUFDO1FBQ3hELGNBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsWUFBTSxHQUFHLFNBQVMsQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLENBQUM7UUFJM0Isc0JBQWdCLEdBQXNCLEVBQUUsTUFBTSxFQUFFLEVBQUUsRUFBRSxVQUFVLEVBQUUsQ0FBQyxDQUFDLEVBQUUsUUFBUSxFQUFFLENBQUMsRUFBRSxDQUFDO1FBQ2xGLGFBQU8sR0FBRyxJQUFJLENBQUM7UUFDZix1QkFBaUIsR0FBa0IsQ0FBQyxNQUFNLEVBQUUsTUFBTSxFQUFFLE9BQU8sRUFBRSxNQUFNLENBQUMsQ0FBQztRQUNyRSx3QkFBa0IsR0FBRyxFQUFFLENBQUM7UUFDeEIsb0JBQWMsR0FBRyxFQUFFLENBQUM7UUFFcEIsdUJBQWlCLEdBQUcsVUFBVSxDQUFDO1FBQy9CLHlCQUFtQixHQUFHLEtBQUssQ0FBQztRQUM1QixtQ0FBNkIsR0FBRyxLQUFLLENBQUM7UUFDdEMsZ0JBQVUsR0FBRyxNQUFNLENBQUM7UUFDcEIsYUFBTyxHQUFHLE9BQU8sQ0FBQztRQUVsQixvQkFBYyxHQUFHLENBQUMsQ0FBQztRQUNuQixvQkFBYyxHQUFHLEdBQUcsQ0FBQztRQUVyQixrQkFBWSxHQUFHLElBQUksQ0FBQztRQUdwQixxQkFBZSxHQUFHLEtBQUssQ0FBQztRQUN4QixrQkFBWSxHQUFHLFlBQVksQ0FBQztRQUM1QixvQkFBYyxHQUFtQixJQUFJLEtBQUssRUFBVyxDQUFDO1FBRTlDLGdCQUFVLEdBQUcsRUFBRSxDQUFDO1FBUVAsaUJBQVcsR0FBRyxLQUFLLENBQUM7UUFDViwyQkFBcUIsR0FBRyxLQUFLLENBQUM7UUFDOUIsMkJBQXFCLEdBQUcsS0FBSyxDQUFDO1FBQ2hDLHlCQUFtQixHQUFHLEtBQUssQ0FBQztRQUM1Qix5QkFBbUIsR0FBRyxLQUFLLENBQUM7UUFDekIsdUJBQWlCLEdBQUcsS0FBSyxDQUFDO1FBQy9CLGtCQUFZLEdBQUcsZ0JBQWdCLENBQUMsTUFBTSxDQUFDO1FBQzlDLFdBQUssR0FBRyxDQUFDLENBQUM7UUFDVixXQUFLLEdBQUcsRUFBRSxDQUFDO1FBQ0QscUJBQWUsR0FBRyxFQUFFLENBQUM7UUFDdEMsVUFBSSxHQUFHLEVBQUUsQ0FBQzs7UUFFRSxlQUFTLEdBQWlDLElBQUksWUFBWSxFQUFrQixDQUFDO1FBQ2xHLGdCQUFVLEdBQUcsRUFBRSxDQUFDO1FBc0VoQixrQkFBWTs7OztRQUFHLFVBQUMsTUFBTTtZQUNwQixRQUFRLE1BQU0sRUFBRTtnQkFDZCxLQUFLLE9BQU8sQ0FBQyxLQUFLO29CQUNoQixLQUFJLENBQUMsU0FBUyxDQUFDLEtBQUssQ0FBQyxDQUFDO29CQUN0QixNQUFNO2dCQUNSO29CQUNFLE1BQU07YUFDVDtRQUNILENBQUMsRUFBQTtRQUVELGVBQVM7OztRQUFHO1lBQ1YsS0FBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLENBQUMsQ0FBQztRQUN2QixDQUFDLEVBQUE7UUF1Q0QsZUFBUzs7O1FBQUc7O2dCQUNKLFdBQVcsR0FBRyxLQUFJLENBQUMsYUFBYSxDQUFDLGNBQWMsRUFBRTs7Z0JBQ2pELFNBQVMsR0FBRyxLQUFJLENBQUMsT0FBTyxDQUFDLFlBQVksRUFBRTs7Z0JBQ3ZDLG1CQUFtQixHQUFHLEtBQUksQ0FBQyxXQUFXLENBQUMsVUFBVTs7Z0JBRW5ELE1BQU0sR0FBRyxTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQztZQUMvQixNQUFNLEdBQUcsZ0JBQWdCLENBQUMsbUJBQW1CLEVBQUUsV0FBVyxFQUFFLFNBQVMsQ0FBQyxDQUFDO1lBQ3ZFLEtBQUksQ0FBQyxXQUFXLENBQUMsU0FBUyxDQUFDLE1BQU0sQ0FBQyxPQUFPLEVBQUUsRUFBRSxLQUFJLENBQUMsTUFBTSxDQUFDLENBQUMsU0FBUzs7OztZQUFDLFVBQUMsUUFBUTtnQkFDM0UsT0FBTyxDQUFDLEdBQUcsQ0FBQyxRQUFRLENBQUMsQ0FBQztZQUN4QixDQUFDLEVBQUMsQ0FBQztZQUNILEtBQUksQ0FBQyxhQUFhLENBQUMsY0FBYyxDQUFDLE1BQU0sQ0FBQyxDQUFDO1lBQzFDLEtBQUksQ0FBQyw2QkFBNkIsR0FBRyxLQUFLLENBQUM7WUFDM0MsS0FBSSxDQUFDLG1CQUFtQixHQUFHLEtBQUssQ0FBQztRQUNuQyxDQUFDLEVBQUE7UUFnQkQsa0JBQVk7OztRQUFHO1lBQ2IsS0FBSSxDQUFDLFdBQVcsQ0FBQyxZQUFZLENBQUMsS0FBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDLFNBQVM7Ozs7WUFBQyxVQUFDLFFBQVE7O29CQUN0RCxlQUFlLEdBQUcsU0FBUyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLFFBQVEsQ0FBQyxDQUFDO2dCQUMzRCxLQUFJLENBQUMsV0FBVyxDQUFDLFVBQVUsR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFDLFFBQVEsQ0FBQyxDQUFDLE9BQU8sQ0FBQztnQkFDM0QsS0FBSSxDQUFDLGFBQWEsQ0FBQyxjQUFjLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxRQUFRLENBQUMsQ0FBQyxPQUFPLENBQUMsQ0FBQztnQkFDaEUsS0FBSSxDQUFDLGdCQUFnQixDQUFDLFlBQVksRUFBRSxDQUFDO1lBQ3ZDLENBQUMsRUFBQyxDQUFDO1FBQ0wsQ0FBQyxFQUFBO1FBT0Qsb0JBQWM7Ozs7UUFBRyxVQUFDLE1BQVc7O2dCQUNyQixHQUFHLEdBQUcsS0FBSSxDQUFDLFdBQVcsQ0FBQyxTQUFTLENBQUMsU0FBUyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUM7OztnQkFHeEQsTUFBTSxHQUFHLEdBQUcsQ0FBQyxTQUFTLEVBQUU7WUFFOUIseUJBQXlCO1lBQ3pCLE1BQU0sQ0FBQyxVQUFVLEdBQUcsTUFBTSxDQUFDLFVBQVUsQ0FBQztZQUV0QywyRkFBMkY7WUFDM0YsS0FBSSxDQUFDLFdBQVcsQ0FBQyxHQUFHLENBQUMsYUFBYSxFQUFFLENBQUM7UUFDdkMsQ0FBQyxFQUFBO1FBMEVELGdCQUFVOzs7OztRQUFHLFVBQUMsVUFBa0IsRUFBRSxNQUFvQjs7Z0JBQ2hELGVBQWUsR0FBYTtnQkFDOUIsR0FBRyxFQUFFLEVBQUU7Z0JBQ1AsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO2FBQ3hCO1lBQ0QsUUFBUSxNQUFNLEVBQUU7Z0JBQ2QsS0FBSyxLQUFJLENBQUMsWUFBWSxDQUFDLEtBQUs7b0JBQzFCLGVBQWUsQ0FBQyxHQUFHLEdBQUcsS0FBSSxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsSUFBSSxDQUFDO29CQUM1QyxNQUFNO2dCQUNSLEtBQUssS0FBSSxDQUFDLFlBQVksQ0FBQyxJQUFJO29CQUN6QixlQUFlLENBQUMsR0FBRyxHQUFHLEtBQUksQ0FBQyxLQUFLLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQztvQkFDM0MsTUFBTTtnQkFDUixLQUFLLEtBQUksQ0FBQyxZQUFZLENBQUMsSUFBSTtvQkFDekIsZUFBZSxDQUFDLEdBQUcsR0FBRyxLQUFJLENBQUMsS0FBSyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUM7b0JBQzNDLE1BQU07Z0JBQ1IsS0FBSyxLQUFJLENBQUMsWUFBWSxDQUFDLElBQUk7b0JBQ3pCLGVBQWUsQ0FBQyxHQUFHLEdBQUcsS0FBSSxDQUFDLEtBQUssQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDO29CQUMzQyxNQUFNO2dCQUNSO29CQUNFLE1BQU07YUFDVDtZQUVELElBQUksZUFBZSxDQUFDLEdBQUcsS0FBSyxJQUFJLEVBQUU7Z0JBQ2hDLE9BQU87YUFDUjtZQUdELEtBQUksQ0FBQyxJQUFJLEdBQUcsVUFBVSxDQUFDO1lBQ3ZCLEtBQUksQ0FBQyxXQUFXLENBQUMsVUFBVSxHQUFHLGVBQWUsQ0FBQyxVQUFVLENBQUM7WUFDekQsS0FBSSxDQUFDLFdBQVcsQ0FBQyxHQUFHLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQztZQUN2QyxLQUFJLENBQUMsVUFBVSxDQUFDLEtBQUksQ0FBQyxXQUFXLEVBQUUsVUFBVSxDQUFDLENBQUM7UUFDaEQsQ0FBQyxFQUFBO1FBRUQsZ0JBQVU7Ozs7UUFBRyxVQUFDLGNBQThCO1lBQzFDLElBQUksS0FBSSxDQUFDLHFCQUFxQixFQUFFO2dCQUM5QixLQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxjQUFjLENBQUMsSUFBSSxDQUFDLENBQUM7Z0JBQzFDLGNBQWMsQ0FBQyxPQUFPOzs7O2dCQUFDLFVBQUMsR0FBWTs7d0JBQzVCLGNBQWMsR0FBRyxLQUFJLENBQUMsT0FBTyxDQUFDLGlCQUFpQixDQUFDLEdBQUcsQ0FBQyxLQUFLLENBQUM7b0JBQ2hFLFFBQVEsR0FBRyxDQUFDLElBQUksRUFBRTt3QkFDaEIsS0FBSyxRQUFROzRCQUNYLGNBQWMsQ0FBQyxRQUFRLENBQUMsRUFBRSxJQUFJLEVBQUUsV0FBVyxFQUFFLE1BQU0sRUFBRSxHQUFHLENBQUMsS0FBSyxFQUFFLENBQUMsQ0FBQzs0QkFDbEUsTUFBTTt3QkFDUixLQUFLLFFBQVE7NEJBQ1gsY0FBYyxDQUFDLFFBQVEsQ0FBQyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsTUFBTSxFQUFFLEdBQUcsQ0FBQyxLQUFLLEVBQUUsQ0FBQyxDQUFDOzRCQUMvRCxNQUFNO3dCQUNSOzRCQUNFLGNBQWMsQ0FBQyxRQUFRLENBQUMsRUFBRSxJQUFJLEVBQUUsV0FBVyxFQUFFLE1BQU0sRUFBRSxHQUFHLENBQUMsS0FBSyxFQUFFLENBQUMsQ0FBQzs0QkFDbEUsTUFBTTtxQkFDVDtvQkFDRCxjQUFjLENBQUMsVUFBVSxFQUFFLENBQUM7Z0JBQzlCLENBQUMsRUFBQyxDQUFDO2dCQUNILEtBQUksQ0FBQyxPQUFPLENBQUMsZUFBZSxFQUFFLENBQUM7YUFDaEM7aUJBQU0sSUFBSSxLQUFJLENBQUMscUJBQXFCLEVBQUU7Z0JBQ3JDLEtBQUksQ0FBQyxjQUFjLG9CQUFPLGNBQWMsQ0FBQyxDQUFDOztvQkFDdEMsZUFBYSxHQUFHLElBQUksVUFBVSxFQUFFOztvQkFDOUIsZ0JBQWdCLEdBQUcsS0FBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLEtBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLElBQUksRUFBRSxDQUFDLENBQUMsQ0FBQyxFQUFFO2dCQUV0RixnQkFBZ0IsQ0FBQyxPQUFPOzs7O2dCQUFDLFVBQUMsR0FBRztvQkFDM0IsSUFBSSxHQUFHLENBQUMsT0FBTyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsRUFBRTt3QkFDNUIsZUFBYSxHQUFHLGVBQWEsQ0FBQyxNQUFNLENBQUMsR0FBRyxFQUFFLEtBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLEdBQUcsQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDO3FCQUM3RTtnQkFDSCxDQUFDLEVBQUMsQ0FBQztnQkFFSCxJQUFJLGNBQWMsQ0FBQyxNQUFNLEdBQUcsQ0FBQyxFQUFFO29CQUM3QixjQUFjLENBQUMsT0FBTzs7OztvQkFBQyxVQUFBLE1BQU07d0JBQzNCLElBQUksZUFBYSxDQUFDLEdBQUcsQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLEVBQUU7NEJBQ25DLGVBQWEsR0FBRyxlQUFhLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQzt5QkFDcEQ7d0JBQ0QsZUFBYSxHQUFHLGVBQWEsQ0FBQyxHQUFHLENBQUMsTUFBTSxDQUFDLEtBQUssRUFBRSxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUM7b0JBQ2hFLENBQUMsRUFBQyxDQUFDO2lCQUNKOztvQkFDSyxhQUFhLEdBQUcsS0FBSSxDQUFDLE9BQU8sQ0FBQyxZQUFZLEVBQUU7Z0JBQ2pELElBQUksYUFBYSxLQUFLLElBQUksSUFBSSxhQUFhLENBQUMsTUFBTSxHQUFHLENBQUMsRUFBRTtvQkFDdEQsSUFBSSxlQUFhLENBQUMsR0FBRyxDQUFDLE9BQU8sQ0FBQyxFQUFFO3dCQUM5QixlQUFhLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxDQUFDO3FCQUMvQjtvQkFDRCxlQUFhLEdBQUcsZUFBYSxDQUFDLE1BQU0sQ0FBQyxPQUFPLEVBQUUsQ0FBQyxhQUFhLENBQUMsQ0FBQyxDQUFDLENBQUMsSUFBSSxLQUFLLE1BQU0sQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQyxFQUFFLENBQUMsR0FBRyxhQUFhLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLENBQUM7aUJBQ3ZIO2dCQUVELElBQUksZUFBYSxDQUFDLEdBQUcsQ0FBQyxPQUFPLENBQUMsRUFBRTtvQkFDOUIsZUFBYSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsQ0FBQztpQkFDL0I7Z0JBQ0QsZUFBYSxHQUFHLGVBQWEsQ0FBQyxHQUFHLENBQUMsT0FBTyxFQUFFLEdBQUcsQ0FBQyxDQUFDO2dCQUVoRCxLQUFJLENBQUMsSUFBSSxHQUFHLENBQUMsQ0FBQztnQkFDZCxLQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsR0FBRyxLQUFJLENBQUMsVUFBVSxDQUFDO2dCQUN2QyxLQUFJLENBQUMscUJBQXFCLENBQUMsS0FBSSxDQUFDLFdBQVcsRUFBRSxlQUFhLENBQUMsQ0FBQztnQkFDNUQsS0FBSSxDQUFDLGNBQWMsb0JBQU8sY0FBYyxDQUFDLENBQUM7YUFDM0M7UUFDSCxDQUFDLEVBQUE7UUFHRCxzQkFBZ0I7Ozs7UUFBRyxVQUFDLE1BQXFCO1lBQ3ZDLEtBQUksQ0FBQyxzQkFBc0IsQ0FBQyxPQUFPOzs7O1lBQUMsVUFBQyxLQUFLO2dCQUN4QyxLQUFJLENBQUMsYUFBYSxDQUFDLGdCQUFnQixDQUFDLEtBQUssQ0FBQyxLQUFLLEVBQUUsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUM7WUFDdkYsQ0FBQyxFQUFDLENBQUM7UUFDTCxDQUFDLEVBQUE7UUFFRCxzQkFBZ0I7Ozs7UUFBRyxVQUFDLE1BQU07WUFDeEIsa0NBQWtDO1lBQ2xDLFFBQVEsUUFBUSxDQUFDLE1BQU0sQ0FBQyxFQUFFO2dCQUN4QixLQUFLLE1BQU0sQ0FBQyxJQUFJO29CQUNkLEtBQUksQ0FBQyxTQUFTLEVBQUUsQ0FBQztvQkFDakIsTUFBTTtnQkFDUixLQUFLLE1BQU0sQ0FBQyxPQUFPO29CQUNqQixLQUFJLENBQUMsT0FBTyxDQUFDLFlBQVksQ0FBQyxJQUFJLENBQUMsQ0FBQztvQkFDaEMsS0FBSSxDQUFDLGNBQWMsR0FBRyxJQUFJLEtBQUssRUFBVyxDQUFDO29CQUMzQyxLQUFJLENBQUMsVUFBVSxDQUFDLFNBQVMsRUFBRSxDQUFDO29CQUM1QixLQUFJLENBQUMsV0FBVyxHQUFHLElBQUksVUFBVSxFQUFFLENBQUM7O3dCQUM5QixTQUFTLEdBQUcsS0FBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLEtBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLElBQUksRUFBRSxDQUFDLENBQUMsQ0FBQyxFQUFFO29CQUMvRSxJQUFJLFNBQVMsQ0FBQyxNQUFNLEdBQUcsQ0FBQyxFQUFFO3dCQUN4QixTQUFTLENBQUMsT0FBTzs7Ozt3QkFBQyxVQUFBLEdBQUc7O2dDQUNmLEtBQUssR0FBRyxLQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDLENBQUMsS0FBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsR0FBRyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJOzRCQUM3RSxLQUFJLENBQUMsV0FBVyxHQUFHLEtBQUksQ0FBQyxXQUFXLENBQUMsR0FBRyxDQUFDLEdBQUcsRUFBRSxLQUFLLENBQUMsQ0FBQzt3QkFDdEQsQ0FBQyxFQUFDLENBQUM7cUJBQ0o7b0JBQ0QsS0FBSSxDQUFDLFdBQVcsR0FBRyxLQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxPQUFPLEVBQUUsR0FBRyxDQUFDLENBQUM7b0JBRXRELEtBQUksQ0FBQyxJQUFJLEdBQUcsQ0FBQyxDQUFDO29CQUNkLEtBQUksQ0FBQyxlQUFlLENBQUMsS0FBSSxDQUFDLFdBQVcsRUFBRSxLQUFJLENBQUMsV0FBVyxDQUFDLENBQUM7b0JBQ3pELE1BQU07Z0JBQ1IsS0FBSyxNQUFNLENBQUMsS0FBSztvQkFDZiwwREFBMEQ7b0JBQzFELHdDQUF3QztvQkFDeEMsS0FBSSxDQUFDLFVBQVUsRUFBRSxDQUFDO29CQUNsQixNQUFNO2dCQUNSLEtBQUssTUFBTSxDQUFDLEdBQUc7b0JBQ2IsdUJBQXVCO29CQUN2QixLQUFJLENBQUMsU0FBUyxFQUFFLENBQUM7b0JBQ2pCLE1BQU07Z0JBQ1IsS0FBSyxNQUFNLENBQUMsT0FBTztvQkFDakIsS0FBSSxDQUFDLFlBQVksRUFBRSxDQUFDO29CQUNwQixNQUFNO2dCQUNSLEtBQUssTUFBTSxDQUFDLElBQUk7b0JBQ2QsS0FBSSxDQUFDLG1CQUFtQixHQUFHLElBQUksQ0FBQztvQkFDaEMsTUFBTTtnQkFDUixLQUFLLE1BQU0sQ0FBQyxTQUFTO29CQUNuQixLQUFJLENBQUMsNkJBQTZCLEdBQUcsSUFBSSxDQUFDO29CQUMxQyxNQUFNO2dCQUNSO29CQUNFLE1BQU07YUFDVDtZQUNELEtBQUksQ0FBQyxjQUFjLEdBQUcsRUFBRSxDQUFDO1FBQzNCLENBQUMsRUFBQTtRQWtCRCxnQkFBVTs7O1FBQUc7O2dCQUNMLElBQUksR0FBRztnQkFDWCxFQUFFLENBQUMsYUFBYTthQUNqQjs7Z0JBQ0ssSUFBSSxHQUFHLEtBQUksQ0FBQyxXQUFXLENBQUMsT0FBTzs7Z0JBQy9CLEtBQUssR0FBRyxFQUFFOztnQkFDWixDQUFDLEdBQUcsQ0FBQzs7Z0JBQ0gsT0FBTyxHQUFHLEtBQUksQ0FBQyxXQUFXLENBQUMsVUFBVTs7Z0JBQ3JDLE9BQU8sR0FBRyxFQUFFOztnQkFDWixNQUFNLEdBQUcsRUFBRTs7Z0JBQ1gsUUFBUSxHQUFHLEVBQUU7WUFDbkIsT0FBTyxDQUFDLE9BQU87Ozs7WUFBQyxVQUFDLEdBQVE7Z0JBQ3ZCLElBQUksQ0FBQyxHQUFHLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUMsVUFBVSxLQUFLLEVBQUUsQ0FBQyxFQUFFO29CQUMvQyxJQUFJLEdBQUcsQ0FBQyxVQUFVLElBQUksR0FBRyxDQUFDLFVBQVUsS0FBSyxJQUFJLEVBQUU7d0JBQzdDLE9BQU8sQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFDLENBQUM7cUJBQ25CO3lCQUFNLElBQUksR0FBRyxDQUFDLFdBQVcsSUFBSSxHQUFHLENBQUMsV0FBVyxLQUFLLElBQUksRUFBRTt3QkFDdEQsUUFBUSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUMsQ0FBQztxQkFDcEI7eUJBQU07d0JBQ0wsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUMsQ0FBQztxQkFDbEI7aUJBQ0Y7WUFDSCxDQUFDLEVBQUMsQ0FBQzs7Z0JBRUcsR0FBRyxHQUFHLE9BQU8sQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQztZQUVuRCxHQUFHLENBQUMsT0FBTzs7Ozs7WUFBQyxVQUFDLEdBQUcsRUFBRSxDQUFDOzs7b0JBRWIsYUFBYSxHQUFHLElBQUk7Z0JBQ3hCLElBQUksR0FBRyxDQUFDLFdBQVcsSUFBSSxHQUFHLENBQUMsV0FBVyxLQUFLLElBQUk7dUJBQzFDLEdBQUcsQ0FBQyxXQUFXLEtBQUssRUFBRSxJQUFJLEdBQUcsQ0FBQyxXQUFXLEtBQUssS0FBSyxFQUFFO29CQUN4RCxhQUFhLEdBQUcsS0FBSyxDQUFDO2lCQUN2QjtnQkFFRCxJQUFJLEdBQUcsQ0FBQyxVQUFVLEVBQUU7b0JBQ2xCLElBQUksQ0FBQyxHQUFHLENBQUMsSUFBSSxJQUFJLEdBQUcsQ0FBQyxVQUFVLEtBQUssRUFBRSxFQUFFOzs0QkFDaEMsR0FBRyxHQUFHLElBQUksQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDOzRCQUNqQyxDQUFDLEVBQUUsQ0FBQzs0QkFDSixDQUFDLEVBQUUsQ0FBQzt5QkFDTCxDQUFDO3dCQUNGLElBQUksYUFBYSxFQUFFOzRCQUNqQixLQUFLLENBQUMsR0FBRyxDQUFDLEdBQUc7Z0NBQ1gsQ0FBQyxFQUFFLEdBQUcsQ0FBQyxVQUFVOzZCQUNsQixDQUFDOzRCQUNGLENBQUMsRUFBRSxDQUFDO3lCQUNMO3FCQUVGO2lCQUNGO1lBQ0gsQ0FBQyxFQUFDLENBQUM7O2dCQUNDLE1BQU07WUFDVixJQUFJLENBQUMsT0FBTzs7Ozs7WUFBQyxVQUFDLEdBQUcsRUFBRSxFQUFFO2dCQUVuQixFQUFFLElBQUksQ0FBQyxDQUFDOztvQkFFSixFQUFFLEdBQUcsQ0FBQztnQkFDVixHQUFHLENBQUMsT0FBTzs7OztnQkFBQyxVQUFDLEdBQUc7b0JBQ2QsSUFBSSxHQUFHLENBQUMsS0FBSyxLQUFLLHVCQUF1QixFQUFFOzs7NEJBR3JDLE9BQU8sR0FBRyxJQUFJO3dCQUNsQixJQUFJLEdBQUcsQ0FBQyxXQUFXOytCQUNkLEdBQUcsQ0FBQyxXQUFXLEtBQUssSUFBSTs0QkFDM0IsR0FBRyxDQUFDLFdBQVcsS0FBSyxFQUFFOytCQUNuQixHQUFHLENBQUMsV0FBVyxLQUFLLEtBQUssRUFBRTs0QkFDOUIsT0FBTyxHQUFHLEtBQUssQ0FBQzt5QkFDakI7d0JBQ0QsSUFBSSxPQUFPLElBQUksQ0FBQyxHQUFHLENBQUMsSUFBSSxFQUFFOztnQ0FDbEIsR0FBRyxHQUFHLElBQUksQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDO2dDQUNqQyxDQUFDLEVBQUUsRUFBRTtnQ0FDTCxDQUFDLEVBQUUsRUFBRTs2QkFDTixDQUFDOzRCQUVGLElBQUksR0FBRyxDQUFDLFdBQVc7Z0NBQ2pCLEdBQUcsQ0FBQyxXQUFXLEtBQUssSUFBSTtnQ0FDeEIsR0FBRyxDQUFDLFdBQVcsS0FBSyxFQUFFO2dDQUN0QixHQUFHLENBQUMsV0FBVyxDQUFDLE1BQU0sR0FBRyxDQUFDLEVBQUU7O29DQUV4QixLQUFHLEdBQUcsRUFBRTtnQ0FDWixHQUFHLENBQUMsV0FBVyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsV0FBVzs7OztnQ0FBRSxVQUFDLElBQUk7b0NBQzVDLCtCQUErQjtvQ0FDL0IsS0FBRyxJQUFJLENBQUMsR0FBRyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFDOzJDQUN2QixHQUFHLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUMsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFDLEdBQUcsR0FBRyxDQUFDLENBQUMsQ0FBQyxFQUFFLENBQUM7Z0NBQ3ZFLENBQUMsRUFBQyxDQUFDO2dDQUVILEtBQUssQ0FBQyxHQUFHLENBQUMsR0FBRztvQ0FDWCxDQUFDLEVBQUUsS0FBRztvQ0FDTixDQUFDLEVBQUUsR0FBRztpQ0FDUCxDQUFDOzZCQUVIO2lDQUFNO2dDQUVMLDJCQUEyQjtnQ0FDM0IsS0FBSyxDQUFDLEdBQUcsQ0FBQyxHQUFHO29DQUNYLENBQUMsRUFBRSxDQUFDLENBQUMsR0FBRyxDQUFDLEdBQUcsQ0FBQyxLQUFLLENBQUMsQ0FBQzsyQ0FDZixHQUFHLENBQUMsR0FBRyxDQUFDLEtBQUssQ0FBQyxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUM7d0NBQzVCLEdBQUcsQ0FBQyxHQUFHLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQyxDQUFDLEVBQUU7b0NBQ3JCLENBQUMsRUFBRSxHQUFHO2lDQUNQLENBQUM7NkJBQ0g7NEJBQ0QsTUFBTSxHQUFHLEdBQUcsQ0FBQzs0QkFDYixFQUFFLElBQUksQ0FBQyxDQUFDO3lCQUNUO3FCQUVGO2dCQUVILENBQUMsRUFBQyxDQUFDO1lBQ0wsQ0FBQyxFQUFDLENBQUM7O2dCQUNHLEdBQUcsR0FBUSxJQUFJO1lBQ3JCLEtBQUssQ0FBQyxNQUFNLENBQUMsR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFDLFlBQVksQ0FBQztnQkFDdEMsQ0FBQyxFQUFFLEdBQUc7Z0JBQ04sQ0FBQyxFQUFFLE1BQU07YUFDVixDQUFDLENBQUM7O2dCQUNHLFFBQVEsR0FBRztnQkFDZixVQUFVLEVBQUUsQ0FBQyxRQUFRLENBQUM7Z0JBQ3RCLE1BQU0sRUFBRTtvQkFDTixNQUFNLEVBQUUsS0FBSztpQkFDZDthQUNGOztnQkFDSyxLQUFLLEdBQUcsRUFDYjs7Z0JBQ0ssS0FBSyxHQUFHLElBQUksQ0FBQyxLQUFLLENBQUMsUUFBUSxFQUFFO2dCQUNqQyxRQUFRLEVBQUUsTUFBTTtnQkFDaEIsT0FBTyxFQUFFLEtBQUs7Z0JBQ2QsSUFBSSxFQUFFLFFBQVE7YUFDZixDQUFDO1lBRUYsTUFBTSxDQUFDLElBQUksSUFBSSxDQUFDLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDLEVBQUU7Z0JBQzdCLElBQUksRUFBRSxFQUFFO2FBQ1QsQ0FBQyxFQUFFLEtBQUksQ0FBQyxNQUFNLEdBQUcsT0FBTyxDQUFDLENBQUM7Ozs7O1lBRTNCLFNBQVMsSUFBSSxDQUFDLENBQUM7O29CQUNQLEdBQUcsR0FBRyxJQUFJLFdBQVcsQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDOztvQkFDL0IsSUFBSSxHQUFHLElBQUksVUFBVSxDQUFDLEdBQUcsQ0FBQztnQkFDaEMsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxJQUFJLENBQUMsQ0FBQyxNQUFNLEVBQUUsRUFBRSxDQUFDO29CQUFFLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLENBQUMsVUFBVSxDQUFDLENBQUMsQ0FBQyxHQUFHLElBQUksQ0FBQztnQkFDckUsT0FBTyxHQUFHLENBQUM7WUFDYixDQUFDO1FBQ0gsQ0FBQyxFQUFBOzs7UUFLRCwwQkFBb0I7OztRQUFHO1lBQ3JCLEtBQUksQ0FBQyxtQkFBbUIsR0FBRyxDQUFDLEtBQUksQ0FBQyxtQkFBbUIsQ0FBQztRQUN2RCxDQUFDLEVBQUE7UUFFRCxvQ0FBOEI7OztRQUFHO1lBQy9CLEtBQUksQ0FBQyw2QkFBNkIsR0FBRyxDQUFDLEtBQUksQ0FBQyw2QkFBNkIsQ0FBQztRQUMzRSxDQUFDLEVBQUE7UUFzRUQsZUFBUzs7O1FBQUc7O2dCQUNKLG1CQUFtQixHQUFHLEtBQUksQ0FBQyxnQkFBZ0IsRUFBRTs7Z0JBQzdDLFVBQVUsR0FBRyxLQUFJLENBQUMsT0FBTyxDQUFDLG1CQUFtQixDQUFDOztnQkFDOUMsYUFBYSxHQUFHLEtBQUksQ0FBQyxZQUFZLENBQUMsbUJBQW1CLEVBQUUsVUFBVSxDQUFDOztnQkFDbEUsVUFBVSxHQUFHLDBCQUEwQixDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsU0FBUyxDQUFDLFNBQVMsQ0FBQztZQUU5RSxJQUFJLFVBQVUsRUFBRTtnQkFDZCxLQUFJLENBQUMsV0FBVyxDQUFDLEtBQUksQ0FBQyxLQUFLLEVBQUUsYUFBYSxDQUFDLENBQUM7YUFDN0M7aUJBQU07Z0JBQ0wsT0FBTyxDQUFDLFNBQVMsQ0FBQyxhQUFhLENBQUMsQ0FBQyxJQUFJLEVBQUUsQ0FBQzthQUN6QztRQUNILENBQUMsRUFBQTtRQUVELGlCQUFXOzs7OztRQUFHLFVBQUMsUUFBUSxFQUFFLGFBQWE7O2dCQUM5QixDQUFDLEdBQUcsUUFBUTs7Z0JBQ1osQ0FBQyxHQUFHLENBQUMsQ0FBQyxhQUFhLENBQUMsR0FBRyxDQUFDOztnQkFDeEIsV0FBVyxHQUFHLHdDQUF3Qzs7Z0JBQ3hELE9BQU87O2dCQUNQLFNBQVM7WUFFYixTQUFTLEdBQUcsWUFBWSxDQUFBLEtBQUssSUFBSSxDQUFDLENBQUMsUUFBUSxDQUFDLGNBQWMsQ0FBQyxDQUFDOztnQkFFdEQsR0FBRyxHQUFHLE9BQU8sQ0FBQyxTQUFTLENBQUMsYUFBYSxDQUFDOztnQkFDeEMsSUFBSTtZQUVSLEdBQUcsQ0FBQyxTQUFTOzs7O1lBQUMsVUFBQyxNQUFNO2dCQUNuQixJQUFJLEdBQUcsSUFBSSxJQUFJLENBQUMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDO2dCQUUxQixRQUFRO2dCQUNSLElBQUksU0FBUyxDQUFDLFVBQVUsRUFBRTtvQkFDeEIsT0FBTyxTQUFTLENBQUMsVUFBVSxDQUN6QixJQUFJLEVBQUUsUUFBUSxDQUNmLENBQUM7aUJBQ0g7Z0JBRUQsaUNBQWlDO2dCQUNqQywwQ0FBMEM7Z0JBQzFDLG9EQUFvRDtnQkFDcEQsSUFBSSxTQUFTLEVBQUU7O3dCQUNQLEtBQUssR0FBRyxDQUFDLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQztvQkFDdkMsUUFBUSxDQUFDLElBQUksQ0FBQyxXQUFXLENBQUMsS0FBSyxDQUFDLENBQUM7b0JBRWpDLEtBQUssQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxXQUFXLEVBQUUsU0FBUyxDQUFDLENBQUM7b0JBQzFELEtBQUssQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLEtBQUssQ0FBQyxJQUFJLENBQUMsQ0FBQztvQkFDekMsS0FBSyxDQUFDLGFBQWEsQ0FBQyxRQUFRLENBQUMsS0FBSyxFQUFFLENBQUM7b0JBQ3JDLEtBQUssQ0FBQyxhQUFhLENBQUMsS0FBSyxFQUFFLENBQUM7b0JBQzVCLEtBQUssQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLFdBQVcsQ0FBQyxRQUFRLEVBQUUsSUFBSSxFQUFFLFFBQVEsQ0FBQyxDQUFDO29CQUVuRSxRQUFRLENBQUMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxLQUFLLENBQUMsQ0FBQztvQkFDakMsT0FBTyxJQUFJLENBQUM7aUJBQ2I7WUFDSCxDQUFDLEVBQUMsQ0FBQztRQUNMLENBQUMsRUFBQTtRQUVELHNCQUFnQjs7O1FBQUc7O2dCQUNiLE9BQU8sR0FBRyxFQUFFO1lBQ2hCLEtBQUksQ0FBQyxXQUFXLENBQUMsVUFBVSxDQUFDLE9BQU87Ozs7O1lBQUMsVUFBQyxPQUFZLEVBQUUsS0FBSztnQkFDdEQsSUFBSSxDQUFDLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQztvQkFDakIsT0FBTyxDQUFDLHNCQUFzQixLQUFLLElBQUksRUFBRTtvQkFDekMsT0FBTyxDQUFDLElBQUksQ0FBQzt3QkFDWCxJQUFJLEVBQUUsT0FBTyxDQUFDLEtBQUs7d0JBQ25CLFdBQVcsRUFBRSxPQUFPLENBQUMsVUFBVTt3QkFDL0IsS0FBSyxFQUFFLE9BQU8sQ0FBQyxLQUFLO3dCQUNwQixXQUFXLEVBQUUsT0FBTyxDQUFDLE9BQU87d0JBQzVCLEtBQUssRUFBRSxPQUFPLENBQUMsSUFBSSxLQUFLLFFBQVEsQ0FBQyxDQUFDLENBQUMsT0FBTyxDQUFDLENBQUMsQ0FBQyxNQUFNO3FCQUNwRCxDQUFDLENBQUM7aUJBQ0o7WUFDSCxDQUFDLEVBQUMsQ0FBQztZQUNILE9BQU8sR0FBRyxPQUFPLENBQUMsS0FBSyxDQUFDLENBQUMsRUFBRSxFQUFFLENBQUMsQ0FBQztZQUMvQixPQUFPLE9BQU8sQ0FBQztRQUNqQixDQUFDLEVBQUE7UUFFRCxhQUFPOzs7O1FBQUcsVUFBQyxZQUFZOztnQkFDZixJQUFJLEdBQUcsRUFBRTtZQUNmLEtBQUksQ0FBQyxXQUFXLENBQUMsT0FBTyxDQUFDLE9BQU87Ozs7O1lBQUMsVUFBQyxHQUFHLEVBQUUsS0FBSztnQkFDMUMsSUFBSSxHQUFHLENBQUMsdUJBQXVCLEtBQUssS0FBSyxFQUFFOzt3QkFDbkMsY0FBWSxHQUFHLEVBQUU7b0JBQ3ZCLFlBQVksQ0FBQyxPQUFPOzs7OztvQkFBQyxVQUFDLE9BQVksRUFBRSxLQUFLOzs0QkFFakMsU0FBUyxHQUFHLEdBQUcsQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDOzs0QkFDN0IsY0FBYyxHQUFHOzRCQUNyQixLQUFLLEVBQ0gsS0FBSSxDQUFDLHFCQUFxQixDQUFDLEdBQUcsRUFBRSxPQUFPLEVBQUUsU0FBUyxDQUFDO3lCQUN0RDt3QkFDRCxjQUFZLENBQUMsSUFBSSxDQUFDLGNBQWMsQ0FBQyxDQUFDO29CQUNwQyxDQUFDLEVBQUMsQ0FBQztvQkFFSCxJQUFJLENBQUMsSUFBSSxDQUFDLGNBQVksQ0FBQyxDQUFDO2lCQUN6QjtZQUNILENBQUMsRUFBQyxDQUFDO1lBQ0gsT0FBTyxJQUFJLENBQUM7UUFDZCxDQUFDLEVBQUE7UUFFRCxvQkFBYzs7O1FBQUc7WUFDZjs7OztZQUFPLFVBQUMsR0FBRztnQkFDVCxPQUFPLEdBQUcsQ0FBQyxHQUFHLENBQUMsS0FBSSxDQUFDLHNCQUFzQixDQUFDLENBQUM7WUFDOUMsQ0FBQyxFQUFDO1FBQ0osQ0FBQyxFQUFBO1FBRUQsa0JBQVk7Ozs7O1FBQUcsVUFBQyxtQkFBbUIsRUFBRSxVQUFVOztnQkFDdkMsWUFBWSxHQUFHLEtBQUksQ0FBQyx3QkFBd0IsQ0FBQyxtQkFBbUIsQ0FBQzs7Z0JBRWpFLGFBQWEsR0FBRyxtQkFBbUIsQ0FBQyxHQUFHOzs7O1lBQUMsVUFBQyxNQUFNO2dCQUNuRCxPQUFPLEVBQUUsSUFBSSxFQUFFLE1BQU0sQ0FBQyxVQUFVLEtBQUssU0FBUyxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsV0FBVyxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsVUFBVSxFQUFFLEtBQUssRUFBRSxhQUFhLEVBQUUsQ0FBQztZQUNsSCxDQUFDLEVBQUM7O2dCQUVJLFVBQVUsR0FBRyxVQUFVLENBQUMsR0FBRyxDQUFDLEtBQUksQ0FBQyxjQUFjLEVBQUUsQ0FBQzs7Z0JBRWxELE9BQU8sR0FBRyxDQUFDLGFBQWEsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxVQUFVLENBQUM7O2dCQUU5QyxhQUFhLEdBQVE7Z0JBQ3ZCLGVBQWUsRUFBRSxXQUFXO2dCQUM1QixRQUFRLEVBQUUsSUFBSTtnQkFDZCxPQUFPLEVBQUUsQ0FBQzt3QkFDUixLQUFLLEVBQUUsWUFBWTt3QkFDbkIsS0FBSyxFQUFFOzRCQUNMLFVBQVUsRUFBRSxDQUFDOzRCQUNiLE1BQU0sRUFBRSxZQUFZOzRCQUNwQixJQUFJLEVBQUUsT0FBTzt5QkFDZDtxQkFDRixDQUFDO2dCQUNGLE1BQU0sRUFBRTtvQkFDTixVQUFVLEVBQUU7d0JBQ1YsT0FBTyxFQUFFLENBQUMsQ0FBQyxFQUFFLENBQUMsRUFBRSxDQUFDLEVBQUUsQ0FBQyxDQUFDO3FCQUN0QjtvQkFDRCxXQUFXLEVBQUU7d0JBQ1gsUUFBUSxFQUFFLENBQUM7d0JBQ1gsSUFBSSxFQUFFLElBQUk7d0JBQ1YsT0FBTyxFQUFFLEtBQUs7d0JBQ2QsS0FBSyxFQUFFLE9BQU87cUJBQ2Y7aUJBQ0Y7Z0JBQ0QsWUFBWSxFQUFFO29CQUNaLFFBQVEsRUFBRSxDQUFDO2lCQUNaO2FBQ0Y7WUFJRCxhQUFhLENBQUMsTUFBTSxHQUFHO2dCQUNyQixJQUFJLEVBQUUsS0FBSSxDQUFDLEtBQUs7Z0JBQ2hCLEtBQUssRUFBRSxhQUFhO2FBQ3JCLENBQUM7WUFFRix5Q0FBeUM7WUFDekMsYUFBYSxDQUFDLE1BQU07Ozs7O1lBQUcsVUFBVSxXQUFXLEVBQUUsU0FBUztnQkFDckQsT0FBTztvQkFDTCxJQUFJLEVBQUUsV0FBVyxDQUFDLFFBQVEsRUFBRSxHQUFHLE1BQU0sR0FBRyxTQUFTLENBQUMsUUFBUSxFQUFFO29CQUM1RCxLQUFLLEVBQUUsYUFBYTtpQkFDckIsQ0FBQztZQUNKLENBQUMsQ0FBQSxDQUFDO1lBQ0YsTUFBTTtZQUVOLDZCQUE2QjtZQUM3QixhQUFhLENBQUMsTUFBTSxDQUFDLFdBQVcsR0FBRztnQkFDakMsUUFBUSxFQUFFLEVBQUU7Z0JBQ1osSUFBSSxFQUFFLElBQUk7Z0JBQ1YsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFLENBQUMsRUFBRSxDQUFDLEVBQUUsQ0FBQyxDQUFDO2FBQ3RCLENBQUM7WUFDRixhQUFhLENBQUMsTUFBTSxDQUFDLFdBQVcsR0FBRztnQkFDakMsUUFBUSxFQUFFLEVBQUU7Z0JBQ1osSUFBSSxFQUFFLElBQUk7Z0JBQ1YsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFLEVBQUUsRUFBRSxDQUFDLEVBQUUsQ0FBQyxDQUFDO2FBQ3ZCLENBQUM7WUFDRiwwQkFBMEI7WUFDMUIsT0FBTztZQUNQLE9BQU8sYUFBYSxDQUFDO1FBRXZCLENBQUMsRUFBQTtRQUdELDhCQUF3Qjs7OztRQUFHLFVBQUMsYUFBYTs7Z0JBQ25DLGFBQWEsR0FBRyxDQUFDO1lBQ3JCLGFBQWEsQ0FBQyxPQUFPOzs7O1lBQUMsVUFBQyxLQUFLO2dCQUMxQixJQUFJLE9BQU8sQ0FBQyxLQUFLLENBQUMsS0FBSyxDQUFDLEtBQUssUUFBUSxFQUFFO29CQUNyQyxhQUFhLElBQUksS0FBSyxDQUFDLEtBQUssQ0FBQztpQkFDOUI7WUFDSCxDQUFDLEVBQUMsQ0FBQzs7Z0JBRUMsWUFBWSxHQUFHLENBQUM7WUFDcEIsYUFBYSxDQUFDLE9BQU87Ozs7WUFBQyxVQUFDLEtBQUs7Z0JBQzFCLElBQUksS0FBSyxDQUFDLEtBQUssS0FBSyxHQUFHLEVBQUU7b0JBQ3ZCLFlBQVksSUFBSSxHQUFHLENBQUM7aUJBQ3JCO2dCQUNELElBQUksT0FBTyxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsS0FBSyxRQUFRLElBQUksS0FBSyxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsUUFBUSxDQUFDLEVBQUU7Ozt3QkFFOUQsT0FBTyxHQUFHLFFBQVEsQ0FBQyxLQUFLLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQztvQkFFeEQsS0FBSyxDQUFDLEtBQUssR0FBRyxhQUFhLEdBQUcsT0FBTyxHQUFHLEdBQUcsQ0FBQztvQkFDNUMsWUFBWSxJQUFJLEtBQUssQ0FBQyxLQUFLLENBQUM7aUJBQzdCO1lBQ0gsQ0FBQyxFQUFDLENBQUM7O2dCQUVHLFNBQVMsR0FBRyxhQUFhLEdBQUcsWUFBWTtZQUU5QyxPQUFPLGFBQWEsQ0FBQyxHQUFHOzs7O1lBQUMsVUFBQyxNQUFNO2dCQUM5QixPQUFPLE1BQU0sQ0FBQyxLQUFLLEtBQUssR0FBRyxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsS0FBSztvQkFDdkQsR0FBRyxHQUFHLFNBQVMsQ0FBQztZQUNwQixDQUFDLEVBQUMsQ0FBQztRQUVMLENBQUMsRUFBQTtRQUVELDJCQUFxQjs7Ozs7O1FBQUcsVUFBQyxHQUFHLEVBQUUsR0FBRyxFQUFFLEtBQUs7WUFDdEMsSUFBSSxHQUFHLENBQUMsV0FBVyxJQUFJLEdBQUcsQ0FBQyxXQUFXLEtBQUssSUFBSTttQkFDMUMsR0FBRyxDQUFDLFdBQVcsS0FBSyxFQUFFLEVBQUU7O29CQUN2QixLQUFHLEdBQUcsRUFBRTtnQkFFWixHQUFHLENBQUMsV0FBVyxDQUFDLE9BQU87Ozs7Z0JBQUMsVUFBQyxJQUFJO29CQUMzQixLQUFHLElBQUksR0FBRyxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUMsR0FBRyxHQUFHLENBQUMsQ0FBQyxDQUFDLEVBQUUsQ0FBQztnQkFDbEQsQ0FBQyxFQUFDLENBQUM7Z0JBQ0gsS0FBSyxHQUFHLEtBQUcsQ0FBQyxJQUFJLEVBQUUsQ0FBQzthQUNwQjtZQUNELE9BQU8sS0FBSyxDQUFDO1FBQ2YsQ0FBQyxFQUFBO1FBRUQsNEJBQXNCOzs7O1FBQUcsVUFBQyxLQUFLOztnQkFDekIsU0FBUztZQUNiLElBQUksS0FBSyxDQUFDLEtBQUssSUFBSSxJQUFJLEVBQUUsRUFBRSw0REFBNEQ7Z0JBQ3JGLFNBQVMsR0FBRyxFQUFFLENBQUM7YUFDaEI7aUJBQU0sSUFBSSxPQUFPLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxLQUFLLFFBQVEsRUFBRTtnQkFDNUMsU0FBUyxHQUFHLEtBQUssQ0FBQyxLQUFLLENBQUMsUUFBUSxFQUFFLENBQUM7YUFDcEM7aUJBQU0sSUFBSSxPQUFPLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxLQUFLLFNBQVMsRUFBRTtnQkFDN0MsU0FBUyxHQUFHLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDLENBQUMsQ0FBQyxPQUFPLENBQUMsQ0FBQzthQUM5QztpQkFBTSxJQUFJLE9BQU8sQ0FBQyxLQUFLLENBQUMsS0FBSyxDQUFDLEtBQUssUUFBUSxFQUFFO2dCQUM1QyxTQUFTLEdBQUcsS0FBSyxDQUFDLEtBQUssQ0FBQyxPQUFPLENBQUMsSUFBSSxFQUFFLElBQUksQ0FBQyxDQUFDO2FBQzdDO2lCQUFNO2dCQUNMLFNBQVMsR0FBRyxJQUFJLENBQUMsU0FBUyxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsQ0FBQyxPQUFPLENBQUMsSUFBSSxFQUFFLEVBQUUsQ0FBQyxDQUFDLE9BQU8sQ0FBQyxJQUFJLEVBQUUsRUFBRSxDQUFDLENBQUM7YUFDN0U7WUFFRCxJQUFJLEtBQUssQ0FBQyxTQUFTLElBQUksT0FBTyxDQUFDLEtBQUssQ0FBQyxTQUFTLENBQUMsS0FBSyxRQUFRLEVBQUU7Z0JBQzVELFNBQVMsR0FBRyxFQUFFLElBQUksRUFBRSxTQUFTLEVBQUUsU0FBUyxFQUFFLEtBQUssQ0FBQyxTQUFTLEVBQUUsQ0FBQzthQUM3RDtZQUVELE9BQU8sU0FBUyxDQUFDO1FBQ25CLENBQUMsRUFBQTtRQUVPLDJCQUFxQjs7Ozs7UUFBRyxVQUFDLE9BQWlCLEVBQUUsV0FBdUI7WUFDekUsS0FBSSxDQUFDLGVBQWUsQ0FBQyxPQUFPLEVBQUUsV0FBVyxDQUFDLENBQUM7UUFDN0MsQ0FBQyxFQUFBO1FBRU8scUJBQWU7Ozs7O1FBQUcsVUFBQyxXQUFxQixFQUFFLFdBQXVCO1lBQ3ZFLEtBQUksQ0FBQyxtQkFBbUIsR0FBRyxLQUFJLENBQUMsV0FBVyxDQUFDLE9BQU8sQ0FBQyxXQUFXLEVBQUUsV0FBVyxDQUFDLENBQUMsU0FBUzs7OztZQUFDLFVBQUMsUUFBUTtnQkFDL0YsS0FBSSxDQUFDLFdBQVcsQ0FBQyxPQUFPLEdBQUcsUUFBUSxDQUFDLFNBQVMsQ0FBQyxLQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7Z0JBQ3pELHFEQUFxRDtnQkFDckQsS0FBSSxDQUFDLGdCQUFnQixDQUFDLFVBQVUsR0FBRyxRQUFRLENBQUMsS0FBSyxDQUFDO2dCQUNsRCxJQUFJLFFBQVEsQ0FBQyxNQUFNLEtBQUssSUFBSSxJQUFJLFFBQVEsQ0FBQyxNQUFNLENBQUMsSUFBSSxLQUFLLElBQUk7b0JBQzNELFFBQVEsQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLElBQUksS0FBSyxTQUFTLElBQUksUUFBUSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsSUFBSSxLQUFLLElBQUksRUFBRTtvQkFDL0UsS0FBSSxDQUFDLGdCQUFnQixDQUFDLFFBQVEsR0FBRyxRQUFRLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUM7aUJBQzVEO3FCQUFNO29CQUNMLEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxRQUFRLEdBQUcsUUFBUSxDQUFDLEtBQUssQ0FBQztpQkFDakQ7Z0JBQ0QsS0FBSSxDQUFDLEtBQUssR0FBRyxRQUFRLENBQUMsTUFBTSxDQUFDO2dCQUM3QixLQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxVQUFVLENBQUMsS0FBSSxDQUFDLFdBQVcsQ0FBQyxPQUFPLENBQUMsQ0FBQztnQkFDMUQsc0RBQXNEO2dCQUN0RCx1RkFBdUY7Z0JBQ3ZGLEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxZQUFZLEVBQUUsQ0FBQztnQkFDckMsSUFBSSxLQUFJLENBQUMsT0FBTyxDQUFDLEdBQUcsSUFBSSxLQUFJLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxnQkFBZ0IsRUFBRTtvQkFDekQsS0FBSSxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztpQkFDckM7Z0JBQ0QsVUFBVTs7O2dCQUFDO29CQUNULEtBQUksQ0FBQyxPQUFPLENBQUMsR0FBRyxDQUFDLGVBQWUsRUFBRSxDQUFDO2dCQUNyQyxDQUFDLEdBQUUsR0FBRyxDQUFDLENBQUM7Z0JBQ1IsS0FBSSxDQUFDLG1CQUFtQixDQUFDLFdBQVcsRUFBRSxDQUFDO1lBQ3pDLENBQUMsRUFBQyxDQUFDO1FBQ0wsQ0FBQyxFQUFBO1FBRU8sZ0JBQVU7Ozs7O1FBQUcsVUFBQyxXQUFxQixFQUFFLFVBQWtCOztnQkFDekQsYUFBYSxHQUFHLElBQUksVUFBVSxFQUFFOztnQkFDOUIsZ0JBQWdCLEdBQUcsS0FBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLEtBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLElBQUksRUFBRSxDQUFDLENBQUMsQ0FBQyxFQUFFO1lBRXRGLGdCQUFnQixDQUFDLE9BQU87Ozs7WUFBQyxVQUFDLEdBQUc7Z0JBQzNCLElBQUksR0FBRyxDQUFDLE9BQU8sQ0FBQyxPQUFPLENBQUMsR0FBRyxDQUFDLEVBQUU7b0JBQzVCLGFBQWEsR0FBRyxhQUFhLENBQUMsTUFBTSxDQUFDLEdBQUcsRUFBRSxLQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxHQUFHLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQztpQkFDN0U7WUFDSCxDQUFDLEVBQUMsQ0FBQztZQUVILElBQUksS0FBSSxDQUFDLGNBQWMsQ0FBQyxNQUFNLEdBQUcsQ0FBQyxFQUFFO2dCQUNsQyxLQUFJLENBQUMsY0FBYyxDQUFDLE9BQU87Ozs7Z0JBQUMsVUFBQSxNQUFNO29CQUNoQyxJQUFJLGFBQWEsQ0FBQyxHQUFHLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxFQUFFO3dCQUNuQyxhQUFhLEdBQUcsYUFBYSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUM7cUJBQ3BEO29CQUNELGFBQWEsR0FBRyxhQUFhLENBQUMsR0FBRyxDQUFDLE1BQU0sQ0FBQyxLQUFLLEVBQUUsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDO2dCQUNoRSxDQUFDLEVBQUMsQ0FBQzthQUNKOztnQkFFSyxhQUFhLEdBQUcsS0FBSSxDQUFDLE9BQU8sQ0FBQyxZQUFZLEVBQUU7WUFDakQsSUFBSSxhQUFhLEtBQUssSUFBSSxJQUFJLGFBQWEsQ0FBQyxNQUFNLEdBQUcsQ0FBQyxFQUFFO2dCQUN0RCxJQUFJLGFBQWEsQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLEVBQUU7b0JBQzlCLGFBQWEsQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLENBQUM7aUJBQy9CO2dCQUNELGFBQWEsR0FBRyxhQUFhLENBQUMsTUFBTSxDQUFDLE9BQU8sRUFBRSxDQUFDLGFBQWEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxJQUFJLEtBQUssTUFBTSxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDLEVBQUUsQ0FBQyxHQUFHLGFBQWEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxLQUFLLENBQUMsQ0FBQzthQUN2SDtZQUVELElBQUksYUFBYSxDQUFDLEdBQUcsQ0FBQyxPQUFPLENBQUMsRUFBRTtnQkFDOUIsYUFBYSxHQUFHLGFBQWEsQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLENBQUM7YUFDL0M7WUFDRCxhQUFhLEdBQUcsYUFBYSxDQUFDLEdBQUcsQ0FBQyxPQUFPLEVBQUUsQ0FBQyxVQUFVLEdBQUcsQ0FBQyxDQUFDLENBQUMsUUFBUSxFQUFFLENBQUMsQ0FBQztZQUV4RSxLQUFJLENBQUMscUJBQXFCLENBQUMsV0FBVyxFQUFFLGFBQWEsQ0FBQyxDQUFDO1FBQ3pELENBQUMsRUFBQTtRQUVPLGVBQVM7Ozs7UUFBRyxVQUFDLGFBQTZCO1lBQTdCLDhCQUFBLEVBQUEsb0JBQTZCO1lBQ2hELElBQUksS0FBSSxDQUFDLEtBQUssS0FBSyxDQUFDLEVBQUU7Z0JBQ3BCLEtBQUksQ0FBQyxLQUFLLEdBQUcsS0FBSSxDQUFDLEtBQUssQ0FBQyxhQUFhLENBQUMsV0FBVyxDQUFDO2FBQ25EOztnQkFDSyxTQUFTLEdBQUcsS0FBSSxDQUFDLEtBQUssR0FBRyxLQUFJLENBQUMsY0FBYztZQUNsRCxJQUFJLFNBQVMsR0FBRyxHQUFHLEVBQUU7Z0JBQ25CLElBQUksQ0FBQyxhQUFhLEVBQUU7b0JBQ2xCLEtBQUksQ0FBQyxjQUFjLEdBQUcsS0FBSSxDQUFDLEtBQUssR0FBRyxHQUFHLENBQUM7aUJBQ3hDO3FCQUFNO29CQUNMLEtBQUksQ0FBQyxjQUFjLEdBQUcsR0FBRyxDQUFDO2lCQUMzQjtnQkFDRCxLQUFJLENBQUMsWUFBWSxHQUFHLGFBQWEsQ0FBQzthQUNuQztpQkFBTTtnQkFDTCxLQUFJLENBQUMsY0FBYyxHQUFHLFNBQVMsR0FBRyxFQUFFLENBQUM7YUFDdEM7UUFDSCxDQUFDLEVBQUE7UUFFRCxtQkFBYTs7Ozs7O1FBQUcsVUFBQyxNQUFXLEVBQUUsSUFBUyxFQUFFLFNBQWM7O2dCQUMvQyxHQUFHLEdBQUc7Z0JBQ1YsSUFBSSxFQUFFLE1BQU07Z0JBQ1osSUFBSSxNQUFBO2dCQUNKLFNBQVMsRUFBRSxTQUFTLENBQUMsS0FBSzthQUMzQjtZQUNELEtBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBQyxDQUFDO1FBQzNCLENBQUMsRUFBQTs7SUEvNkJELENBQUM7Ozs7SUFFRCxnQ0FBUTs7O0lBQVI7UUFBQSxpQkE0Q0M7UUEzQ0MsSUFBSSxDQUFDLFVBQVUsR0FBRyxJQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQztRQUN2QyxnREFBZ0Q7UUFDaEQsSUFBSSxDQUFDLGNBQWMsR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxRQUFRLENBQUM7UUFDekQsSUFBSSxDQUFDLGFBQWEsQ0FBQyxTQUFTO2FBQ3pCLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDLENBQUM7YUFDZCxTQUFTOzs7O1FBQUMsVUFBQSxDQUFDO1lBQ1YsSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFO2dCQUNULEtBQUksQ0FBQyxlQUFlLEdBQUcsS0FBSyxDQUFDO2FBQzlCO2lCQUFNO2dCQUNMLEtBQUksQ0FBQyxlQUFlLEdBQUcsSUFBSSxDQUFDO2FBQzdCO1FBQ0gsQ0FBQyxFQUFDLENBQUM7UUFDTCxJQUFJLENBQUMsV0FBVyxHQUFHLElBQUksQ0FBQyxrQkFBa0IsQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLENBQUM7UUFDakUsSUFBSSxDQUFDLFdBQVcsQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLGdCQUFnQixDQUFDLENBQUMsU0FBUzs7OztRQUFDLFVBQUMsUUFBUTtZQUNsRSxLQUFJLENBQUMsV0FBVyxDQUFDLFVBQVUsR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFDLFFBQVEsQ0FBQyxDQUFDLE9BQU8sQ0FBQztZQUMzRCxLQUFJLENBQUMsc0JBQXNCO2dCQUN6QixLQUFJLENBQUMsMkJBQTJCLENBQUMsS0FBSSxDQUFDLFdBQVcsQ0FBQyxVQUFVLENBQUMsQ0FBQztZQUNoRSxJQUFJLEtBQUksQ0FBQyxXQUFXLENBQUMsT0FBTyxDQUFDLE1BQU0sR0FBRyxDQUFDLEVBQUU7Z0JBQ3ZDLEtBQUksQ0FBQyxXQUFXLENBQUMsR0FBRyxDQUFDLGFBQWEsQ0FBQyxLQUFJLENBQUMsV0FBVyxDQUFDLFVBQVUsQ0FBQyxDQUFDO2FBQ2pFO1FBQ0gsQ0FBQyxFQUFDLENBQUM7UUFFSCxJQUFJLENBQUMsV0FBVyxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsWUFBWSxDQUFDLENBQUMsU0FBUzs7OztRQUFDLFVBQUMsUUFBbUI7WUFDNUUsS0FBSSxDQUFDLFFBQVEsR0FBRyxRQUFRLENBQUM7UUFDM0IsQ0FBQyxFQUFDLENBQUM7UUFFSCxJQUFJLElBQUksQ0FBQyxpQkFBaUIsRUFBRTtZQUMxQixJQUFJLENBQUMsYUFBYSxHQUFHO2dCQUNuQix1QkFBdUIsRUFBRSxhQUFhO2dCQUN0QyxpQkFBaUIsRUFBRSxhQUFhO2FBQ2pDLENBQUM7U0FDSDtRQUVELElBQUksQ0FBQyxxQkFBcUIsR0FBRyxJQUFJLENBQUMsa0JBQWtCLENBQUMsU0FBUzthQUMzRCxTQUFTOzs7O1FBQUMsVUFBQyxnQkFBK0I7WUFDekMsUUFBUSxnQkFBZ0IsQ0FBQyxTQUFTLEVBQUU7Z0JBQ2xDLEtBQUssU0FBUyxDQUFDLE1BQU07b0JBQ25CLEtBQUksQ0FBQyxlQUFlLENBQUMsZ0JBQWdCLENBQUMsaUJBQWlCLEVBQUUsZ0JBQWdCLENBQUMsaUJBQWlCLENBQUMsTUFBTSxDQUFDLENBQUM7b0JBQ3BHLE1BQU07Z0JBQ1I7b0JBQ0UsTUFBTTthQUNUO1FBQ0gsQ0FBQyxFQUFDLENBQUM7SUFDUCxDQUFDOzs7O0lBRUQsbUNBQVc7OztJQUFYO1FBQ0UsSUFBSSxDQUFDLFdBQVcsR0FBRyxJQUFJLENBQUM7UUFDeEIsSUFBSSxDQUFDLFdBQVcsR0FBRyxJQUFJLENBQUM7SUFDMUIsQ0FBQzs7OztJQUNELGdDQUFROzs7SUFBUjtRQUNFLE9BQU8sQ0FBQyxHQUFHLENBQUMsWUFBWSxDQUFDLENBQUM7SUFDNUIsQ0FBQzs7OztJQUVELHVDQUFlOzs7SUFBZjtRQUNFLElBQUksQ0FBQyxTQUFTLEVBQUUsQ0FBQztRQUNqQixPQUFPLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUMxQixDQUFDOzs7OztJQWdCRCxtQ0FBVzs7OztJQUFYLFVBQVksTUFBTTtRQUFsQixpQkE2QkM7UUE1QkMsSUFBSSxDQUFDLE9BQU8sR0FBRyxNQUFNLENBQUMsR0FBRyxDQUFDO1FBQzFCLElBQUksQ0FBQyxhQUFhLEdBQUcsTUFBTSxDQUFDLFNBQVMsQ0FBQztRQUN0QyxJQUFJLENBQUMsV0FBVyxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsV0FBVyxFQUFFLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUMsU0FBUzs7OztRQUFDLFVBQUMsUUFBUTtZQUNyRixLQUFJLENBQUMsa0JBQWtCLENBQUMsZ0JBQWdCLEdBQUcsU0FBUyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztZQUM5RCxLQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxhQUFhLENBQUMsS0FBSSxDQUFDLFdBQVcsQ0FBQyxVQUFVLENBQUMsQ0FBQztZQUNoRSxLQUFJLENBQUMsV0FBVyxDQUFDLE9BQU8sR0FBRyxRQUFRLENBQUMsU0FBUyxDQUFDLEtBQUksQ0FBQyxJQUFJLENBQUMsQ0FBQztZQUN6RCxLQUFJLENBQUMsV0FBVyxDQUFDLEdBQUcsQ0FBQyxVQUFVLENBQUMsS0FBSSxDQUFDLFdBQVcsQ0FBQyxPQUFPLENBQUMsQ0FBQztZQUMxRCxLQUFJLENBQUMsZ0JBQWdCLENBQUMsVUFBVSxHQUFHLFFBQVEsQ0FBQyxLQUFLLENBQUM7WUFDbEQsSUFBSSxRQUFRLENBQUMsTUFBTSxLQUFLLElBQUksSUFBSSxRQUFRLENBQUMsTUFBTSxDQUFDLElBQUksS0FBSyxJQUFJO2dCQUMzRCxRQUFRLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxJQUFJLEtBQUssU0FBUyxJQUFJLFFBQVEsQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLElBQUksS0FBSyxJQUFJLEVBQUU7Z0JBQy9FLEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxRQUFRLEdBQUcsUUFBUSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDO2FBQzVEO2lCQUFNO2dCQUNMLEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxRQUFRLEdBQUcsUUFBUSxDQUFDLEtBQUssQ0FBQzthQUNqRDtZQUNELEtBQUksQ0FBQyxLQUFLLEdBQUcsUUFBUSxDQUFDLE1BQU0sQ0FBQztZQUM3Qix5RkFBeUY7WUFDekYsS0FBSSxDQUFDLGdCQUFnQixDQUFDLFlBQVksRUFBRSxDQUFDO1lBQ3JDLElBQUksS0FBSSxDQUFDLGVBQWUsSUFBSSxRQUFRLENBQUMsS0FBSSxDQUFDLGVBQWUsQ0FBQyxFQUFFO2dCQUMxRCxLQUFJLENBQUMsS0FBSyxHQUFHLENBQUMsUUFBUSxDQUFDLEtBQUksQ0FBQyxlQUFlLENBQUMsQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDO29CQUNuRCxRQUFRLENBQUMsS0FBSSxDQUFDLGVBQWUsQ0FBQyxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUMsS0FBSSxDQUFDLEtBQUssQ0FBQzthQUNyRDtZQUNELElBQUksTUFBTSxDQUFDLEdBQUcsSUFBSSxNQUFNLENBQUMsR0FBRyxDQUFDLGdCQUFnQixFQUFFO2dCQUM3QyxNQUFNLENBQUMsR0FBRyxDQUFDLGdCQUFnQixFQUFFLENBQUM7YUFDL0I7WUFDRCxVQUFVOzs7WUFBQztnQkFDVCxNQUFNLENBQUMsR0FBRyxDQUFDLGVBQWUsRUFBRSxDQUFDO1lBQy9CLENBQUMsR0FBRSxHQUFHLENBQUMsQ0FBQztRQUNWLENBQUMsRUFBQyxDQUFDO0lBQ0wsQ0FBQzs7Ozs7SUFHRCx1Q0FBZTs7OztJQUFmLFVBQWdCLE1BQVc7UUFDekIsSUFBSSxDQUFDLGFBQWEsQ0FBQyxnQkFBZ0IsQ0FBQyxNQUFNLENBQUMsS0FBSyxFQUFFLE1BQU0sQ0FBQyxJQUFJLENBQUMsQ0FBQztRQUMvRCxNQUFNLENBQUMsSUFBSSxHQUFHLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQztJQUM3QixDQUFDOzs7OztJQWlCRCwyQ0FBbUI7Ozs7SUFBbkIsVUFBb0IsTUFBTTtRQUN4QixJQUFJLE1BQU0sQ0FBQyxHQUFHLElBQUksTUFBTSxDQUFDLEdBQUcsQ0FBQyxnQkFBZ0IsRUFBRTtZQUM3QyxNQUFNLENBQUMsR0FBRyxDQUFDLGdCQUFnQixFQUFFLENBQUM7U0FDL0I7SUFDSCxDQUFDOzs7OztJQUNELDBDQUFrQjs7OztJQUFsQixVQUFtQixLQUFLOztZQUNoQixHQUFHLEdBQUcsS0FBSyxDQUFDLEdBQUcsQ0FBQyxnQkFBZ0IsRUFBRTtRQUN4QyxJQUFJLENBQUMsa0JBQWtCLENBQUMsZUFBZSxDQUFDLEdBQUcsQ0FBQyxDQUFDOztZQUN2QyxHQUFHLEdBQUc7WUFDVixTQUFTLEVBQUUsU0FBUyxDQUFDLFNBQVM7U0FDL0I7UUFDRCxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUMsQ0FBQztJQUMzQixDQUFDOzs7Ozs7SUFXRCxvQ0FBWTs7Ozs7SUFBWixVQUFhLE1BQVcsRUFBRSxHQUFHO1FBQzNCLElBQUksQ0FBQyxhQUFhLENBQUMsZUFBZSxDQUFDLE1BQU0sQ0FBQyxLQUFLLEVBQUUsR0FBRyxDQUFDLENBQUM7UUFDdEQsTUFBTSxDQUFDLE1BQU0sR0FBRyxHQUFHLENBQUM7SUFDdEIsQ0FBQzs7Ozs7SUFlRCx1Q0FBZTs7OztJQUFmLFVBQWdCLEtBQUs7UUFBckIsaUJBMEJDO1FBekJDLElBQUksQ0FBQyxJQUFJLENBQUMscUJBQXFCLEVBQUU7WUFDL0IsT0FBTztTQUNSOztZQUNLLGFBQWEsR0FBRyxLQUFLLENBQUMsR0FBRyxDQUFDLGFBQWEsQ0FBQyxVQUFVOztZQUNsRCxPQUFPLEdBQWtCLE1BQU0sQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDOztZQUNyRCxXQUFXLEdBQUcsSUFBSSxVQUFVLEVBQUU7UUFDbEMsSUFBSSxPQUFPLENBQUMsTUFBTSxHQUFHLENBQUMsRUFBRTs7O2dCQUVoQixTQUFTLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLElBQUksRUFBRSxDQUFDLENBQUMsQ0FBQyxFQUFFO1lBQy9FLFNBQVMsQ0FBQyxPQUFPOzs7O1lBQUMsVUFBQyxHQUFHOztvQkFDaEIsS0FBSyxHQUFHLEtBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUMsQ0FBQyxLQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxHQUFHLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQyxDQUFDLElBQUk7Z0JBQzdFLElBQUksS0FBSyxLQUFLLFNBQVMsSUFBSSxLQUFLLElBQUksSUFBSSxFQUFFO29CQUN4QyxLQUFLLEdBQUcsS0FBSSxDQUFDLFdBQVcsQ0FBQyxHQUFHLENBQUMsR0FBRyxDQUFDLENBQUM7aUJBQ25DO2dCQUNELFdBQVcsR0FBRyxXQUFXLENBQUMsTUFBTSxDQUFDLEdBQUcsRUFBRSxLQUFLLENBQUMsQ0FBQztZQUMvQyxDQUFDLEVBQUMsQ0FBQztZQUVILEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxPQUFPLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFOztvQkFDakMsU0FBUyxHQUFHLGFBQWEsQ0FBQyxPQUFPLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxhQUFhLENBQUMsVUFBVSxDQUFDLFFBQVEsRUFBRTtnQkFDL0UsSUFBSSxTQUFTLElBQUksU0FBUyxDQUFDLE1BQU0sSUFBSSxTQUFTLENBQUMsTUFBTSxLQUFLLEVBQUUsRUFBRTtvQkFDNUQsV0FBVyxHQUFHLFdBQVcsQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLENBQUMsQ0FBQyxFQUFFLFNBQVMsQ0FBQyxNQUFNLENBQUMsQ0FBQztpQkFDaEU7YUFDRjtZQUNELElBQUksQ0FBQyxxQkFBcUIsQ0FBQyxJQUFJLENBQUMsV0FBVyxFQUFFLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7U0FDdkU7SUFDSCxDQUFDOzs7OztJQUVELHdDQUFnQjs7OztJQUFoQixVQUFpQixLQUFLO0lBQ3RCLENBQUM7Ozs7O0lBRUQsdUNBQWU7Ozs7SUFBZixVQUFnQixLQUFLO1FBQ25CLElBQUksS0FBSyxDQUFDLFFBQVEsRUFBRTtZQUNsQixJQUFJLENBQUMsT0FBTyxDQUFDLGVBQWUsRUFBRSxDQUFDO1NBQ2hDO0lBQ0gsQ0FBQzs7Ozs7SUFFRCxxQ0FBYTs7OztJQUFiLFVBQWMsS0FBSztRQUFuQixpQkFpQ0M7UUFoQ0MsSUFBSSxDQUFDLElBQUksQ0FBQyxtQkFBbUIsRUFBRTtZQUM3QixPQUFPO1NBQ1I7O1lBQ0ssYUFBYSxHQUFHLEtBQUssQ0FBQyxHQUFHLENBQUMsWUFBWSxFQUFFO1FBQzlDLElBQUksYUFBYSxDQUFDLE1BQU0sR0FBRyxDQUFDLEVBQUU7O2dCQUN4QixlQUFhLEdBQUcsSUFBSSxVQUFVLEVBQUU7WUFDcEMsZUFBYSxHQUFHLGVBQWEsQ0FBQyxNQUFNLENBQUMsT0FBTyxFQUFFLENBQUMsYUFBYSxDQUFDLENBQUMsQ0FBQyxDQUFDLElBQUksS0FBSyxNQUFNLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsRUFBRSxDQUFDLEdBQUcsYUFBYSxDQUFDLENBQUMsQ0FBQyxDQUFDLEtBQUssQ0FBQyxDQUFDOztnQkFDaEgsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLElBQUksRUFBRSxDQUFDLENBQUMsQ0FBQyxFQUFFO1lBQ3RGLDhFQUE4RTtZQUU5RSxnQkFBZ0IsQ0FBQyxPQUFPOzs7O1lBQUMsVUFBQyxHQUFHO2dCQUMzQixJQUFJLEdBQUcsQ0FBQyxPQUFPLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxFQUFFO29CQUM1QixlQUFhLEdBQUcsZUFBYSxDQUFDLE1BQU0sQ0FBQyxHQUFHLEVBQUUsS0FBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsR0FBRyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7aUJBQzdFO1lBQ0gsQ0FBQyxFQUFDLENBQUM7WUFFSCxJQUFJLElBQUksQ0FBQyxjQUFjLENBQUMsTUFBTSxHQUFHLENBQUMsRUFBRTtnQkFDbEMsSUFBSSxDQUFDLGNBQWMsQ0FBQyxPQUFPOzs7O2dCQUFDLFVBQUEsTUFBTTtvQkFDaEMsSUFBSSxlQUFhLENBQUMsR0FBRyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsRUFBRTt3QkFDbkMsZUFBYSxHQUFHLGVBQWEsQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDO3FCQUNwRDtvQkFDRCxlQUFhLEdBQUcsZUFBYSxDQUFDLEdBQUcsQ0FBQyxNQUFNLENBQUMsS0FBSyxFQUFFLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQztnQkFDaEUsQ0FBQyxFQUFDLENBQUM7YUFDSjtZQUVELElBQUksZUFBYSxDQUFDLEdBQUcsQ0FBQyxPQUFPLENBQUMsRUFBRTtnQkFDOUIsZUFBYSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsQ0FBQzthQUMvQjtZQUNELGVBQWEsR0FBRyxlQUFhLENBQUMsR0FBRyxDQUFDLE9BQU8sRUFBRSxDQUFDLElBQUksQ0FBQyxJQUFJLEdBQUcsQ0FBQyxDQUFDLENBQUMsUUFBUSxFQUFFLENBQUMsQ0FBQztZQUV2RSxJQUFJLENBQUMscUJBQXFCLENBQUMsSUFBSSxDQUFDLFdBQVcsRUFBRSxlQUFhLENBQUMsQ0FBQztTQUM3RDtJQUNILENBQUM7Ozs7O0lBbUpELG1EQUEyQjs7OztJQUEzQixVQUE0QixNQUFxQjtRQUFqRCxpQkFhQzs7WUFaTyxPQUFPLEdBQXVELEVBQUU7UUFDdEUsTUFBTSxDQUFDLE9BQU87Ozs7UUFBQyxVQUFDLEdBQUc7O2dCQUNYLE1BQU0sR0FBcUQsRUFBRSxLQUFLLEVBQUUsRUFBRSxFQUFFO1lBQzlFLE1BQU0sQ0FBQyxLQUFLLEdBQUcsR0FBRyxDQUFDLEtBQUs7Z0JBQ3RCLE1BQU0sQ0FBQyxLQUFLLEdBQUcsR0FBRyxDQUFDLFVBQVUsQ0FBQztZQUNoQyxJQUFJLENBQUMsR0FBRyxDQUFDLElBQUksRUFBRTtnQkFDYixLQUFJLENBQUMsa0JBQWtCLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBQyxLQUFLLENBQUMsQ0FBQzthQUN6QztZQUNELE9BQU8sQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7UUFDdkIsQ0FBQyxFQUNBLENBQUM7UUFDRixPQUFPLE9BQU8sQ0FBQztJQUNqQixDQUFDOzs7O0lBd0pELG1DQUFXOzs7SUFBWDs7WUFDTSxTQUFTLEdBQUcsRUFBRTtRQUNsQixJQUFJLENBQUMsV0FBVyxDQUFDLFVBQVUsQ0FBQyxPQUFPOzs7O1FBQUMsVUFBQyxNQUFNO1lBQ3pDLFNBQVMsQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUM7UUFDbEMsQ0FBQyxFQUFDLENBQUM7O1lBQ0Msa0JBQWtCLEdBQUc7WUFDdkIsT0FBTyxFQUFFO2dCQUNQO29CQUNFLE1BQU0sRUFBRSxzQkFBc0I7O29CQUM5QixLQUFLLEVBQUU7Ozt3QkFHTCxVQUFVLEVBQUUsQ0FBQzs7d0JBR2IsSUFBSSxFQUFFLEVBQ0w7cUJBQ0Y7aUJBQ0Y7YUFDRjtZQUNELE1BQU0sRUFBRTtnQkFDTixXQUFXLEVBQUU7b0JBQ1gsUUFBUSxFQUFFLEVBQUU7b0JBQ1osSUFBSSxFQUFFLElBQUk7b0JBQ1YsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFLENBQUMsRUFBRSxDQUFDLEVBQUUsQ0FBQyxDQUFDO2lCQUN0QjtnQkFDRCxNQUFNLEVBQUU7b0JBQ04sUUFBUSxFQUFFLEVBQUU7b0JBQ1osSUFBSSxFQUFFLElBQUk7b0JBQ1YsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFLEVBQUUsRUFBRSxDQUFDLEVBQUUsQ0FBQyxDQUFDO2lCQUN2QjthQUNGO1NBQ0Y7UUFDRCxrQkFBa0IsQ0FBQyxPQUFPLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsU0FBUyxDQUFDLENBQUM7UUFDekQsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLElBQUksQ0FBQyxXQUFXLENBQUMsT0FBTyxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsRUFBRTs7Z0JBQ2xELEdBQUcsR0FBRyxFQUFFO1lBQ2QsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLFNBQVMsQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7O29CQUNuQyxHQUFHLEdBQUcsU0FBUyxDQUFDLENBQUMsQ0FBQztnQkFDeEIsR0FBRyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsV0FBVyxDQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDO2FBQzVDO1lBQ0Qsa0JBQWtCLENBQUMsT0FBTyxDQUFDLENBQUMsQ0FBQyxDQUFDLEtBQUssQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBQyxDQUFDO1NBQ3BEOzs7WUFFSyxZQUFZLEdBQUc7WUFDbkIsYUFBYSxFQUFFO2dCQUNiLFVBQVU7Ozs7O2dCQUFFLFVBQUMsQ0FBQyxFQUFFLElBQUk7b0JBQ2xCLElBQUksQ0FBQyxLQUFLLENBQUMsSUFBSSxDQUFDLEtBQUssSUFBSSxDQUFDLEtBQUssQ0FBQyxJQUFJLENBQUMsTUFBTSxFQUFFO3dCQUMzQyxPQUFPLENBQUMsQ0FBQztxQkFDVjtvQkFDRCxPQUFPLENBQUMsQ0FBQyxLQUFLLElBQUksQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDO2dCQUMvQyxDQUFDLENBQUE7Z0JBQ0QsVUFBVTs7Ozs7Z0JBQUUsVUFBQyxDQUFDLEVBQUUsSUFBSTtvQkFDbEIsT0FBTyxDQUFDLENBQUMsS0FBSyxDQUFDLElBQUksQ0FBQyxLQUFLLElBQUksQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQztnQkFDN0QsQ0FBQyxDQUFBO2dCQUNELFVBQVU7Ozs7O2dCQUFFLFVBQUMsQ0FBQyxFQUFFLElBQUk7b0JBQ2xCLE9BQU8sQ0FBQyxDQUFDLEtBQUssQ0FBQyxJQUFJLENBQUMsS0FBSyxJQUFJLENBQUMsS0FBSyxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLENBQUMsT0FBTyxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUM7Z0JBQ3RFLENBQUMsQ0FBQTtnQkFDRCxXQUFXOzs7OztnQkFBRSxVQUFDLENBQUMsRUFBRSxJQUFJO29CQUNuQixPQUFPLENBQUMsQ0FBQyxLQUFLLENBQUMsSUFBSSxDQUFDLEtBQUssSUFBSSxDQUFDLEtBQUssQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLENBQUMsQ0FBQyxDQUFDLE9BQU8sQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDO2dCQUN4RSxDQUFDLENBQUE7Z0JBQ0QsWUFBWTs7Ozs7Z0JBQUUsVUFBQyxDQUFDLEVBQUUsSUFBSTtvQkFDcEIsT0FBTyxDQUFDLENBQUMsS0FBSyxJQUFJLENBQUMsS0FBSyxDQUFDLE1BQU0sQ0FBQyxNQUFNLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDO2dCQUN0RCxDQUFDLENBQUE7YUFDRjtTQUNGO1FBQ0QsSUFBSSxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsa0JBQWtCLEVBQUUsWUFBWSxDQUFDLENBQUMsSUFBSSxFQUFFLENBQUM7SUFDbEUsQ0FBQzs7Z0JBaHJCRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLGlCQUFpQjtvQkFDM0IsczBPQUFvQztvQkFFcEMsZUFBZSxFQUFFLHVCQUF1QixDQUFDLE1BQU07O2lCQUNoRDs7OztnQkF4QlEsV0FBVztnQkFPWCxNQUFNO2dCQWpCTixhQUFhO2dCQURiLHlCQUF5QjtnQkFLUCxpQkFBaUI7Ozt3QkFnQ3pDLFNBQVMsU0FBQyxZQUFZLEVBQUUsRUFBRSxJQUFJLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7NkJBQzNELFNBQVMsU0FBQyxZQUFZLEVBQUUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFO3lCQXFDekMsS0FBSyxTQUFDLFFBQVE7OEJBRWQsS0FBSyxTQUFDLGFBQWE7K0JBQ25CLEtBQUssU0FBQyxVQUFVO21DQUNoQixLQUFLLFNBQUMsa0JBQWtCOzhCQUN4QixLQUFLLFNBQUMsUUFBUTt3Q0FDZCxLQUFLLFNBQUMsa0JBQWtCO3dDQUN4QixLQUFLLFNBQUMsa0JBQWtCO3NDQUN4QixLQUFLLFNBQUMsZ0JBQWdCO3NDQUN0QixLQUFLLFNBQUMsZ0JBQWdCO29DQUN0QixLQUFLLFNBQUMsbUJBQW1COytCQUN6QixLQUFLLFNBQUMsY0FBYzt3QkFDcEIsS0FBSyxTQUFDLE9BQU87d0JBQ2IsS0FBSyxTQUFDLE9BQU87a0NBQ2IsS0FBSyxTQUFDLGlCQUFpQjt1QkFDdkIsS0FBSzs0QkFFTCxNQUFNLFNBQUMsV0FBVzs7SUEwN0JyQixvQkFBQztDQUFBLEFBeC9CRCxDQU1tQyxhQUFhLEdBay9CL0M7U0FsL0JZLGFBQWE7OztJQUN4Qiw4QkFBZ0Y7O0lBQ2hGLG1DQUF3RTs7SUFFeEUsZ0NBQVE7O0lBQ1Isc0NBQWM7O0lBQ2QsNkJBQVM7O0lBQ1QsNENBQTREOztJQUM1RCxtQ0FBd0Q7O0lBQ3hELGlDQUFpQjs7SUFDakIsK0JBQTJCOztJQUMzQixvQ0FBeUI7Ozs7O0lBQ3pCLDRDQUE0Qjs7SUFDNUIsOENBQW9DOztJQUNwQyx5Q0FBa0Y7O0lBQ2xGLGdDQUFlOztJQUNmLDBDQUFxRTs7SUFDckUsMkNBQXdCOztJQUN4Qix1Q0FBb0I7O0lBQ3BCLCtDQUEyRTs7SUFDM0UsMENBQStCOztJQUMvQiw0Q0FBNEI7O0lBQzVCLHNEQUFzQzs7SUFDdEMsbUNBQW9COztJQUNwQixnQ0FBa0I7O0lBQ2xCLGlDQUFvQjs7SUFDcEIsdUNBQW1COztJQUNuQix1Q0FBcUI7O0lBQ3JCLHNDQUFjOztJQUNkLHFDQUFvQjs7SUFDcEIsOEJBQVc7O0lBQ1gsb0NBQXdCOztJQUN4Qix3Q0FBd0I7O0lBQ3hCLHFDQUE0Qjs7SUFDNUIsdUNBQXNEOztJQUN0RCx1Q0FBMEM7Ozs7O0lBQzFDLG1DQUF3Qjs7SUFHeEIsK0JBQWdDOztJQUVoQyxvQ0FBNEM7O0lBQzVDLHFDQUEwQzs7SUFDMUMseUNBQXNEOztJQUN0RCxvQ0FBcUM7O0lBQ3JDLDhDQUF5RDs7SUFDekQsOENBQXlEOztJQUN6RCw0Q0FBcUQ7O0lBQ3JELDRDQUFxRDs7SUFDckQsMENBQXNEOztJQUN0RCxxQ0FBOEQ7O0lBQzlELDhCQUEwQjs7SUFDMUIsOEJBQTJCOztJQUMzQix3Q0FBK0M7O0lBQy9DLDZCQUFtQjs7SUFFbkIsa0NBQWtHOztJQUNsRyxtQ0FBZ0I7O0lBc0VoQixxQ0FRQzs7SUFFRCxrQ0FFQzs7SUF1Q0Qsa0NBYUM7O0lBZ0JELHFDQU9DOztJQU9ELHVDQVdDOztJQTBFRCxtQ0ErQkM7O0lBRUQsbUNBd0RDOztJQUdELHlDQUlDOztJQUVELHlDQTZDQzs7SUFrQkQsbUNBd0lDOztJQUtELDZDQUVDOztJQUVELHVEQUVDOztJQXNFRCxrQ0FXQzs7SUFFRCxvQ0F1Q0M7O0lBRUQseUNBZ0JDOztJQUVELGdDQW1CQzs7SUFFRCx1Q0FJQzs7SUFFRCxxQ0FxRUM7O0lBR0QsaURBNkJDOztJQUVELDhDQVdDOztJQUVELCtDQW1CQzs7Ozs7SUFFRCw4Q0FFQzs7Ozs7SUFFRCx3Q0F3QkM7Ozs7O0lBRUQsbUNBaUNDOzs7OztJQUVELGtDQWVDOztJQUVELHNDQU9DOzs7OztJQXI3QkMsb0NBQWdDOzs7OztJQUNoQywyQ0FBa0M7Ozs7O0lBQ2xDLHNDQUFvQzs7Ozs7SUFDcEMsK0JBQXlDOzs7OztJQUN6Qyx5Q0FBMkM7Ozs7OztBQW83Qi9DLFNBQVMsa0JBQWtCLENBQUMsTUFBTTs7UUFDMUIsSUFBSSxHQUFHLFFBQVEsQ0FBQyxhQUFhLENBQUMsS0FBSyxDQUFDO0lBQzFDLElBQUksQ0FBQyxTQUFTLEdBQUcsc0RBQXNELEdBQUcsTUFBTSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxHQUFHLGtCQUFrQixDQUFDOztRQUMxSCxPQUFPLEdBQUcsSUFBSSxDQUFDLGdCQUFnQixDQUFDLGFBQWEsQ0FBQyxDQUFDLENBQUMsQ0FBQztJQUV2RCxPQUFPLENBQUMsZ0JBQWdCLENBQUMsT0FBTzs7O0lBQUU7UUFDaEMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxlQUFlLENBQUMsYUFBYSxDQUFDLE1BQU0sQ0FBQyxNQUFNLEVBQUUsTUFBTSxDQUFDLElBQUksRUFBRSxPQUFPLENBQUMsQ0FBQztJQUNwRixDQUFDLEVBQUMsQ0FBQztJQUVILE9BQU8sSUFBSSxDQUFDO0FBQ2QsQ0FBQzs7Ozs7OztBQUlELFNBQVMsZ0JBQWdCLENBQUMsbUJBQW1CLEVBQUUsV0FBVyxFQUFFLFNBQVM7O1FBQy9ELE1BQU0sR0FBRyxTQUFTLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQzs0QkFDdEIsQ0FBQzs7WUFDRixNQUFNLEdBQUcsbUJBQW1CLENBQUMsTUFBTTs7OztRQUFDLFVBQUEsQ0FBQyxJQUFJLE9BQUEsQ0FBQyxDQUFDLEtBQUssS0FBSyxXQUFXLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxFQUFoQyxDQUFnQyxFQUFDLENBQUMsQ0FBQyxDQUFDO1FBQ25GLElBQUksTUFBTSxFQUFFO1lBQ1YsTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUM7Z0JBQ25CLEtBQUssRUFBRSxXQUFXLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSztnQkFDM0IsVUFBVSxFQUFFLE1BQU0sQ0FBQyxVQUFVLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxVQUFVLENBQUMsT0FBTyxDQUFDLEdBQUcsRUFBRSxFQUFFLENBQUMsQ0FBQyxDQUFDLENBQUMsRUFBRTtnQkFDdkUsS0FBSyxFQUFFLFdBQVcsQ0FBQyxDQUFDLENBQUMsQ0FBQyxLQUFLO2dCQUMzQixRQUFRLEVBQUUsTUFBTSxDQUFDLFFBQVE7Z0JBQ3pCLEtBQUssRUFBRSxXQUFXLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSztnQkFDM0IsTUFBTSxFQUFFLE1BQU0sQ0FBQyxNQUFNO2dCQUNyQixJQUFJLEVBQUUsV0FBVyxDQUFDLENBQUMsQ0FBQyxDQUFDLElBQUk7Z0JBQ3pCLFlBQVksRUFBRSxNQUFNLENBQUMsWUFBWTtnQkFDakMsWUFBWSxFQUFFLE1BQU0sQ0FBQyxZQUFZO2dCQUNqQyxjQUFjLEVBQUUsTUFBTSxDQUFDLGNBQWM7Z0JBQ3JDLFFBQVEsRUFBRSxNQUFNLENBQUMsUUFBUTtnQkFDekIsVUFBVSxFQUFFLE1BQU0sQ0FBQyxVQUFVO2dCQUM3QixTQUFTLEVBQUUsTUFBTSxDQUFDLFNBQVM7Z0JBQzNCLFNBQVMsRUFBRSxNQUFNLENBQUMsU0FBUztnQkFDM0IsVUFBVSxFQUFFLE1BQU0sQ0FBQyxVQUFVO2dCQUM3QixNQUFNLEVBQUUsV0FBVyxDQUFDLENBQUMsQ0FBQyxDQUFDLE1BQU07YUFDOUIsQ0FBQyxDQUFDO1NBQ0o7O0lBckJILEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxXQUFXLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRTtnQkFBbEMsQ0FBQztLQXNCVDtJQUVELE9BQU8sTUFBTSxDQUFDO0FBQ2hCLENBQUM7Ozs7O0FBRUQsU0FBUyxjQUFjLENBQUMsTUFBTTtJQUM1QixJQUFJLE1BQU0sQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLFdBQVcsRUFBRTs7WUFDaEMsS0FBRyxHQUFHLEVBQUU7UUFDWixNQUFNLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxXQUFXLENBQUMsT0FBTzs7OztRQUFDLFVBQUMsTUFBTTtZQUM5QyxLQUFHLElBQUksTUFBTSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLEVBQUUsQ0FBQztRQUM1RSxDQUFDLEVBQUMsQ0FBQztRQUNILE9BQU8sS0FBRyxDQUFDO0tBQ1o7U0FBTTtRQUNMLE9BQU8sTUFBTSxDQUFDLEtBQUssQ0FBQztLQUNyQjtBQUNILENBQUM7Ozs7O0FBRUQsU0FBUyxhQUFhLENBQUMsTUFBTTs7UUFDckIsZ0JBQWdCLEdBQUcsTUFBTSxDQUFDLFNBQVMsQ0FBQyxzQkFBc0IsRUFBRTs7UUFDNUQsaUJBQWlCLEdBQUcsZ0JBQWdCLENBQUMsQ0FBQyxDQUFDLEtBQUssTUFBTSxDQUFDLE1BQU07SUFDL0QsT0FBTyxpQkFBaUIsQ0FBQztBQUMzQixDQUFDOzs7Ozs7QUFFRCxTQUFTLGtCQUFrQixDQUFDLEdBQUcsRUFBRSxTQUFTOzs7UUFFcEMsUUFBUSxHQUFHLEdBQUcsQ0FBQyxLQUFLLENBQUMsR0FBRyxDQUFDO0lBQzdCLElBQUksUUFBUSxDQUFDLE1BQU0sSUFBSSxDQUFDLEVBQUU7O1lBRXBCLE1BQU0sR0FBRyxrQkFBa0IsQ0FBQyxTQUFTLENBQUMsR0FBRyxHQUFHOztZQUM1QyxJQUFJLEdBQUcsUUFBUSxDQUFDLENBQUMsQ0FBQyxDQUFDLEtBQUssQ0FBQyxPQUFPLENBQUM7UUFFckMseUNBQXlDO1FBQ3pDLEtBQUssSUFBSSxDQUFDLEdBQUcsSUFBSSxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUUsR0FBRyxDQUFDLEdBQUc7WUFDbEMsNkJBQTZCO1lBQzdCLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLFdBQVcsQ0FBQyxNQUFNLEVBQUUsQ0FBQyxDQUFDLEtBQUssQ0FBQyxDQUFDLEVBQUU7Z0JBQ3pDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDO2FBQ25CO1NBQ0Y7UUFFRCxHQUFHLEdBQUcsUUFBUSxDQUFDLENBQUMsQ0FBQyxHQUFHLEdBQUcsR0FBRyxJQUFJLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBQyxDQUFDO1FBQ3pDLE9BQU8sR0FBRyxDQUFDO0tBQ1o7U0FBTTtRQUNMLE9BQU8sR0FBRyxDQUFDO0tBQ1o7QUFDSCxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgU2VhcmNoQ29tcG9uZW50LCBJRmlsdGVyIH0gZnJvbSAnLi8uLi9zZWFyY2gvc2VhcmNoLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBSZXNpemVTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zaXplLWRldGVjdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBQYWdpbmdBY3Rpb24gfSBmcm9tICcuL2dyaWRhY3Rpb24nO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsXHJcbiAgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksIENoYW5nZURldGVjdG9yUmVmLCBPbkNoYW5nZXMsIERvQ2hlY2ssXHJcbiAgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBBZnRlclZpZXdJbml0LCBPbkRlc3Ryb3lcclxufSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0ICogYXMgSW1tdXRhYmxlIGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IFN1YnNjcmlwdGlvbiB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBzYXZlQXMgfSBmcm9tICdmaWxlLXNhdmVyJztcclxuaW1wb3J0IHsgR3JpZFNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9ncmlkL2dyaWQuc2VydmljZSc7XHJcbmltcG9ydCB7XHJcbiAgSUV2ZW50UmVxdWVzdCwgRXZlbnRUeXBlLCBJRXZlbnRSZXNwb25zZSxcclxuICBJUmVzb3VyY2UsIFJvd1NlbGVjdGlvblR5cGVcclxufSBmcm9tICcuLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QsIElSZXNwb25zZSwgSUFkZGl0aW9uYWxQYXJhbXMgfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgQ2VsbHJlbmRlckNvbXBvbmVudCB9IGZyb20gJy4vY2VsbHJlbmRlci9jZWxscmVuZGVyLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4uLy4uL2hlbHBlcnMvZ3JpZC9oZWxwZXInO1xyXG5pbXBvcnQgeyBHcmlkT3B0aW9ucywgQ29sRGVmLCBNb2R1bGUgfSBmcm9tICdhZy1ncmlkLWNvbW11bml0eSc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVBY3Rpb24gfSBmcm9tICcuLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgZ3JpZGFjdGlvbiwgQWN0aW9uIH0gZnJvbSAnLi4vZ3JpZC9ncmlkYWN0aW9uJztcclxuaW1wb3J0IHBkZk1ha2UgZnJvbSAncGRmbWFrZS9idWlsZC9wZGZtYWtlJztcclxuaW1wb3J0IHBkZkZvbnRzIGZyb20gJ3BkZm1ha2UvYnVpbGQvdmZzX2ZvbnRzJztcclxucGRmTWFrZS52ZnMgPSBwZGZGb250cy5wZGZNYWtlLnZmcztcclxuaW1wb3J0ICogYXMgWExTWCBmcm9tICd4bHN4JztcclxuaW1wb3J0IHsgQmFzZUNvbXBvbmVudCB9IGZyb20gJy4uL2Jhc2Vjb21wb25lbnQnO1xyXG5pbXBvcnQgeyBkZWxheSwgZmlsdGVyIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWdyaWQnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9ncmlkLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9ncmlkLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgY2hhbmdlRGV0ZWN0aW9uOiBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneS5PblB1c2hcclxufSlcclxuZXhwb3J0IGNsYXNzIEdyaWRDb21wb25lbnQgZXh0ZW5kcyBCYXNlQ29tcG9uZW50IGltcGxlbWVudHMgQWZ0ZXJWaWV3SW5pdCwgT25EZXN0cm95IHtcclxuICBAVmlld0NoaWxkKCdhc3N1cmVncmlkJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGZpZWxkOiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ3NlYXJjaGNvbXAnLCB7IHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoQ29tcDogU2VhcmNoQ29tcG9uZW50O1xyXG5cclxuICBncmlkQXBpO1xyXG4gIGdyaWRDb2x1bW5BcGk7XHJcbiAgcGFnZSA9IDE7XHJcbiAgZnJhbWV3b3JrQ29tcG9uZW50cyA9IHsgY2VsbFJlbmRlcmVyOiBDZWxscmVuZGVyQ29tcG9uZW50IH07XHJcbiAgY29tcG9uZW50cyA9IHsgc2ltcGxlQ2VsbFJlbmRlcmVyOiBTaW1wbGVDZWxsUmVuZGVyZXIgfTtcclxuICBzaG93bWVudSA9IGZhbHNlO1xyXG4gIHRvZ2dsZSA9IEltbXV0YWJsZS5NYXAoe30pO1xyXG4gIGdyaWRPcHRpb25zOiBHcmlkT3B0aW9ucztcclxuICBwcml2YXRlIHdhdGNoZXJTdWJzY3JpcHRpb247XHJcbiAgZ3JpZEV2ZW50U3Vic2NyaXB0aW9uOiBTdWJzY3JpcHRpb247XHJcbiAgYWRkaXRpb25hbFBhcmFtczogSUFkZGl0aW9uYWxQYXJhbXMgPSB7IGdyaWRJZDogJycsIHRvdGFsQ291bnQ6IC0xLCBwYWdlU2l6ZTogMCB9O1xyXG4gIGNoZWNrZWQgPSB0cnVlO1xyXG4gIHBhZ2luYXRpb25BY3Rpb25zOiBBcnJheTxzdHJpbmc+ID0gWydwcmV2JywgJ25leHQnLCAnZmlyc3QnLCAnbGFzdCddO1xyXG4gIHZpc2liaWxpdHlTZWxlY3RlZCA9IFtdO1xyXG4gIGFjdGlvblNlbGVjdGVkID0gJyc7XHJcbiAgY29sdW1uVmlzaWJpbHR5T3B0aW9uczogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9W107XHJcbiAgZ3JpZEFjdGlvbk9wdGlvbnMgPSBncmlkYWN0aW9uO1xyXG4gIGdyaWRDb2x1bW5Nb2RhbE9wZW4gPSBmYWxzZTtcclxuICBncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbiA9IGZhbHNlO1xyXG4gIGdyaWRBY3Rpb24gPSBBY3Rpb247XHJcbiAgcGRmTWFrZSA9IHBkZk1ha2U7XHJcbiAgcmVzb3VyY2U6IElSZXNvdXJjZTtcclxuICBzZWFyY2hCb3hXaWR0aCA9IDA7XHJcbiAgcGFnaW5hdG9yV2lkdGggPSAzNTA7XHJcbiAgZGVmYXVsdENvbERlZjtcclxuICBkaXNwbGF5UGFuZWwgPSB0cnVlO1xyXG4gIGxpbmtzOiBhbnk7XHJcbiAgZmlsdGVyUXVlcnk6IEh0dHBQYXJhbXM7XHJcbiAgaGlkZUdyaWRTZWN0aW9uID0gZmFsc2U7XHJcbiAgcGFnaW5nQWN0aW9uID0gUGFnaW5nQWN0aW9uO1xyXG4gIHNlYXJjaENyaXRlcmlhOiBBcnJheTxJRmlsdGVyPiA9IG5ldyBBcnJheTxJRmlsdGVyPigpO1xyXG4gIGdsb2JhbFJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIHByaXZhdGUgZ3JpZFJlcVVSTCA9ICcnO1xyXG4gIC8vIHByaXZhdGUgZ3JpZFJlcVBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1pbnB1dC1yZW5hbWVcclxuICBASW5wdXQoJ2dyaWRpZCcpIGdyaWRJZDogc3RyaW5nO1xyXG4gIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8taW5wdXQtcmVuYW1lXHJcbiAgQElucHV0KCdncmlkcmVxdWVzdCcpIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlJykgcmVzcG91cmNlQVBJOiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2dyaWRzdGF0ZXJlcXVlc3QnKSBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3BhZ2luZycpIGFsbG93UGFnaW5nID0gZmFsc2U7XHJcbiAgQElucHV0KCdzZXJ2ZXJzaWRlZmlsdGVyJykgYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyID0gZmFsc2U7XHJcbiAgQElucHV0KCdjbGllbnRzaWRlZmlsdGVyJykgYWxsb3dDbGVpbnRTaWRlRmlsdGVyID0gZmFsc2U7XHJcbiAgQElucHV0KCdzZXJ2ZXJzaWRlc29ydCcpIGFsbG93U2VydmVyU2lkZVNvcnQgPSBmYWxzZTtcclxuICBASW5wdXQoJ2NsaWVudHNpZGVzb3J0JykgYWxsb3dDbGllbnRTaWRlU29ydCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnYWxsb3dyb3dzZWxlY3Rpb24nKSBhbGxvd1Jvd1NlbGVjdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgncm93c2VsZWN0aW9uJykgcm93U2VsZWN0aW9uID0gUm93U2VsZWN0aW9uVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCd3aWR0aCcpIHdpZHRoID0gMDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWwgPSAnJztcclxuICBASW5wdXQoJ3NoYXJlZHBhcmFtZXRlcicpIHNoYXJlZFBhcmFtZXRlciA9ICcnO1xyXG4gIEBJbnB1dCgpIG5vZGUgPSAnJztcclxuICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLW91dHB1dC1yZW5hbWVcclxuICBAT3V0cHV0KCdncmlkRXZlbnQnKSBncmlkRXZlbnQ6IEV2ZW50RW1pdHRlcjxJRXZlbnRSZXNwb25zZT4gPSBuZXcgRXZlbnRFbWl0dGVyPElFdmVudFJlc3BvbnNlPigpO1xyXG4gIGlucHV0VmFsdWUgPSAnJztcclxuXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGdyaWRTZXJ2aWNlOiBHcmlkU2VydmljZSxcclxuICAgIHByaXZhdGUgY29tbW9uU2VydmljZUV2ZW50OiBIZWxwZXIsXHJcbiAgICBwcml2YXRlIHJlc2l6ZVNlcnZpY2U6IFJlc2l6ZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgY2hhbmdlRGV0ZWNvclJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuZ3JpZFJlcVVSTCA9IHRoaXMuZ3JpZFJlcXVlc3QudXJsO1xyXG4gICAgLy8gdGhpcy5ncmlkUmVxUGFyYW1zID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXM7XHJcbiAgICB0aGlzLmdsb2JhbFJlc291cmNlID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZTtcclxuICAgIHRoaXMucmVzaXplU2VydmljZS5vblJlc2l6ZSRcclxuICAgICAgLnBpcGUoZGVsYXkoMCkpXHJcbiAgICAgIC5zdWJzY3JpYmUoeCA9PiB7XHJcbiAgICAgICAgaWYgKHggPiAyKSB7XHJcbiAgICAgICAgICB0aGlzLmhpZGVHcmlkU2VjdGlvbiA9IGZhbHNlO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICB0aGlzLmhpZGVHcmlkU2VjdGlvbiA9IHRydWU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMgPSB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5sb2FkR3JpZE9wdGlvbnModGhpcyk7XHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLmdldFN0YXRlKHRoaXMuZ3JpZFN0YXRlUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMgPSBKU09OLnBhcnNlKHJlc3BvbnNlKS5jb2x1bW5zO1xyXG4gICAgICB0aGlzLmNvbHVtblZpc2liaWx0eU9wdGlvbnMgPVxyXG4gICAgICAgIHRoaXMucHJvY2Vzc0NvbHVtblZpc2liaWx0eVN0YXRlKHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyk7XHJcbiAgICAgIGlmICh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldENvbHVtbkRlZnModGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzKTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgdGhpcy5ncmlkU2VydmljZS5nZXRSZXNvdXJjZSh0aGlzLnJlc3BvdXJjZUFQSSkuc3Vic2NyaWJlKChyZXNvdXJjZTogSVJlc291cmNlKSA9PiB7XHJcbiAgICAgIHRoaXMucmVzb3VyY2UgPSByZXNvdXJjZTtcclxuICAgIH0pO1xyXG5cclxuICAgIGlmICh0aGlzLmFsbG93Um93U2VsZWN0aW9uKSB7XHJcbiAgICAgIHRoaXMuZGVmYXVsdENvbERlZiA9IHtcclxuICAgICAgICBoZWFkZXJDaGVja2JveFNlbGVjdGlvbjogaXNGaXJzdENvbHVtbixcclxuICAgICAgICBjaGVja2JveFNlbGVjdGlvbjogaXNGaXJzdENvbHVtbixcclxuICAgICAgfTtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmdyaWRFdmVudFN1YnNjcmlwdGlvbiA9IHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRFdmVudFxyXG4gICAgICAuc3Vic2NyaWJlKChncmlkUmVxdWVzdEV2ZW50OiBJRXZlbnRSZXF1ZXN0KSA9PiB7XHJcbiAgICAgICAgc3dpdGNoIChncmlkUmVxdWVzdEV2ZW50LmV2ZW50dHlwZSkge1xyXG4gICAgICAgICAgY2FzZSBFdmVudFR5cGUuUkVMT0FEOlxyXG4gICAgICAgICAgICB0aGlzLmdyaWRSZXF1ZXN0Q2FsbChncmlkUmVxdWVzdEV2ZW50LmdyaWRDb25maWd1cmF0aW9uLCBncmlkUmVxdWVzdEV2ZW50LmdyaWRDb25maWd1cmF0aW9uLnBhcmFtcyk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICB9XHJcblxyXG4gIG5nT25EZXN0cm95KCkge1xyXG4gICAgdGhpcy5maWx0ZXJRdWVyeSA9IG51bGw7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0ID0gbnVsbDtcclxuICB9XHJcbiAgb25TY3JvbGwoKSB7XHJcbiAgICBjb25zb2xlLmxvZygnc2Nyb2xsZWQhIScpO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCkge1xyXG4gICAgdGhpcy5jYWxjU3R5bGUoKTtcclxuICAgIGNvbnNvbGUubG9nKHRoaXMuZmllbGQpO1xyXG4gIH1cclxuXHJcbiAgc2VhcmNoQ2hhbmdlID0gKGFjdGlvbikgPT4ge1xyXG4gICAgc3dpdGNoIChhY3Rpb24pIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLkZPQ1VTOlxyXG4gICAgICAgIHRoaXMuY2FsY1N0eWxlKGZhbHNlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9wZW5QYW5lbCA9ICgpID0+IHtcclxuICAgIHRoaXMuY2FsY1N0eWxlKHRydWUpO1xyXG4gIH1cclxuXHJcbiAgb25HcmlkUmVhZHkocGFyYW1zKSB7XHJcbiAgICB0aGlzLmdyaWRBcGkgPSBwYXJhbXMuYXBpO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpID0gcGFyYW1zLmNvbHVtbkFwaTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0RGF0YSh0aGlzLmdyaWRSZXF1ZXN0LCB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRDb2x1bW5EZWZzKHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyk7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRSb3dEYXRhKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSk7XHJcbiAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy50b3RhbENvdW50ID0gcmVzcG9uc2UudG90YWw7XHJcbiAgICAgIGlmIChyZXNwb25zZS5fbGlua3MgIT09IG51bGwgJiYgcmVzcG9uc2UuX2xpbmtzLnNlbGYgIT09IG51bGwgJiZcclxuICAgICAgICByZXNwb25zZS5fbGlua3Muc2VsZi5fbnVtICE9PSB1bmRlZmluZWQgJiYgcmVzcG9uc2UuX2xpbmtzLnNlbGYuX251bSAhPT0gbnVsbCkge1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLl9saW5rcy5zZWxmLl9udW07XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5hZGRpdGlvbmFsUGFyYW1zLnBhZ2VTaXplID0gcmVzcG9uc2UuY291bnQ7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5saW5rcyA9IHJlc3BvbnNlLl9saW5rcztcclxuICAgICAgLy8vLyB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkQWRkaXRvbmFsUGFyYW1zKHRoaXMuZ3JpZElkLCByZXNwb25zZS5hZGRpdGlvbmFsUGFyYW1zKTtcclxuICAgICAgdGhpcy5jaGFuZ2VEZXRlY29yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gICAgICBpZiAodGhpcy5zaGFyZWRQYXJhbWV0ZXIgJiYgcmVzcG9uc2VbdGhpcy5zaGFyZWRQYXJhbWV0ZXJdKSB7XHJcbiAgICAgICAgdGhpcy5sYWJlbCA9IChyZXNwb25zZVt0aGlzLnNoYXJlZFBhcmFtZXRlcl0ubGFiZWwpID9cclxuICAgICAgICAgIHJlc3BvbnNlW3RoaXMuc2hhcmVkUGFyYW1ldGVyXS5sYWJlbCA6IHRoaXMubGFiZWw7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHBhcmFtcy5hcGkgJiYgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KSB7XHJcbiAgICAgICAgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KCk7XHJcbiAgICAgIH1cclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgcGFyYW1zLmFwaS5yZXNldFJvd0hlaWdodHMoKTtcclxuICAgICAgfSwgNTAwKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcblxyXG4gIGNvbHVtblNlbGVjdGlvbihjb2x1bW46IGFueSkge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblZpc2libGUoY29sdW1uLmZpZWxkLCBjb2x1bW4uaGlkZSk7XHJcbiAgICBjb2x1bW4uaGlkZSA9ICFjb2x1bW4uaGlkZTtcclxuICB9XHJcblxyXG4gIHNhdmVTdGF0ZSA9ICgpID0+IHtcclxuICAgIGNvbnN0IGNvbHVtblN0YXRlID0gdGhpcy5ncmlkQ29sdW1uQXBpLmdldENvbHVtblN0YXRlKCk7XHJcbiAgICBjb25zdCBzb3J0U3RhdGUgPSB0aGlzLmdyaWRBcGkuZ2V0U29ydE1vZGVsKCk7XHJcbiAgICBjb25zdCBvcmlnaW5hbENvbHVtblN0YXRlID0gdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzO1xyXG5cclxuICAgIGxldCBjb2xEZWYgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgICBjb2xEZWYgPSBidWlsZENvbHVtblN0YXRlKG9yaWdpbmFsQ29sdW1uU3RhdGUsIGNvbHVtblN0YXRlLCBzb3J0U3RhdGUpO1xyXG4gICAgdGhpcy5ncmlkU2VydmljZS5zYXZlU3RhdGUoY29sRGVmLnRvQXJyYXkoKSwgdGhpcy5ncmlkSWQpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgY29uc29sZS5sb2cocmVzcG9uc2UpO1xyXG4gICAgfSk7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uU3RhdGUoY29sRGVmKTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSBmYWxzZTtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgb25GaXJzdERhdGFSZW5kZXJlZChwYXJhbXMpIHtcclxuICAgIGlmIChwYXJhbXMuYXBpICYmIHBhcmFtcy5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCkge1xyXG4gICAgICBwYXJhbXMuYXBpLnNpemVDb2x1bW5zVG9GaXQoKTtcclxuICAgIH1cclxuICB9XHJcbiAgb25TZWxlY3Rpb25DaGFuZ2VkKGV2ZW50KSB7XHJcbiAgICBjb25zdCByb3cgPSBldmVudC5hcGkuZ2V0U2VsZWN0ZWROb2RlcygpO1xyXG4gICAgdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZFNlbGVjdGVkUm93KHJvdyk7XHJcbiAgICBjb25zdCBhcmcgPSB7XHJcbiAgICAgIGV2ZW50dHlwZTogRXZlbnRUeXBlLlNFTEVDVElPTlxyXG4gICAgfTtcclxuICAgIHRoaXMuZ3JpZEV2ZW50LmVtaXQoYXJnKTtcclxuICB9XHJcblxyXG4gIHJlc3RvcmVzdGF0ZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UucmVzdG9yZVN0YXRlKHRoaXMuZ3JpZElkKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGNvbnN0IGdyaWRDb250ZXh0TWVudSA9IEltbXV0YWJsZS5NYXAoSlNPTi5wYXJzZShyZXNwb25zZSkpO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMgPSBKU09OLnBhcnNlKHJlc3BvbnNlKS5jb2x1bW5zO1xyXG4gICAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uU3RhdGUoSlNPTi5wYXJzZShyZXNwb25zZSkuY29sdW1ucyk7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcGluU2VsZWN0aW9uKGNvbHVtbjogYW55LCBrZXkpIHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5QaW5uZWQoY29sdW1uLmZpZWxkLCBrZXkpO1xyXG4gICAgY29sdW1uLnBpbm5lZCA9IGtleTtcclxuICB9XHJcblxyXG4gIG9uSGVhZGVyQ2hhbmdlID0gKGNvbHVtbjogYW55KSA9PiB7XHJcbiAgICBjb25zdCBjb2wgPSB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkFwaS5nZXRDb2x1bW4oY29sdW1uLmNvbElkKTtcclxuXHJcbiAgICAvLyBvYnRhaW4gdGhlIGNvbHVtbiBkZWZpbml0aW9uIGZyb20gdGhlIGNvbHVtblxyXG4gICAgY29uc3QgY29sRGVmID0gY29sLmdldENvbERlZigpO1xyXG5cclxuICAgIC8vIHVwZGF0ZSB0aGUgaGVhZGVyIG5hbWVcclxuICAgIGNvbERlZi5oZWFkZXJOYW1lID0gY29sdW1uLmhlYWRlck5hbWU7XHJcblxyXG4gICAgLy8gdGhlIGNvbHVtbiBpcyBub3cgdXBkYXRlZC4gdG8gcmVmbGVjdCB0aGUgaGVhZGVyIGNoYW5nZSwgZ2V0IHRoZSBncmlkIHJlZnJlc2ggdGhlIGhlYWRlclxyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkucmVmcmVzaEhlYWRlcigpO1xyXG4gIH1cclxuXHJcbiAgb25GaWx0ZXJDaGFuZ2VkKHBhcm1zKSB7XHJcbiAgICBpZiAoIXRoaXMuYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyKSB7XHJcbiAgICAgIHJldHVybjtcclxuICAgIH1cclxuICAgIGNvbnN0IGZpbHRlck1hbmFnZXIgPSBwYXJtcy5hcGkuZmlsdGVyTWFuYWdlci5hbGxGaWx0ZXJzO1xyXG4gICAgY29uc3QgY29sdW1uczogQXJyYXk8c3RyaW5nPiA9IE9iamVjdC5rZXlzKGZpbHRlck1hbmFnZXIpO1xyXG4gICAgbGV0IGZpbHRlclF1ZXJ5ID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIGlmIChjb2x1bW5zLmxlbmd0aCA+IDApIHtcclxuICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBwcmVmZXItZm9yLW9mXHJcbiAgICAgIGNvbnN0IHF1ZXJ5S2V5cyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMua2V5cygpIDogW107XHJcbiAgICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgICBsZXQgdmFsdWUgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpIDogbnVsbDtcclxuICAgICAgICBpZiAodmFsdWUgPT09IHVuZGVmaW5lZCB8fCB2YWx1ZSA9PSBudWxsKSB7XHJcbiAgICAgICAgICB2YWx1ZSA9IHRoaXMuZmlsdGVyUXVlcnkuZ2V0KGtleSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKGtleSwgdmFsdWUpO1xyXG4gICAgICB9KTtcclxuXHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY29sdW1ucy5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNvbnN0IGZpbHRlclZhbCA9IGZpbHRlck1hbmFnZXJbY29sdW1uc1tpXV0uZmlsdGVyUHJvbWlzZS5yZXNvbHV0aW9uLmdldE1vZGVsKCk7XHJcbiAgICAgICAgaWYgKGZpbHRlclZhbCAmJiBmaWx0ZXJWYWwuZmlsdGVyICYmIGZpbHRlclZhbC5maWx0ZXIgIT09ICcnKSB7XHJcbiAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChjb2x1bW5zW2ldLCBmaWx0ZXJWYWwuZmlsdGVyKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25GaWx0ZXJNb2RpZmllZChwYXJtcykge1xyXG4gIH1cclxuXHJcbiAgb25Db2x1bW5SZXNpemVkKGV2ZW50KSB7XHJcbiAgICBpZiAoZXZlbnQuZmluaXNoZWQpIHtcclxuICAgICAgdGhpcy5ncmlkQXBpLnJlc2V0Um93SGVpZ2h0cygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25Tb3J0Q2hhbmdlZChwYXJtcykge1xyXG4gICAgaWYgKCF0aGlzLmFsbG93U2VydmVyU2lkZVNvcnQpIHtcclxuICAgICAgcmV0dXJuO1xyXG4gICAgfVxyXG4gICAgY29uc3Qgc29ydGluTWFuYWdlciA9IHBhcm1zLmFwaS5nZXRTb3J0TW9kZWwoKTtcclxuICAgIGlmIChzb3J0aW5NYW5hZ2VyLmxlbmd0aCA+IDApIHtcclxuICAgICAgbGV0IHBhcm1zUXVlcnlSZXEgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5hcHBlbmQoJ19zb3J0JywgKHNvcnRpbk1hbmFnZXJbMF0uc29ydCA9PT0gJ2Rlc2MnID8gJy0nIDogJycpICsgc29ydGluTWFuYWdlclswXS5jb2xJZCk7XHJcbiAgICAgIGNvbnN0IGluaXRpYWxRdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG4gICAgICAvLyAvLyBjb25zdCBmaWx0ZXJRdWVyeUtleXMgPSB0aGlzLmZpbHRlclF1ZXJ5ID8gdGhpcy5maWx0ZXJRdWVyeS5rZXlzKCkgOiBbXTtcclxuXHJcbiAgICAgIGluaXRpYWxRdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgICAgaWYgKGtleS5pbmRleE9mKCdfc29ydCcpIDwgMCkge1xyXG4gICAgICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuYXBwZW5kKGtleSwgdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkpO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcblxyXG4gICAgICBpZiAodGhpcy5zZWFyY2hDcml0ZXJpYS5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgdGhpcy5zZWFyY2hDcml0ZXJpYS5mb3JFYWNoKGZpbHRlciA9PiB7XHJcbiAgICAgICAgICBpZiAocGFybXNRdWVyeVJlcS5oYXMoZmlsdGVyLmZpZWxkKSkge1xyXG4gICAgICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5kZWxldGUoZmlsdGVyLmZpZWxkKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLnNldChmaWx0ZXIuZmllbGQsIGZpbHRlci52YWx1ZSk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGlmIChwYXJtc1F1ZXJ5UmVxLmhhcygnc3RhcnQnKSkge1xyXG4gICAgICAgIHBhcm1zUXVlcnlSZXEuZGVsZXRlKCdzdGFydCcpO1xyXG4gICAgICB9XHJcbiAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLnNldCgnc3RhcnQnLCAodGhpcy5wYWdlIC0gMSkudG9TdHJpbmcoKSk7XHJcblxyXG4gICAgICB0aGlzLmdyaWRVcGRhdGVSZXF1ZXN0Q2FsbCh0aGlzLmdyaWRSZXF1ZXN0LCBwYXJtc1F1ZXJ5UmVxKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHBhZ2luZ0NhbGwgPSAocGFnZU51bWJlcjogbnVtYmVyLCBhY3Rpb246IFBhZ2luZ0FjdGlvbikgPT4ge1xyXG4gICAgbGV0IHJlY29yZEZldGNoTGluazogSVJlcXVlc3QgPSB7XHJcbiAgICAgIHVybDogJycsXHJcbiAgICAgIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbiAgICB9XHJcbiAgICBzd2l0Y2ggKGFjdGlvbikge1xyXG4gICAgICBjYXNlIHRoaXMucGFnaW5nQWN0aW9uLkZpcnN0OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLmZpcnN0LmhyZWY7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgdGhpcy5wYWdpbmdBY3Rpb24uTmV4dDpcclxuICAgICAgICByZWNvcmRGZXRjaExpbmsudXJsID0gdGhpcy5saW5rcy5uZXh0LmhyZWY7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgdGhpcy5wYWdpbmdBY3Rpb24uUHJldjpcclxuICAgICAgICByZWNvcmRGZXRjaExpbmsudXJsID0gdGhpcy5saW5rcy5wcmV2LmhyZWY7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgdGhpcy5wYWdpbmdBY3Rpb24uTGFzdDpcclxuICAgICAgICByZWNvcmRGZXRjaExpbmsudXJsID0gdGhpcy5saW5rcy5sYXN0LmhyZWY7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKHJlY29yZEZldGNoTGluay51cmwgPT09IG51bGwpIHtcclxuICAgICAgcmV0dXJuO1xyXG4gICAgfVxyXG5cclxuXHJcbiAgICB0aGlzLnBhZ2UgPSBwYWdlTnVtYmVyO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdC5tZXRob2R0eXBlID0gcmVjb3JkRmV0Y2hMaW5rLm1ldGhvZHR5cGU7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0LnVybCA9IHRoaXMuZ3JpZFJlcVVSTDtcclxuICAgIHRoaXMubmV4dFJlY29yZCh0aGlzLmdyaWRSZXF1ZXN0LCBwYWdlTnVtYmVyKTtcclxuICB9XHJcblxyXG4gIHNlYXJjaENhbGwgPSAoc2VhcmNoQ3JpdGVyaWE6IEFycmF5PElGaWx0ZXI+KSA9PiB7XHJcbiAgICBpZiAodGhpcy5hbGxvd0NsZWludFNpZGVGaWx0ZXIpIHtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0RmlsdGVyTW9kZWwobnVsbCk7XHJcbiAgICAgIHNlYXJjaENyaXRlcmlhLmZvckVhY2goKGNvbDogSUZpbHRlcikgPT4ge1xyXG4gICAgICAgIGNvbnN0IGZpbHRlckluc3RhbmNlID0gdGhpcy5ncmlkQXBpLmdldEZpbHRlckluc3RhbmNlKGNvbC5maWVsZCk7XHJcbiAgICAgICAgc3dpdGNoIChjb2wudHlwZSkge1xyXG4gICAgICAgICAgY2FzZSAnc3RyaW5nJzpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnY29uc3RhaW5zJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAnbnVtYmVyJzpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnZXF1YWxzJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnY29uc3RhaW5zJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgICBmaWx0ZXJJbnN0YW5jZS5hcHBseU1vZGVsKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmdyaWRBcGkub25GaWx0ZXJDaGFuZ2VkKCk7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMuYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyKSB7XHJcbiAgICAgIHRoaXMuc2VhcmNoQ3JpdGVyaWEgPSBbLi4uc2VhcmNoQ3JpdGVyaWFdO1xyXG4gICAgICBsZXQgcGFybXNRdWVyeVJlcSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgIGNvbnN0IGluaXRpYWxRdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG5cclxuICAgICAgaW5pdGlhbFF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgICBpZiAoa2V5LmluZGV4T2YoJ19zb3J0JykgPCAwKSB7XHJcbiAgICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5hcHBlbmQoa2V5LCB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5nZXQoa2V5KSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuXHJcbiAgICAgIGlmIChzZWFyY2hDcml0ZXJpYS5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgc2VhcmNoQ3JpdGVyaWEuZm9yRWFjaChmaWx0ZXIgPT4ge1xyXG4gICAgICAgICAgaWYgKHBhcm1zUXVlcnlSZXEuaGFzKGZpbHRlci5maWVsZCkpIHtcclxuICAgICAgICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuZGVsZXRlKGZpbHRlci5maWVsZCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5zZXQoZmlsdGVyLmZpZWxkLCBmaWx0ZXIudmFsdWUpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIGNvbnN0IHNvcnRpbk1hbmFnZXIgPSB0aGlzLmdyaWRBcGkuZ2V0U29ydE1vZGVsKCk7XHJcbiAgICAgIGlmIChzb3J0aW5NYW5hZ2VyICE9PSBudWxsICYmIHNvcnRpbk1hbmFnZXIubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIGlmIChwYXJtc1F1ZXJ5UmVxLmhhcygnX3NvcnQnKSkge1xyXG4gICAgICAgICAgcGFybXNRdWVyeVJlcS5kZWxldGUoJ19zb3J0Jyk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLmFwcGVuZCgnX3NvcnQnLCAoc29ydGluTWFuYWdlclswXS5zb3J0ID09PSAnZGVzYycgPyAnLScgOiAnJykgKyBzb3J0aW5NYW5hZ2VyWzBdLmNvbElkKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgaWYgKHBhcm1zUXVlcnlSZXEuaGFzKCdzdGFydCcpKSB7XHJcbiAgICAgICAgcGFybXNRdWVyeVJlcS5kZWxldGUoJ3N0YXJ0Jyk7XHJcbiAgICAgIH1cclxuICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuc2V0KCdzdGFydCcsICcwJyk7XHJcblxyXG4gICAgICB0aGlzLnBhZ2UgPSAxO1xyXG4gICAgICB0aGlzLmdyaWRSZXF1ZXN0LnVybCA9IHRoaXMuZ3JpZFJlcVVSTDtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgcGFybXNRdWVyeVJlcSk7XHJcbiAgICAgIHRoaXMuc2VhcmNoQ3JpdGVyaWEgPSBbLi4uc2VhcmNoQ3JpdGVyaWFdO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG4gIHZpc2liaWxpdHlDaGFuZ2UgPSAoZmllbGRzOiBBcnJheTxzdHJpbmc+KSA9PiB7XHJcbiAgICB0aGlzLmNvbHVtblZpc2liaWx0eU9wdGlvbnMuZm9yRWFjaCgoZmllbGQpID0+IHtcclxuICAgICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblZpc2libGUoZmllbGQudmFsdWUsICEoZmllbGRzLmluZGV4T2YoZmllbGQudmFsdWUpIDwgMCkpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBncmlkQWN0aW9uQ2hhbmdlID0gKGFjdGlvbikgPT4ge1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgc3dpdGNoIChwYXJzZUludChhY3Rpb24pKSB7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlNBVkU6XHJcbiAgICAgICAgdGhpcy5zYXZlU3RhdGUoKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uUkVGUkVTSDpcclxuICAgICAgICB0aGlzLmdyaWRBcGkuc2V0U29ydE1vZGVsKG51bGwpO1xyXG4gICAgICAgIHRoaXMuc2VhcmNoQ3JpdGVyaWEgPSBuZXcgQXJyYXk8SUZpbHRlcj4oKTtcclxuICAgICAgICB0aGlzLnNlYXJjaENvbXAucmVtb3ZlQWxsKCk7XHJcbiAgICAgICAgdGhpcy5maWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgICAgY29uc3QgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgICAgICBpZiAocXVlcnlLZXlzLmxlbmd0aCA+IDApIHtcclxuICAgICAgICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKGtleSA9PiB7XHJcbiAgICAgICAgICAgIGxldCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkgOiBudWxsO1xyXG4gICAgICAgICAgICB0aGlzLmZpbHRlclF1ZXJ5ID0gdGhpcy5maWx0ZXJRdWVyeS5zZXQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgdGhpcy5maWx0ZXJRdWVyeSA9IHRoaXMuZmlsdGVyUXVlcnkuc2V0KCdzdGFydCcsICcwJyk7XHJcblxyXG4gICAgICAgIHRoaXMucGFnZSA9IDE7XHJcbiAgICAgICAgdGhpcy5ncmlkUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgdGhpcy5maWx0ZXJRdWVyeSk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLkVYQ0VMOlxyXG4gICAgICAgIC8vIGNvbnN0IHBhcmFtcyA9IHsgcHJvY2Vzc0NlbGxDYWxsYmFjazogZXhwb3J0VG9Db2x1bW4gfTtcclxuICAgICAgICAvLyB0aGlzLmdyaWRBcGkuZXhwb3J0RGF0YUFzQ3N2KHBhcmFtcyk7XHJcbiAgICAgICAgdGhpcy5leHBvcnRYTFNYKCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlBERjpcclxuICAgICAgICAvLy8vdGhpcy5nZW5lcmF0ZVBkZigpO1xyXG4gICAgICAgIHRoaXMucGRmRXhwb3J0KCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlJFU1RPUkU6XHJcbiAgICAgICAgdGhpcy5yZXN0b3Jlc3RhdGUoKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uRURJVDpcclxuICAgICAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW4gPSB0cnVlO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5WSVNJQklMVFk6XHJcbiAgICAgICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbiA9IHRydWU7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgICB0aGlzLmFjdGlvblNlbGVjdGVkID0gJyc7XHJcbiAgfVxyXG5cclxuICBwcm9jZXNzQ29sdW1uVmlzaWJpbHR5U3RhdGUoY29sRGVmOiBBcnJheTxDb2xEZWY+KSB7XHJcbiAgICBjb25zdCBvcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH1bXSA9IFtdO1xyXG4gICAgY29sRGVmLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICBjb25zdCBvcHRpb246IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfSA9IHsgdmFsdWU6ICcnIH07XHJcbiAgICAgIG9wdGlvbi52YWx1ZSA9IGNvbC5maWVsZCxcclxuICAgICAgICBvcHRpb24ubGFiZWwgPSBjb2wuaGVhZGVyTmFtZTtcclxuICAgICAgaWYgKCFjb2wuaGlkZSkge1xyXG4gICAgICAgIHRoaXMudmlzaWJpbGl0eVNlbGVjdGVkLnB1c2goY29sLmZpZWxkKTtcclxuICAgICAgfVxyXG4gICAgICBvcHRpb25zLnB1c2gob3B0aW9uKTtcclxuICAgIH1cclxuICAgICk7XHJcbiAgICByZXR1cm4gb3B0aW9ucztcclxuICB9XHJcblxyXG5cclxuICBleHBvcnRYTFNYID0gKCkgPT4ge1xyXG4gICAgY29uc3QgZGF0YSA9IFtcclxuICAgICAgW10gLy8gaGVhZGVyIHJvd1xyXG4gICAgXTtcclxuICAgIGNvbnN0IHJvd3MgPSB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGE7XHJcbiAgICBjb25zdCBzaGVldCA9IHt9O1xyXG4gICAgbGV0IGogPSAwO1xyXG4gICAgY29uc3QgY29sdW1ucyA9IHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcztcclxuICAgIGNvbnN0IGxlZnRDb2wgPSBbXTtcclxuICAgIGNvbnN0IG1pZENvbCA9IFtdO1xyXG4gICAgY29uc3QgcmlnaHRDb2wgPSBbXTtcclxuICAgIGNvbHVtbnMuZm9yRWFjaCgoY29sOiBhbnkpID0+IHtcclxuICAgICAgaWYgKChjb2wuaGVhZGVyTmFtZSkgJiYgKGNvbC5oZWFkZXJOYW1lICE9PSAnJykpIHtcclxuICAgICAgICBpZiAoY29sLnBpbm5lZExlZnQgJiYgY29sLnBpbm5lZExlZnQgPT09IHRydWUpIHtcclxuICAgICAgICAgIGxlZnRDb2wucHVzaChjb2wpO1xyXG4gICAgICAgIH0gZWxzZSBpZiAoY29sLnBpbm5lZFJpZ2h0ICYmIGNvbC5waW5uZWRSaWdodCA9PT0gdHJ1ZSkge1xyXG4gICAgICAgICAgcmlnaHRDb2wucHVzaChjb2wpO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICBtaWRDb2wucHVzaChjb2wpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3QgZmluID0gbGVmdENvbC5jb25jYXQobWlkQ29sKS5jb25jYXQocmlnaHRDb2wpO1xyXG5cclxuICAgIGZpbi5mb3JFYWNoKChjb2wsIGkpID0+IHtcclxuICAgICAgLy8gaGlkZSBjb2x1bW4gaGVhZGVyIGluIGV4cG9ydFxyXG4gICAgICBsZXQgc2hvd0NvbEhlYWRlciA9IHRydWU7XHJcbiAgICAgIGlmIChjb2wuZXhwb3J0VG9Db2wgJiYgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsXHJcbiAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sICE9PSAnJyAmJiBjb2wuZXhwb3J0VG9Db2wgPT09IGZhbHNlKSB7XHJcbiAgICAgICAgc2hvd0NvbEhlYWRlciA9IGZhbHNlO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBpZiAoY29sLmhlYWRlck5hbWUpIHtcclxuICAgICAgICBpZiAoIWNvbC5oaWRlICYmIGNvbC5oZWFkZXJOYW1lICE9PSAnJykge1xyXG4gICAgICAgICAgY29uc3QgbG9jID0gWExTWC51dGlscy5lbmNvZGVfY2VsbCh7XHJcbiAgICAgICAgICAgIHI6IDAsXHJcbiAgICAgICAgICAgIGM6IGpcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgaWYgKHNob3dDb2xIZWFkZXIpIHtcclxuICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICB2OiBjb2wuaGVhZGVyTmFtZVxyXG4gICAgICAgICAgICB9O1xyXG4gICAgICAgICAgICBqKys7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBsZXQgZW5kTG9jO1xyXG4gICAgcm93cy5mb3JFYWNoKChyb3csIHJpKSA9PiB7XHJcblxyXG4gICAgICByaSArPSAxO1xyXG5cclxuICAgICAgbGV0IGNpID0gMDtcclxuICAgICAgZmluLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wuZmllbGQgIT09ICdzZWxlY3Rpb25Sb3dIZWFkZXJDb2wnKSB7XHJcblxyXG4gICAgICAgICAgLy8gaGlkZSBjb2x1bW4gZnJvbSBleHBvcnQgdG8gZXhjZWxcclxuICAgICAgICAgIGxldCBzaG93Q29sID0gdHJ1ZTtcclxuICAgICAgICAgIGlmIChjb2wuZXhwb3J0VG9Db2xcclxuICAgICAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsICYmXHJcbiAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbCAhPT0gJydcclxuICAgICAgICAgICAgJiYgY29sLmV4cG9ydFRvQ29sID09PSBmYWxzZSkge1xyXG4gICAgICAgICAgICBzaG93Q29sID0gZmFsc2U7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoc2hvd0NvbCAmJiAhY29sLmhpZGUpIHtcclxuICAgICAgICAgICAgY29uc3QgbG9jID0gWExTWC51dGlscy5lbmNvZGVfY2VsbCh7XHJcbiAgICAgICAgICAgICAgcjogcmksXHJcbiAgICAgICAgICAgICAgYzogY2lcclxuICAgICAgICAgICAgfSk7XHJcblxyXG4gICAgICAgICAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmXHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sICE9PSBudWxsICYmXHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sICE9PSAnJyAmJlxyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbC5sZW5ndGggPiAwKSB7XHJcblxyXG4gICAgICAgICAgICAgIGxldCB2YWwgPSAnJztcclxuICAgICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wuZm9yRWFjaChjb2wuZXhwb3J0VG9Db2wsIChpdGVtKSA9PiB7XHJcbiAgICAgICAgICAgICAgICAvLyB2YWwgKz0gcm93LmVudGl0eVtpdGVtLmNvbF07XHJcbiAgICAgICAgICAgICAgICB2YWwgKz0gKHJvdy5lbnRpdHlbaXRlbS5jb2xdXHJcbiAgICAgICAgICAgICAgICAgICYmIHJvdy5lbnRpdHlbaXRlbS5jb2xdICE9IG51bGwpID8gcm93LmVudGl0eVtpdGVtLmNvbF0gKyAnICcgOiAnJztcclxuICAgICAgICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICAgIHY6IHZhbCxcclxuICAgICAgICAgICAgICAgIHQ6ICdzJ1xyXG4gICAgICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgICB9IGVsc2Uge1xyXG5cclxuICAgICAgICAgICAgICAvL2lmIChjb2wuY29sRGVmLnZpc2libGUpIHtcclxuICAgICAgICAgICAgICBzaGVldFtsb2NdID0ge1xyXG4gICAgICAgICAgICAgICAgdjogKChyb3dbY29sLmZpZWxkXSlcclxuICAgICAgICAgICAgICAgICAgJiYgcm93W2NvbC5maWVsZF0gIT0gbnVsbCkgP1xyXG4gICAgICAgICAgICAgICAgICByb3dbY29sLmZpZWxkXSA6ICcnLFxyXG4gICAgICAgICAgICAgICAgdDogJ3MnXHJcbiAgICAgICAgICAgICAgfTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICBlbmRMb2MgPSBsb2M7XHJcbiAgICAgICAgICAgIGNpICs9IDE7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgIH0pO1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCBhYWE6IGFueSA9ICdBMSc7XHJcbiAgICBzaGVldFsnIXJlZiddID0gWExTWC51dGlscy5lbmNvZGVfcmFuZ2Uoe1xyXG4gICAgICBzOiBhYWEsXHJcbiAgICAgIGU6IGVuZExvY1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCB3b3JrYm9vayA9IHtcclxuICAgICAgU2hlZXROYW1lczogWydTaGVldDEnXSxcclxuICAgICAgU2hlZXRzOiB7XHJcbiAgICAgICAgU2hlZXQxOiBzaGVldFxyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gICAgY29uc3Qgd29wdHMgPSB7XHJcbiAgICB9O1xyXG4gICAgY29uc3Qgd2JvdXQgPSBYTFNYLndyaXRlKHdvcmtib29rLCB7XHJcbiAgICAgIGJvb2tUeXBlOiAneGxzeCcsXHJcbiAgICAgIGJvb2tTU1Q6IGZhbHNlLFxyXG4gICAgICB0eXBlOiAnYmluYXJ5J1xyXG4gICAgfSk7XHJcblxyXG4gICAgc2F2ZUFzKG5ldyBCbG9iKFtzMmFiKHdib3V0KV0sIHtcclxuICAgICAgdHlwZTogJydcclxuICAgIH0pLCB0aGlzLmdyaWRJZCArICcueGxzeCcpO1xyXG5cclxuICAgIGZ1bmN0aW9uIHMyYWIocykge1xyXG4gICAgICBjb25zdCBidWYgPSBuZXcgQXJyYXlCdWZmZXIocy5sZW5ndGgpO1xyXG4gICAgICBjb25zdCB2aWV3ID0gbmV3IFVpbnQ4QXJyYXkoYnVmKTtcclxuICAgICAgZm9yICh2YXIgaSA9IDA7IGkgIT0gcy5sZW5ndGg7ICsraSkgdmlld1tpXSA9IHMuY2hhckNvZGVBdChpKSAmIDB4RkY7XHJcbiAgICAgIHJldHVybiBidWY7XHJcbiAgICB9XHJcbiAgfVxyXG4gIC8vIGdyaWRDb2x1bW5Nb2RhbENsb3NlID0gKCkgPT4ge1xyXG5cclxuICAvLyB9XHJcblxyXG4gIGdyaWRDb2x1bW5Nb2RhbENsb3NlID0gKCkgPT4ge1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuID0gIXRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbjtcclxuICB9XHJcblxyXG4gIGdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlDbG9zZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSAhdGhpcy5ncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5T3BlbjtcclxuICB9XHJcblxyXG4gIGdlbmVyYXRlUGRmKCkge1xyXG4gICAgbGV0IGtleXNBcnJheSA9IFtdOy8vT2JqZWN0LmtleXModGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhWzBdKTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChjb2x1bW4pID0+IHtcclxuICAgICAga2V5c0FycmF5LnB1c2goY29sdW1uWydmaWVsZCddKTtcclxuICAgIH0pO1xyXG4gICAgbGV0IGRvY3VtZW50RGVmaW5pdGlvbiA9IHtcclxuICAgICAgY29udGVudDogW1xyXG4gICAgICAgIHtcclxuICAgICAgICAgIGxheW91dDogJ2xpZ2h0SG9yaXpvbnRhbExpbmVzJywgLy8gb3B0aW9uYWxcclxuICAgICAgICAgIHRhYmxlOiB7XHJcbiAgICAgICAgICAgIC8vIGhlYWRlcnMgYXJlIGF1dG9tYXRpY2FsbHkgcmVwZWF0ZWQgaWYgdGhlIHRhYmxlIHNwYW5zIG92ZXIgbXVsdGlwbGUgcGFnZXNcclxuICAgICAgICAgICAgLy8geW91IGNhbiBkZWNsYXJlIGhvdyBtYW55IHJvd3Mgc2hvdWxkIGJlIHRyZWF0ZWQgYXMgaGVhZGVyc1xyXG4gICAgICAgICAgICBoZWFkZXJSb3dzOiAxLFxyXG4gICAgICAgICAgICAvLyAgd2lkdGhzOiBbICcqJywgJ2F1dG8nLCAxMDAsICcqJyBdLFxyXG5cclxuICAgICAgICAgICAgYm9keTogW1xyXG4gICAgICAgICAgICBdXHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICBdLFxyXG4gICAgICBzdHlsZXM6IHtcclxuICAgICAgICBmb290ZXJTdHlsZToge1xyXG4gICAgICAgICAgZm9udFNpemU6IDEwLFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIG1hcmdpbjogWzQwLCAwLCAwLCAwXVxyXG4gICAgICAgIH0sXHJcbiAgICAgICAgaGVhZGVyOiB7XHJcbiAgICAgICAgICBmb250U2l6ZTogMjAsXHJcbiAgICAgICAgICBib2xkOiB0cnVlLFxyXG4gICAgICAgICAgbWFyZ2luOiBbNDAsIDIwLCAwLCAwXVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfTtcclxuICAgIGRvY3VtZW50RGVmaW5pdGlvbi5jb250ZW50WzBdLnRhYmxlLmJvZHkucHVzaChrZXlzQXJyYXkpO1xyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEubGVuZ3RoOyBpKyspIHtcclxuICAgICAgY29uc3Qgcm93ID0gW107XHJcbiAgICAgIGZvciAobGV0IGogPSAwOyBqIDwga2V5c0FycmF5Lmxlbmd0aDsgaisrKSB7XHJcbiAgICAgICAgY29uc3Qga2V5ID0ga2V5c0FycmF5W2pdO1xyXG4gICAgICAgIHJvdy5wdXNoKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YVtpXVtrZXldKTtcclxuICAgICAgfVxyXG4gICAgICBkb2N1bWVudERlZmluaXRpb24uY29udGVudFswXS50YWJsZS5ib2R5LnB1c2gocm93KTtcclxuICAgIH1cclxuICAgIC8vY29uc3QgZG9jdW1lbnREZWZpbml0aW9uID0geyBjb250ZW50OiAnVGhpcyBpcyBhbiBzYW1wbGUgUERGIHByaW50ZWQgd2l0aCBwZGZNYWtlJyB9O1xyXG4gICAgY29uc3QgdGFibGVMYXlvdXRzID0ge1xyXG4gICAgICBleGFtcGxlTGF5b3V0OiB7XHJcbiAgICAgICAgaExpbmVXaWR0aDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIGlmIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUuYm9keS5sZW5ndGgpIHtcclxuICAgICAgICAgICAgcmV0dXJuIDA7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IG5vZGUudGFibGUuaGVhZGVyUm93cykgPyAyIDogMTtcclxuICAgICAgICB9LFxyXG4gICAgICAgIHZMaW5lV2lkdGg6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoKSA/IDIgOiAxO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgaExpbmVDb2xvcjogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLmJvZHkubGVuZ3RoKSA/ICdibGFjaycgOiAnZ3JheSc7XHJcbiAgICAgICAgfSxcclxuICAgICAgICBwYWRkaW5nTGVmdDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLndpZHRocy5sZW5ndGgpID8gJ2JsYWNrJyA6ICdncmF5JztcclxuICAgICAgICB9LFxyXG4gICAgICAgIHBhZGRpbmdSaWdodDogKGksIG5vZGUpID0+IHtcclxuICAgICAgICAgIHJldHVybiAoaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoIC0gMSkgPyAwIDogODtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH07XHJcbiAgICB0aGlzLnBkZk1ha2UuY3JlYXRlUGRmKGRvY3VtZW50RGVmaW5pdGlvbiwgdGFibGVMYXlvdXRzKS5vcGVuKCk7XHJcbiAgfVxyXG5cclxuICBwZGZFeHBvcnQgPSAoKSA9PiB7XHJcbiAgICBjb25zdCBleHBvcnRDb2x1bW5IZWFkZXJzID0gdGhpcy5nZXRDb2x1bW5IZWFkZXJzKCk7XHJcbiAgICBjb25zdCBleHBvcnREYXRhID0gdGhpcy5nZXREYXRhKGV4cG9ydENvbHVtbkhlYWRlcnMpO1xyXG4gICAgY29uc3QgZG9jRGVmaW5pdGlvbiA9IHRoaXMucHJlcGFyZUFzUGRmKGV4cG9ydENvbHVtbkhlYWRlcnMsIGV4cG9ydERhdGEpO1xyXG4gICAgY29uc3QgaXNJRU9yRWRnZSA9IC9tc2llXFxzfHRyaWRlbnRcXC98ZWRnZVxcLy9pLnRlc3Qod2luZG93Lm5hdmlnYXRvci51c2VyQWdlbnQpXHJcblxyXG4gICAgaWYgKGlzSUVPckVkZ2UpIHtcclxuICAgICAgdGhpcy5kb3dubG9hZFBERih0aGlzLmxhYmVsLCBkb2NEZWZpbml0aW9uKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHBkZk1ha2UuY3JlYXRlUGRmKGRvY0RlZmluaXRpb24pLm9wZW4oKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGRvd25sb2FkUERGID0gKGZpbGVOYW1lLCBkb2NEZWZpbml0aW9uKSA9PiB7XHJcbiAgICBjb25zdCBEID0gZG9jdW1lbnQ7XHJcbiAgICBjb25zdCBhID0gRC5jcmVhdGVFbGVtZW50KCdhJyk7XHJcbiAgICBjb25zdCBzdHJNaW1lVHlwZSA9ICdhcHBsaWNhdGlvbi9vY3RldC1zdHJlYW07Y2hhcnNldD11dGYtOCc7XHJcbiAgICBsZXQgcmF3RmlsZTtcclxuICAgIGxldCBpZVZlcnNpb247XHJcblxyXG4gICAgaWVWZXJzaW9uID0gLypAY2Nfb24hQCovZmFsc2UgfHwgISFkb2N1bWVudFsnZG9jdW1lbnRNb2RlJ107XHJcblxyXG4gICAgY29uc3QgZG9jID0gcGRmTWFrZS5jcmVhdGVQZGYoZG9jRGVmaW5pdGlvbik7XHJcbiAgICBsZXQgYmxvYjtcclxuXHJcbiAgICBkb2MuZ2V0QnVmZmVyKChidWZmZXIpID0+IHtcclxuICAgICAgYmxvYiA9IG5ldyBCbG9iKFtidWZmZXJdKTtcclxuXHJcbiAgICAgIC8vIElFMTArXHJcbiAgICAgIGlmIChuYXZpZ2F0b3IubXNTYXZlQmxvYikge1xyXG4gICAgICAgIHJldHVybiBuYXZpZ2F0b3IubXNTYXZlQmxvYihcclxuICAgICAgICAgIGJsb2IsIGZpbGVOYW1lXHJcbiAgICAgICAgKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgLy8gUHJldmlvdXNseTogICYmIGllVmVyc2lvbiA8IDEwXHJcbiAgICAgIC8vIGllVmVyc2lvbiBub3cgcmV0dXJucyBhIGJvb2xlYW4gZm9yIHRoZVxyXG4gICAgICAvLyBzYWtlIG9mIHNhbml0eS4gV2UganVzdCBjaGVjayBgbXNTYXZlQmxvYmAgZmlyc3QuXHJcbiAgICAgIGlmIChpZVZlcnNpb24pIHtcclxuICAgICAgICBjb25zdCBmcmFtZSA9IEQuY3JlYXRlRWxlbWVudCgnaWZyYW1lJyk7XHJcbiAgICAgICAgZG9jdW1lbnQuYm9keS5hcHBlbmRDaGlsZChmcmFtZSk7XHJcblxyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQub3BlbigndGV4dC9odG1sJywgJ3JlcGxhY2UnKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50LndyaXRlKGJsb2IpO1xyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQuY2xvc2UoKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmZvY3VzKCk7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5kb2N1bWVudC5leGVjQ29tbWFuZCgnU2F2ZUFzJywgdHJ1ZSwgZmlsZU5hbWUpO1xyXG5cclxuICAgICAgICBkb2N1bWVudC5ib2R5LnJlbW92ZUNoaWxkKGZyYW1lKTtcclxuICAgICAgICByZXR1cm4gdHJ1ZTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRDb2x1bW5IZWFkZXJzID0gKCkgPT4ge1xyXG4gICAgbGV0IGhlYWRlcnMgPSBbXTtcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcy5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcbiAgICAgIGlmICgoIWdyaWRDb2wuaGlkZSkgJiZcclxuICAgICAgICBncmlkQ29sLmV4cG9ydGVyU3VwcHJlc3NFeHBvcnQgIT09IHRydWUpIHtcclxuICAgICAgICBoZWFkZXJzLnB1c2goe1xyXG4gICAgICAgICAgbmFtZTogZ3JpZENvbC5maWVsZCxcclxuICAgICAgICAgIGRpc3BsYXlOYW1lOiBncmlkQ29sLmhlYWRlck5hbWUsXHJcbiAgICAgICAgICB3aWR0aDogZ3JpZENvbC53aWR0aCxcclxuICAgICAgICAgIGV4cG9ydFRvQ29sOiBncmlkQ29sLmdyaWRDb2wsXHJcbiAgICAgICAgICBhbGlnbjogZ3JpZENvbC50eXBlID09PSAnbnVtYmVyJyA/ICdyaWdodCcgOiAnbGVmdCdcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICBoZWFkZXJzID0gaGVhZGVycy5zbGljZSgwLCAxMSk7XHJcbiAgICByZXR1cm4gaGVhZGVycztcclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoY29sdW1uSGVhZGVyKSA9PiB7XHJcbiAgICBjb25zdCBkYXRhID0gW107XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEuZm9yRWFjaCgocm93LCBpbmRleCkgPT4ge1xyXG4gICAgICBpZiAocm93LmV4cG9ydGVyRW5hYmxlRXhwb3J0aW5nICE9PSBmYWxzZSkge1xyXG4gICAgICAgIGNvbnN0IGV4dHJhY3RlZFJvdyA9IFtdO1xyXG4gICAgICAgIGNvbHVtbkhlYWRlci5mb3JFYWNoKChncmlkQ29sOiBhbnksIGluZGV4KSA9PiB7XHJcblxyXG4gICAgICAgICAgY29uc3QgY2VsbFZhbHVlID0gcm93W2dyaWRDb2wubmFtZV07XHJcbiAgICAgICAgICBjb25zdCBleHRyYWN0ZWRGaWVsZCA9IHtcclxuICAgICAgICAgICAgdmFsdWU6XHJcbiAgICAgICAgICAgICAgdGhpcy5leHBvcnRlckZpZWxkQ2FsbGJhY2socm93LCBncmlkQ29sLCBjZWxsVmFsdWUpXHJcbiAgICAgICAgICB9O1xyXG4gICAgICAgICAgZXh0cmFjdGVkUm93LnB1c2goZXh0cmFjdGVkRmllbGQpO1xyXG4gICAgICAgIH0pO1xyXG5cclxuICAgICAgICBkYXRhLnB1c2goZXh0cmFjdGVkUm93KTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gZGF0YTtcclxuICB9XHJcblxyXG4gIGZvcm1hdFJvd0FzUGRmID0gKCkgPT4ge1xyXG4gICAgcmV0dXJuIChyb3cpID0+IHtcclxuICAgICAgcmV0dXJuIHJvdy5tYXAodGhpcy5mb3JtYXRGaWVsZEFzUGRmU3RyaW5nKTtcclxuICAgIH07XHJcbiAgfVxyXG5cclxuICBwcmVwYXJlQXNQZGYgPSAoZXhwb3J0Q29sdW1uSGVhZGVycywgZXhwb3J0RGF0YSkgPT4ge1xyXG4gICAgY29uc3QgaGVhZGVyV2lkdGhzID0gdGhpcy5jYWxjdWxhdGVQZGZIZWFkZXJXaWR0aHMoZXhwb3J0Q29sdW1uSGVhZGVycyk7XHJcblxyXG4gICAgY29uc3QgaGVhZGVyQ29sdW1ucyA9IGV4cG9ydENvbHVtbkhlYWRlcnMubWFwKChoZWFkZXIpID0+IHtcclxuICAgICAgcmV0dXJuIHsgdGV4dDogaGVhZGVyLmhlYWRlck5hbWUgPT09IHVuZGVmaW5lZCA/IGhlYWRlci5kaXNwbGF5TmFtZSA6IGhlYWRlci5oZWFkZXJOYW1lLCBzdHlsZTogJ3RhYmxlSGVhZGVyJyB9O1xyXG4gICAgfSk7XHJcblxyXG4gICAgY29uc3Qgc3RyaW5nRGF0YSA9IGV4cG9ydERhdGEubWFwKHRoaXMuZm9ybWF0Um93QXNQZGYoKSk7XHJcblxyXG4gICAgY29uc3QgYWxsRGF0YSA9IFtoZWFkZXJDb2x1bW5zXS5jb25jYXQoc3RyaW5nRGF0YSk7XHJcblxyXG4gICAgbGV0IGRvY0RlZmluaXRpb246IGFueSA9IHtcclxuICAgICAgcGFnZU9yaWVudGF0aW9uOiAnbGFuZHNjYXBlJyxcclxuICAgICAgcGFnZVNpemU6ICdBNCcsXHJcbiAgICAgIGNvbnRlbnQ6IFt7XHJcbiAgICAgICAgc3R5bGU6ICd0YWJsZVN0eWxlJyxcclxuICAgICAgICB0YWJsZToge1xyXG4gICAgICAgICAgaGVhZGVyUm93czogMSxcclxuICAgICAgICAgIHdpZHRoczogaGVhZGVyV2lkdGhzLFxyXG4gICAgICAgICAgYm9keTogYWxsRGF0YVxyXG4gICAgICAgIH1cclxuICAgICAgfV0sXHJcbiAgICAgIHN0eWxlczoge1xyXG4gICAgICAgIHRhYmxlU3R5bGU6IHtcclxuICAgICAgICAgIHBhZGRpbmc6IFswLCAwLCAwLCAwXVxyXG4gICAgICAgIH0sXHJcbiAgICAgICAgdGFibGVIZWFkZXI6IHtcclxuICAgICAgICAgIGZvbnRTaXplOiA5LFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIGl0YWxpY3M6IGZhbHNlLFxyXG4gICAgICAgICAgY29sb3I6ICdibGFjaydcclxuICAgICAgICB9XHJcbiAgICAgIH0sXHJcbiAgICAgIGRlZmF1bHRTdHlsZToge1xyXG4gICAgICAgIGZvbnRTaXplOiA3XHJcbiAgICAgIH1cclxuICAgIH07XHJcblxyXG5cclxuXHJcbiAgICBkb2NEZWZpbml0aW9uLmhlYWRlciA9IHtcclxuICAgICAgdGV4dDogdGhpcy5sYWJlbCxcclxuICAgICAgc3R5bGU6ICdoZWFkZXJTdHlsZSdcclxuICAgIH07XHJcblxyXG4gICAgLy8vL2lmIChncmlkLm9wdGlvbnMuZXhwb3J0ZXJQZGZGb290ZXIpIHtcclxuICAgIGRvY0RlZmluaXRpb24uZm9vdGVyID0gZnVuY3Rpb24gKGN1cnJlbnRQYWdlLCBwYWdlQ291bnQpIHtcclxuICAgICAgcmV0dXJuIHtcclxuICAgICAgICB0ZXh0OiBjdXJyZW50UGFnZS50b1N0cmluZygpICsgJyBvZiAnICsgcGFnZUNvdW50LnRvU3RyaW5nKCksXHJcbiAgICAgICAgc3R5bGU6ICdmb290ZXJTdHlsZSdcclxuICAgICAgfTtcclxuICAgIH07XHJcbiAgICAvLy8vIH1cclxuXHJcbiAgICAvLy8vICBkb2NEZWZpbml0aW9uID0gKCkgPT4ge1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuZm9vdGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDAsIDAsIDBdXHJcbiAgICB9O1xyXG4gICAgZG9jRGVmaW5pdGlvbi5zdHlsZXMuaGVhZGVyU3R5bGUgPSB7XHJcbiAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgbWFyZ2luOiBbNDAsIDIwLCAwLCAwXVxyXG4gICAgfTtcclxuICAgIC8vLy8gcmV0dXJuIGRvY0RlZmluaXRpb247XHJcbiAgICAvLy8vIH07XHJcbiAgICByZXR1cm4gZG9jRGVmaW5pdGlvbjtcclxuXHJcbiAgfVxyXG5cclxuXHJcbiAgY2FsY3VsYXRlUGRmSGVhZGVyV2lkdGhzID0gKGV4cG9ydEhlYWRlcnMpID0+IHtcclxuICAgIGxldCBiYXNlR3JpZFdpZHRoID0gMDtcclxuICAgIGV4cG9ydEhlYWRlcnMuZm9yRWFjaCgodmFsdWUpID0+IHtcclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnbnVtYmVyJykge1xyXG4gICAgICAgIGJhc2VHcmlkV2lkdGggKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGxldCBleHRyYUNvbHVtbnMgPSAwO1xyXG4gICAgZXhwb3J0SGVhZGVycy5mb3JFYWNoKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodmFsdWUud2lkdGggPT09ICcqJykge1xyXG4gICAgICAgIGV4dHJhQ29sdW1ucyArPSAxMDA7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHR5cGVvZiAodmFsdWUud2lkdGgpID09PSAnc3RyaW5nJyAmJiB2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pKSB7XHJcbiAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgICAgIGNvbnN0IHBlcmNlbnQgPSBwYXJzZUludCh2YWx1ZS53aWR0aC5tYXRjaCgvKFxcZCkqJS8pWzBdKTtcclxuXHJcbiAgICAgICAgdmFsdWUud2lkdGggPSBiYXNlR3JpZFdpZHRoICogcGVyY2VudCAvIDEwMDtcclxuICAgICAgICBleHRyYUNvbHVtbnMgKz0gdmFsdWUud2lkdGg7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGNvbnN0IGdyaWRXaWR0aCA9IGJhc2VHcmlkV2lkdGggKyBleHRyYUNvbHVtbnM7XHJcblxyXG4gICAgcmV0dXJuIGV4cG9ydEhlYWRlcnMubWFwKChoZWFkZXIpID0+IHtcclxuICAgICAgcmV0dXJuIGhlYWRlci53aWR0aCA9PT0gJyonID8gaGVhZGVyLndpZHRoIDogaGVhZGVyLndpZHRoICpcclxuICAgICAgICA2NzUgLyBncmlkV2lkdGg7XHJcbiAgICB9KTtcclxuXHJcbiAgfVxyXG5cclxuICBleHBvcnRlckZpZWxkQ2FsbGJhY2sgPSAocm93LCBjb2wsIHZhbHVlKSA9PiB7XHJcbiAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbFxyXG4gICAgICAmJiBjb2wuZXhwb3J0VG9Db2wgIT09ICcnKSB7XHJcbiAgICAgIGxldCB2YWwgPSAnJztcclxuXHJcbiAgICAgIGNvbC5leHBvcnRUb0NvbC5mb3JFYWNoKChpdGVtKSA9PiB7XHJcbiAgICAgICAgdmFsICs9IHJvd1tpdGVtLmNvbF0gPyByb3dbaXRlbS5jb2xdICsgJyAnIDogJyc7XHJcbiAgICAgIH0pO1xyXG4gICAgICB2YWx1ZSA9IHZhbC50cmltKCk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBmb3JtYXRGaWVsZEFzUGRmU3RyaW5nID0gKGZpZWxkKSA9PiB7XHJcbiAgICBsZXQgcmV0dXJuVmFsO1xyXG4gICAgaWYgKGZpZWxkLnZhbHVlID09IG51bGwpIHsgLy8gd2Ugd2FudCB0byBjYXRjaCBhbnl0aGluZyBudWxsLWlzaCwgaGVuY2UganVzdCA9PSBub3QgPT09XHJcbiAgICAgIHJldHVyblZhbCA9ICcnO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ251bWJlcicpIHtcclxuICAgICAgcmV0dXJuVmFsID0gZmllbGQudmFsdWUudG9TdHJpbmcoKTtcclxuICAgIH0gZWxzZSBpZiAodHlwZW9mIChmaWVsZC52YWx1ZSkgPT09ICdib29sZWFuJykge1xyXG4gICAgICByZXR1cm5WYWwgPSAoZmllbGQudmFsdWUgPyAnVFJVRScgOiAnRkFMU0UnKTtcclxuICAgIH0gZWxzZSBpZiAodHlwZW9mIChmaWVsZC52YWx1ZSkgPT09ICdzdHJpbmcnKSB7XHJcbiAgICAgIHJldHVyblZhbCA9IGZpZWxkLnZhbHVlLnJlcGxhY2UoL1wiL2csICdcIlwiJyk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm5WYWwgPSBKU09OLnN0cmluZ2lmeShmaWVsZC52YWx1ZSkucmVwbGFjZSgvXlwiLywgJycpLnJlcGxhY2UoL1wiJC8sICcnKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAoZmllbGQuYWxpZ25tZW50ICYmIHR5cGVvZiAoZmllbGQuYWxpZ25tZW50KSA9PT0gJ3N0cmluZycpIHtcclxuICAgICAgcmV0dXJuVmFsID0geyB0ZXh0OiByZXR1cm5WYWwsIGFsaWdubWVudDogZmllbGQuYWxpZ25tZW50IH07XHJcbiAgICB9XHJcblxyXG4gICAgcmV0dXJuIHJldHVyblZhbDtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsID0gKHJlcXVlc3Q6IElSZXF1ZXN0LCBmaWx0ZXJRdWVyeTogSHR0cFBhcmFtcyk6IGFueSA9PiB7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0Q2FsbChyZXF1ZXN0LCBmaWx0ZXJRdWVyeSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdyaWRSZXF1ZXN0Q2FsbCA9IChncmlkUmVxdWVzdDogSVJlcXVlc3QsIGZpbHRlclF1ZXJ5OiBIdHRwUGFyYW1zKSA9PiB7XHJcbiAgICB0aGlzLndhdGNoZXJTdWJzY3JpcHRpb24gPSB0aGlzLmdyaWRTZXJ2aWNlLmdldERhdGEoZ3JpZFJlcXVlc3QsIGZpbHRlclF1ZXJ5KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdO1xyXG4gICAgICAvLy90aGlzLmdyaWRJZCA9IHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXNbJ2dyaWRJZCddO1xyXG4gICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMudG90YWxDb3VudCA9IHJlc3BvbnNlLnRvdGFsO1xyXG4gICAgICBpZiAocmVzcG9uc2UuX2xpbmtzICE9PSBudWxsICYmIHJlc3BvbnNlLl9saW5rcy5zZWxmICE9PSBudWxsICYmXHJcbiAgICAgICAgcmVzcG9uc2UuX2xpbmtzLnNlbGYuX251bSAhPT0gdW5kZWZpbmVkICYmIHJlc3BvbnNlLl9saW5rcy5zZWxmLl9udW0gIT09IG51bGwpIHtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMucGFnZVNpemUgPSByZXNwb25zZS5fbGlua3Muc2VsZi5fbnVtO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLmNvdW50O1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMubGlua3MgPSByZXNwb25zZS5fbGlua3M7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldFJvd0RhdGEodGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhKTtcclxuICAgICAgLy8vIHRoaXMuYWRkaXRpb25hbFBhcmFtcyA9IHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXM7XHJcbiAgICAgIC8vL3RoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRBZGRpdG9uYWxQYXJhbXModGhpcy5ncmlkSWQsIHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXMpO1xyXG4gICAgICB0aGlzLmNoYW5nZURldGVjb3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICAgIGlmICh0aGlzLmdyaWRBcGkuYXBpICYmIHRoaXMuZ3JpZEFwaS5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCkge1xyXG4gICAgICAgIHRoaXMuZ3JpZEFwaS5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCgpO1xyXG4gICAgICB9XHJcbiAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgIHRoaXMuZ3JpZEFwaS5hcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICAgIH0sIDUwMCk7XHJcbiAgICAgIHRoaXMud2F0Y2hlclN1YnNjcmlwdGlvbi51bnN1YnNjcmliZSgpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIG5leHRSZWNvcmQgPSAocGFnZVJlcXVlc3Q6IElSZXF1ZXN0LCBwYWdlTnVtYmVyOiBudW1iZXIpID0+IHtcclxuICAgIGxldCBwYXJtc1F1ZXJ5UmVxID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIGNvbnN0IGluaXRpYWxRdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG5cclxuICAgIGluaXRpYWxRdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgIGlmIChrZXkuaW5kZXhPZignX3NvcnQnKSA8IDApIHtcclxuICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5hcHBlbmQoa2V5LCB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5nZXQoa2V5KSk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGlmICh0aGlzLnNlYXJjaENyaXRlcmlhLmxlbmd0aCA+IDApIHtcclxuICAgICAgdGhpcy5zZWFyY2hDcml0ZXJpYS5mb3JFYWNoKGZpbHRlciA9PiB7XHJcbiAgICAgICAgaWYgKHBhcm1zUXVlcnlSZXEuaGFzKGZpbHRlci5maWVsZCkpIHtcclxuICAgICAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLmRlbGV0ZShmaWx0ZXIuZmllbGQpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBwYXJtc1F1ZXJ5UmVxID0gcGFybXNRdWVyeVJlcS5zZXQoZmlsdGVyLmZpZWxkLCBmaWx0ZXIudmFsdWUpO1xyXG4gICAgICB9KTtcclxuICAgIH1cclxuXHJcbiAgICBjb25zdCBzb3J0aW5NYW5hZ2VyID0gdGhpcy5ncmlkQXBpLmdldFNvcnRNb2RlbCgpO1xyXG4gICAgaWYgKHNvcnRpbk1hbmFnZXIgIT09IG51bGwgJiYgc29ydGluTWFuYWdlci5sZW5ndGggPiAwKSB7XHJcbiAgICAgIGlmIChwYXJtc1F1ZXJ5UmVxLmhhcygnX3NvcnQnKSkge1xyXG4gICAgICAgIHBhcm1zUXVlcnlSZXEuZGVsZXRlKCdfc29ydCcpO1xyXG4gICAgICB9XHJcbiAgICAgIHBhcm1zUXVlcnlSZXEgPSBwYXJtc1F1ZXJ5UmVxLmFwcGVuZCgnX3NvcnQnLCAoc29ydGluTWFuYWdlclswXS5zb3J0ID09PSAnZGVzYycgPyAnLScgOiAnJykgKyBzb3J0aW5NYW5hZ2VyWzBdLmNvbElkKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAocGFybXNRdWVyeVJlcS5oYXMoJ3N0YXJ0JykpIHtcclxuICAgICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuZGVsZXRlKCdzdGFydCcpO1xyXG4gICAgfVxyXG4gICAgcGFybXNRdWVyeVJlcSA9IHBhcm1zUXVlcnlSZXEuc2V0KCdzdGFydCcsIChwYWdlTnVtYmVyIC0gMSkudG9TdHJpbmcoKSk7XHJcblxyXG4gICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwocGFnZVJlcXVlc3QsIHBhcm1zUXVlcnlSZXEpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBjYWxjU3R5bGUgPSAoZGlzcGxheVBhbmVsVjogYm9vbGVhbiA9IHRydWUpID0+IHtcclxuICAgIGlmICh0aGlzLndpZHRoID09PSAwKSB7XHJcbiAgICAgIHRoaXMud2lkdGggPSB0aGlzLmZpZWxkLm5hdGl2ZUVsZW1lbnQuY2xpZW50V2lkdGg7XHJcbiAgICB9XHJcbiAgICBjb25zdCB3aWR0aExlZnQgPSB0aGlzLndpZHRoIC0gdGhpcy5wYWdpbmF0b3JXaWR0aDtcclxuICAgIGlmICh3aWR0aExlZnQgPCA0MDApIHtcclxuICAgICAgaWYgKCFkaXNwbGF5UGFuZWxWKSB7XHJcbiAgICAgICAgdGhpcy5zZWFyY2hCb3hXaWR0aCA9IHRoaXMud2lkdGggLSAxMDA7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5zZWFyY2hCb3hXaWR0aCA9IDM1MDtcclxuICAgICAgfVxyXG4gICAgICB0aGlzLmRpc3BsYXlQYW5lbCA9IGRpc3BsYXlQYW5lbFY7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnNlYXJjaEJveFdpZHRoID0gd2lkdGhMZWZ0IC0gNDA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBncmlkRXZlbnRDYWxsID0gKGNvbERlZjogYW55LCBkYXRhOiBhbnksIGV2ZW50VHlwZTogYW55KSA9PiB7XHJcbiAgICBjb25zdCBhcmcgPSB7XHJcbiAgICAgIGNlbGw6IGNvbERlZixcclxuICAgICAgZGF0YSxcclxuICAgICAgZXZlbnR0eXBlOiBFdmVudFR5cGUuQ0xJQ0tcclxuICAgIH07XHJcbiAgICB0aGlzLmdyaWRFdmVudC5lbWl0KGFyZyk7XHJcbiAgfVxyXG59XHJcblxyXG5mdW5jdGlvbiBTaW1wbGVDZWxsUmVuZGVyZXIocGFyYW1zKSB7XHJcbiAgY29uc3QgZURpdiA9IGRvY3VtZW50LmNyZWF0ZUVsZW1lbnQoJ2RpdicpO1xyXG4gIGVEaXYuaW5uZXJIVE1MID0gJzxzcGFuIGNsYXNzPVwibXktY3NzLWNsYXNzXCI+PGI+PGEgY2xhc3M9XCJidG4tc2ltcGxlXCI+JyArIHBhcmFtcy5kYXRhW3BhcmFtcy5jb2xEZWYuZmllbGRdICsgJzwvYSA+PC9iPjwvc3Bhbj4nO1xyXG4gIGNvbnN0IGVCdXR0b24gPSBlRGl2LnF1ZXJ5U2VsZWN0b3JBbGwoJy5idG4tc2ltcGxlJylbMF07XHJcblxyXG4gIGVCdXR0b24uYWRkRXZlbnRMaXN0ZW5lcignY2xpY2snLCAoKSA9PiB7XHJcbiAgICBwYXJhbXMuY29udGV4dC5jb21wb25lbnRQYXJlbnQuZ3JpZEV2ZW50Q2FsbChwYXJhbXMuY29sRGVmLCBwYXJhbXMuZGF0YSwgJ2NsaWNrJyk7XHJcbiAgfSk7XHJcblxyXG4gIHJldHVybiBlRGl2O1xyXG59XHJcblxyXG5cclxuXHJcbmZ1bmN0aW9uIGJ1aWxkQ29sdW1uU3RhdGUob3JpZ2luYWxDb2x1bW5TdGF0ZSwgY29sdW1uU3RhdGUsIHNvcnRTdGF0ZSkge1xyXG4gIGxldCBjb2xEZWYgPSBJbW11dGFibGUuTGlzdChbXSk7XHJcbiAgZm9yIChsZXQgaSA9IDA7IGkgPCBjb2x1bW5TdGF0ZS5sZW5ndGg7IGkrKykge1xyXG4gICAgY29uc3QgY29sdW1uID0gb3JpZ2luYWxDb2x1bW5TdGF0ZS5maWx0ZXIoeCA9PiB4LmZpZWxkID09PSBjb2x1bW5TdGF0ZVtpXS5jb2xJZClbMF07XHJcbiAgICBpZiAoY29sdW1uKSB7XHJcbiAgICAgIGNvbERlZiA9IGNvbERlZi5wdXNoKHtcclxuICAgICAgICBjb2xJZDogY29sdW1uU3RhdGVbaV0uY29sSWQsXHJcbiAgICAgICAgaGVhZGVyTmFtZTogY29sdW1uLmhlYWRlck5hbWUgPyBjb2x1bW4uaGVhZGVyTmFtZS5yZXBsYWNlKCc6JywgJycpIDogJycsXHJcbiAgICAgICAgZmllbGQ6IGNvbHVtblN0YXRlW2ldLmNvbElkLFxyXG4gICAgICAgIG1pbldpZHRoOiBjb2x1bW4ubWluV2lkdGgsXHJcbiAgICAgICAgd2lkdGg6IGNvbHVtblN0YXRlW2ldLndpZHRoLFxyXG4gICAgICAgIGZpbHRlcjogY29sdW1uLmZpbHRlcixcclxuICAgICAgICBoaWRlOiBjb2x1bW5TdGF0ZVtpXS5oaWRlLFxyXG4gICAgICAgIGNlbGxSZW5kZXJlcjogY29sdW1uLmNlbGxSZW5kZXJlcixcclxuICAgICAgICBmaWx0ZXJQYXJhbXM6IGNvbHVtbi5maWx0ZXJQYXJhbXMsXHJcbiAgICAgICAgc3VwcHJlc3NGaWx0ZXI6IGNvbHVtbi5zdXBwcmVzc0ZpbHRlcixcclxuICAgICAgICBzb3J0YWJsZTogY29sdW1uLnNvcnRhYmxlLFxyXG4gICAgICAgIGF1dG9IZWlnaHQ6IGNvbHVtbi5hdXRvSGVpZ2h0LFxyXG4gICAgICAgIGNlbGxDbGFzczogY29sdW1uLmNlbGxDbGFzcyxcclxuICAgICAgICBkcmFnZ2FibGU6IGNvbHVtbi5kcmFnZ2FibGUsXHJcbiAgICAgICAgcmVzaXplYWJsZTogY29sdW1uLnJlc2l6ZWFibGUsXHJcbiAgICAgICAgcGlubmVkOiBjb2x1bW5TdGF0ZVtpXS5waW5uZWRcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZXR1cm4gY29sRGVmO1xyXG59XHJcblxyXG5mdW5jdGlvbiBleHBvcnRUb0NvbHVtbihwYXJhbXMpIHtcclxuICBpZiAocGFyYW1zLmNvbHVtbi5jb2xEZWYuZXhwb3J0VG9Db2wpIHtcclxuICAgIGxldCB2YWwgPSAnJztcclxuICAgIHBhcmFtcy5jb2x1bW4uY29sRGVmLmV4cG9ydFRvQ29sLmZvckVhY2goKGNvbHVtbikgPT4ge1xyXG4gICAgICB2YWwgKz0gcGFyYW1zLm5vZGUuZGF0YVtjb2x1bW4ubmFtZV0gPyBwYXJhbXMubm9kZS5kYXRhW2NvbHVtbi5uYW1lXSA6ICcnO1xyXG4gICAgfSk7XHJcbiAgICByZXR1cm4gdmFsO1xyXG4gIH0gZWxzZSB7XHJcbiAgICByZXR1cm4gcGFyYW1zLnZhbHVlO1xyXG4gIH1cclxufVxyXG5cclxuZnVuY3Rpb24gaXNGaXJzdENvbHVtbihwYXJhbXMpIHtcclxuICBjb25zdCBkaXNwbGF5ZWRDb2x1bW5zID0gcGFyYW1zLmNvbHVtbkFwaS5nZXRBbGxEaXNwbGF5ZWRDb2x1bW5zKCk7XHJcbiAgY29uc3QgdGhpc0lzRmlyc3RDb2x1bW4gPSBkaXNwbGF5ZWRDb2x1bW5zWzBdID09PSBwYXJhbXMuY29sdW1uO1xyXG4gIHJldHVybiB0aGlzSXNGaXJzdENvbHVtbjtcclxufVxyXG5cclxuZnVuY3Rpb24gcmVtb3ZlVVJMUGFyYW1ldGVyKHVybCwgcGFyYW1ldGVyKSB7XHJcbiAgLy9wcmVmZXIgdG8gdXNlIGwuc2VhcmNoIGlmIHlvdSBoYXZlIGEgbG9jYXRpb24vbGluayBvYmplY3RcclxuICB2YXIgdXJscGFydHMgPSB1cmwuc3BsaXQoJz8nKTtcclxuICBpZiAodXJscGFydHMubGVuZ3RoID49IDIpIHtcclxuXHJcbiAgICB2YXIgcHJlZml4ID0gZW5jb2RlVVJJQ29tcG9uZW50KHBhcmFtZXRlcikgKyAnPSc7XHJcbiAgICB2YXIgcGFycyA9IHVybHBhcnRzWzFdLnNwbGl0KC9bJjtdL2cpO1xyXG5cclxuICAgIC8vcmV2ZXJzZSBpdGVyYXRpb24gYXMgbWF5IGJlIGRlc3RydWN0aXZlXHJcbiAgICBmb3IgKHZhciBpID0gcGFycy5sZW5ndGg7IGktLSA+IDA7KSB7XHJcbiAgICAgIC8vaWRpb20gZm9yIHN0cmluZy5zdGFydHNXaXRoXHJcbiAgICAgIGlmIChwYXJzW2ldLmxhc3RJbmRleE9mKHByZWZpeCwgMCkgIT09IC0xKSB7XHJcbiAgICAgICAgcGFycy5zcGxpY2UoaSwgMSk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICB1cmwgPSB1cmxwYXJ0c1swXSArICc/JyArIHBhcnMuam9pbignJicpO1xyXG4gICAgcmV0dXJuIHVybDtcclxuICB9IGVsc2Uge1xyXG4gICAgcmV0dXJuIHVybDtcclxuICB9XHJcbn1cclxuIl19