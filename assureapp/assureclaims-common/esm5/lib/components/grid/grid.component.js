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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZ3JpZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvZ3JpZC9ncmlkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFDL0QsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDRCQUE0QixDQUFDO0FBQzNELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxjQUFjLENBQUM7QUFDNUMsT0FBTyxFQUNMLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFDOUMsdUJBQXVCLEVBQUUsaUJBQWlCLEVBQzFDLFNBQVMsRUFBRSxVQUFVLEVBQ3RCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sS0FBSyxTQUFTLE1BQU0sV0FBVyxDQUFDO0FBRXZDLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxZQUFZLENBQUM7QUFDcEMsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGtDQUFrQyxDQUFDO0FBQy9ELE9BQU8sRUFDVSxTQUFTLEVBQ2IsZ0JBQWdCLEVBQzVCLE1BQU0sOEJBQThCLENBQUM7QUFDdEMsT0FBTyxFQUFZLE9BQU8sRUFBZ0MsTUFBTSwwQ0FBMEMsQ0FBQztBQUMzRyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxtQ0FBbUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFFbkQsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBRWxELE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUNuRSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxNQUFNLG9CQUFvQixDQUFDO0FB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QU8sQ0FBQztRQUVyQyx5Q0FBeUM7UUFDekMsS0FBSyxJQUFJLENBQUMsR0FBRyxJQUFJLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxHQUFHLENBQUMsR0FBRztZQUNsQyw2QkFBNkI7WUFDN0IsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsV0FBVyxDQUFDLE1BQU0sRUFBRSxDQUFDLENBQUMsS0FBSyxDQUFDLENBQUMsRUFBRTtnQkFDekMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLENBQUM7YUFDbkI7U0FDRjtRQUVELEdBQUcsR0FBRyxRQUFRLENBQUMsQ0FBQyxDQUFDLEdBQUcsR0FBRyxHQUFHLElBQUksQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFDLENBQUM7UUFDekMsT0FBTyxHQUFHLENBQUM7S0FDWjtTQUFNO1FBQ0wsT0FBTyxHQUFHLENBQUM7S0FDWjtBQUNILENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTZWFyY2hDb21wb25lbnQgfSBmcm9tICcuLy4uL3NlYXJjaC9zZWFyY2guY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IFJlc2l6ZVNlcnZpY2UgfSBmcm9tICcuLy4uL3NpemUtZGV0ZWN0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IFBhZ2luZ0FjdGlvbiB9IGZyb20gJy4vZ3JpZGFjdGlvbic7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlcixcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSwgQ2hhbmdlRGV0ZWN0b3JSZWYsIE9uQ2hhbmdlcywgRG9DaGVjayxcclxuICBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYsIEFmdGVyVmlld0luaXQsIE9uRGVzdHJveVxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgKiBhcyBJbW11dGFibGUgZnJvbSAnaW1tdXRhYmxlJztcclxuaW1wb3J0IHsgU3Vic2NyaXB0aW9uIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IHNhdmVBcyB9IGZyb20gJ2ZpbGUtc2F2ZXInO1xyXG5pbXBvcnQgeyBHcmlkU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2dyaWQvZ3JpZC5zZXJ2aWNlJztcclxuaW1wb3J0IHtcclxuICBJRXZlbnRSZXF1ZXN0LCBFdmVudFR5cGUsIElFdmVudFJlc3BvbnNlLFxyXG4gIElSZXNvdXJjZSwgUm93U2VsZWN0aW9uVHlwZVxyXG59IGZyb20gJy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCwgSVJlc3BvbnNlLCBJQWRkaXRpb25hbFBhcmFtcyB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDZWxscmVuZGVyQ29tcG9uZW50IH0gZnJvbSAnLi9jZWxscmVuZGVyL2NlbGxyZW5kZXIuY29tcG9uZW50JztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEdyaWRPcHRpb25zLCBDb2xEZWYsIE1vZHVsZSB9IGZyb20gJ2FnLWdyaWQtY29tbXVuaXR5JztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgSUZpbHRlciB9IGZyb20gJy4uL3NlYXJjaC9zZWFyY2guY29tcG9uZW50JztcclxuaW1wb3J0IHsgRUFjdGlvbiB9IGZyb20gJy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBncmlkYWN0aW9uLCBBY3Rpb24gfSBmcm9tICcuLi9ncmlkL2dyaWRhY3Rpb24nO1xyXG5pbXBvcnQgcGRmTWFrZSBmcm9tICdwZGZtYWtlL2J1aWxkL3BkZm1ha2UnO1xyXG5pbXBvcnQgcGRmRm9udHMgZnJvbSAncGRmbWFrZS9idWlsZC92ZnNfZm9udHMnO1xyXG5wZGZNYWtlLnZmcyA9IHBkZkZvbnRzLnBkZk1ha2UudmZzO1xyXG5pbXBvcnQgKiBhcyBYTFNYIGZyb20gJ3hsc3gnO1xyXG5pbXBvcnQgeyBCYXNlQ29tcG9uZW50IH0gZnJvbSAnLi4vYmFzZWNvbXBvbmVudCc7XHJcbmltcG9ydCB7IGRlbGF5LCBmaWx0ZXIgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tZ3JpZCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2dyaWQuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2dyaWQuY29tcG9uZW50LnNjc3MnXSxcclxuICBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5Lk9uUHVzaFxyXG59KVxyXG5leHBvcnQgY2xhc3MgR3JpZENvbXBvbmVudCBleHRlbmRzIEJhc2VDb21wb25lbnQgaW1wbGVtZW50cyBBZnRlclZpZXdJbml0LCBPbkRlc3Ryb3kge1xyXG4gIEBWaWV3Q2hpbGQoJ2Fzc3VyZWdyaWQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZmllbGQ6IEVsZW1lbnRSZWY7XHJcbiAgQFZpZXdDaGlsZCgnc2VhcmNoY29tcCcsIHsgc3RhdGljOiBmYWxzZSB9KSBzZWFyY2hDb21wOiBTZWFyY2hDb21wb25lbnQ7XHJcblxyXG4gIGdyaWRBcGk7XHJcbiAgZ3JpZENvbHVtbkFwaTtcclxuICBwYWdlID0gMTtcclxuICBmcmFtZXdvcmtDb21wb25lbnRzID0geyBjZWxsUmVuZGVyZXI6IENlbGxyZW5kZXJDb21wb25lbnQgfTtcclxuICBjb21wb25lbnRzID0geyBzaW1wbGVDZWxsUmVuZGVyZXI6IFNpbXBsZUNlbGxSZW5kZXJlciB9O1xyXG4gIHNob3dtZW51ID0gZmFsc2U7XHJcbiAgdG9nZ2xlID0gSW1tdXRhYmxlLk1hcCh7fSk7XHJcbiAgZ3JpZE9wdGlvbnM6IEdyaWRPcHRpb25zO1xyXG4gIHByaXZhdGUgd2F0Y2hlclN1YnNjcmlwdGlvbjtcclxuICBncmlkRXZlbnRTdWJzY3JpcHRpb246IFN1YnNjcmlwdGlvbjtcclxuICBhZGRpdGlvbmFsUGFyYW1zOiBJQWRkaXRpb25hbFBhcmFtcyA9IHsgZ3JpZElkOiAnJywgdG90YWxDb3VudDogLTEsIHBhZ2VTaXplOiAwIH07XHJcbiAgY2hlY2tlZCA9IHRydWU7XHJcbiAgcGFnaW5hdGlvbkFjdGlvbnM6IEFycmF5PHN0cmluZz4gPSBbJ3ByZXYnLCAnbmV4dCcsICdmaXJzdCcsICdsYXN0J107XHJcbiAgdmlzaWJpbGl0eVNlbGVjdGVkID0gW107XHJcbiAgYWN0aW9uU2VsZWN0ZWQgPSAnJztcclxuICBjb2x1bW5WaXNpYmlsdHlPcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH1bXTtcclxuICBncmlkQWN0aW9uT3B0aW9ucyA9IGdyaWRhY3Rpb247XHJcbiAgZ3JpZENvbHVtbk1vZGFsT3BlbiA9IGZhbHNlO1xyXG4gIGdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuID0gZmFsc2U7XHJcbiAgZ3JpZEFjdGlvbiA9IEFjdGlvbjtcclxuICBwZGZNYWtlID0gcGRmTWFrZTtcclxuICByZXNvdXJjZTogSVJlc291cmNlO1xyXG4gIHNlYXJjaEJveFdpZHRoID0gMDtcclxuICBwYWdpbmF0b3JXaWR0aCA9IDM1MDtcclxuICBkZWZhdWx0Q29sRGVmO1xyXG4gIGRpc3BsYXlQYW5lbCA9IHRydWU7XHJcbiAgbGlua3M6IGFueTtcclxuICBmaWx0ZXJRdWVyeTogSHR0cFBhcmFtcztcclxuICBoaWRlR3JpZFNlY3Rpb24gPSBmYWxzZTtcclxuICBwYWdpbmdBY3Rpb24gPSBQYWdpbmdBY3Rpb247XHJcbiAgc2VhcmNoQ3JpdGVyaWE6IEFycmF5PElGaWx0ZXI+ID0gbmV3IEFycmF5PElGaWx0ZXI+KCk7XHJcbiAgZ2xvYmFsUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1pbnB1dC1yZW5hbWVcclxuICBASW5wdXQoJ2dyaWRpZCcpIGdyaWRJZDogc3RyaW5nO1xyXG4gIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8taW5wdXQtcmVuYW1lXHJcbiAgQElucHV0KCdncmlkcmVxdWVzdCcpIGdyaWRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3Jlc291cmNlJykgcmVzcG91cmNlQVBJOiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2dyaWRzdGF0ZXJlcXVlc3QnKSBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ3BhZ2luZycpIGFsbG93UGFnaW5nID0gZmFsc2U7XHJcbiAgQElucHV0KCdzZXJ2ZXJzaWRlZmlsdGVyJykgYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyID0gZmFsc2U7XHJcbiAgQElucHV0KCdjbGllbnRzaWRlZmlsdGVyJykgYWxsb3dDbGVpbnRTaWRlRmlsdGVyID0gZmFsc2U7XHJcbiAgQElucHV0KCdzZXJ2ZXJzaWRlc29ydCcpIGFsbG93U2VydmVyU2lkZVNvcnQgPSBmYWxzZTtcclxuICBASW5wdXQoJ2NsaWVudHNpZGVzb3J0JykgYWxsb3dDbGllbnRTaWRlU29ydCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnYWxsb3dyb3dzZWxlY3Rpb24nKSBhbGxvd1Jvd1NlbGVjdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgncm93c2VsZWN0aW9uJykgcm93U2VsZWN0aW9uID0gUm93U2VsZWN0aW9uVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCd3aWR0aCcpIHdpZHRoID0gMDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWwgPSAnJztcclxuICBASW5wdXQoJ3NoYXJlZHBhcmFtZXRlcicpIHNoYXJlZFBhcmFtZXRlciA9ICcnO1xyXG4gIEBJbnB1dCgpIG5vZGUgPSAnJztcclxuICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLW91dHB1dC1yZW5hbWVcclxuICBAT3V0cHV0KCdncmlkRXZlbnQnKSBncmlkRXZlbnQ6IEV2ZW50RW1pdHRlcjxJRXZlbnRSZXNwb25zZT4gPSBuZXcgRXZlbnRFbWl0dGVyPElFdmVudFJlc3BvbnNlPigpO1xyXG4gIGlucHV0VmFsdWUgPSAnJztcclxuXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGdyaWRTZXJ2aWNlOiBHcmlkU2VydmljZSxcclxuICAgIHByaXZhdGUgY29tbW9uU2VydmljZUV2ZW50OiBIZWxwZXIsXHJcbiAgICBwcml2YXRlIHJlc2l6ZVNlcnZpY2U6IFJlc2l6ZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgY2hhbmdlRGV0ZWNvclJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHtcclxuICAgIHN1cGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgdGhpcy5yZXNpemVTZXJ2aWNlLm9uUmVzaXplJFxyXG4gICAgICAucGlwZShkZWxheSgwKSlcclxuICAgICAgLnN1YnNjcmliZSh4ID0+IHtcclxuICAgICAgICBpZiAoeCA+IDIpIHtcclxuICAgICAgICAgIHRoaXMuaGlkZUdyaWRTZWN0aW9uID0gZmFsc2U7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuaGlkZUdyaWRTZWN0aW9uID0gdHJ1ZTtcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucyA9IHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmxvYWRHcmlkT3B0aW9ucyh0aGlzKTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0U3RhdGUodGhpcy5ncmlkU3RhdGVSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyA9IEpTT04ucGFyc2UocmVzcG9uc2UpLmNvbHVtbnM7XHJcbiAgICAgIHRoaXMuY29sdW1uVmlzaWJpbHR5T3B0aW9ucyA9XHJcbiAgICAgICAgdGhpcy5wcm9jZXNzQ29sdW1uVmlzaWJpbHR5U3RhdGUodGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzKTtcclxuICAgICAgaWYgKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YS5sZW5ndGggPiAwKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Q29sdW1uRGVmcyh0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuXHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLmdldFJlc291cmNlKHRoaXMucmVzcG91cmNlQVBJKS5zdWJzY3JpYmUoKHJlc291cmNlOiBJUmVzb3VyY2UpID0+IHtcclxuICAgICAgdGhpcy5yZXNvdXJjZSA9IHJlc291cmNlO1xyXG4gICAgfSk7XHJcblxyXG4gICAgaWYgKHRoaXMuYWxsb3dSb3dTZWxlY3Rpb24pIHtcclxuICAgICAgdGhpcy5kZWZhdWx0Q29sRGVmID0ge1xyXG4gICAgICAgIGhlYWRlckNoZWNrYm94U2VsZWN0aW9uOiBpc0ZpcnN0Q29sdW1uLFxyXG4gICAgICAgIGNoZWNrYm94U2VsZWN0aW9uOiBpc0ZpcnN0Q29sdW1uLFxyXG4gICAgICB9O1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuZ3JpZEV2ZW50U3Vic2NyaXB0aW9uID0gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZEV2ZW50XHJcbiAgICAgIC5zdWJzY3JpYmUoKGdyaWRSZXF1ZXN0RXZlbnQ6IElFdmVudFJlcXVlc3QpID0+IHtcclxuICAgICAgICBzd2l0Y2ggKGdyaWRSZXF1ZXN0RXZlbnQuZXZlbnR0eXBlKSB7XHJcbiAgICAgICAgICBjYXNlIEV2ZW50VHlwZS5SRUxPQUQ6XHJcbiAgICAgICAgICAgIHRoaXMuZ3JpZFJlcXVlc3RDYWxsKGdyaWRSZXF1ZXN0RXZlbnQuZ3JpZENvbmZpZ3VyYXRpb24sIGdyaWRSZXF1ZXN0RXZlbnQuZ3JpZENvbmZpZ3VyYXRpb24ucGFyYW1zKTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLmZpbHRlclF1ZXJ5ID0gbnVsbDtcclxuICAgIHRoaXMuZ3JpZFJlcXVlc3QgPSBudWxsO1xyXG4gIH1cclxuICBvblNjcm9sbCgpIHtcclxuICAgIGNvbnNvbGUubG9nKCdzY3JvbGxlZCEhJyk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmNhbGNTdHlsZSgpO1xyXG4gICAgY29uc29sZS5sb2codGhpcy5maWVsZCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcygpOiB2b2lkIHtcclxuICAgIC8vdGhpcy5ncmlkaWQgPSAnJztcclxuICB9XHJcbiAgc2VhcmNoQ2hhbmdlID0gKGFjdGlvbikgPT4ge1xyXG4gICAgc3dpdGNoIChhY3Rpb24pIHtcclxuICAgICAgY2FzZSBFQWN0aW9uLkZPQ1VTOlxyXG4gICAgICAgIHRoaXMuY2FsY1N0eWxlKGZhbHNlKTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9wZW5QYW5lbCA9ICgpID0+IHtcclxuICAgIHRoaXMuY2FsY1N0eWxlKHRydWUpO1xyXG4gIH1cclxuXHJcbiAgb25HcmlkUmVhZHkocGFyYW1zKSB7XHJcbiAgICB0aGlzLmdyaWRBcGkgPSBwYXJhbXMuYXBpO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpID0gcGFyYW1zLmNvbHVtbkFwaTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2UuZ2V0RGF0YSh0aGlzLmdyaWRSZXF1ZXN0LCB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3dzID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgICB0aGlzLmdyaWRPcHRpb25zLmFwaS5zZXRDb2x1bW5EZWZzKHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcyk7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdO1xyXG4gICAgICAvLy8vIHRoaXMuZ3JpZElkID0gKHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXMgJiYgcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtc1snZ3JpZElkJ10pID8gcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtc1snZ3JpZElkJ10gOiB0aGlzLmdyaWRJZDtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0Um93RGF0YSh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGEpO1xyXG4gICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMudG90YWxDb3VudCA9IHJlc3BvbnNlLnRvdGFsO1xyXG4gICAgICBpZiAocmVzcG9uc2UuX2xpbmtzICE9PSBudWxsICYmIHJlc3BvbnNlLl9saW5rcy5zZWxmICE9PSBudWxsICYmXHJcbiAgICAgICAgcmVzcG9uc2UuX2xpbmtzLnNlbGYuX251bSAhPT0gdW5kZWZpbmVkICYmIHJlc3BvbnNlLl9saW5rcy5zZWxmLl9udW0gIT09IG51bGwpIHtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMucGFnZVNpemUgPSByZXNwb25zZS5fbGlua3Muc2VsZi5fbnVtO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLmNvdW50O1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMubGlua3MgPSByZXNwb25zZS5fbGlua3M7XHJcbiAgICAgIC8vLy8gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZEFkZGl0b25hbFBhcmFtcyh0aGlzLmdyaWRJZCwgcmVzcG9uc2UuYWRkaXRpb25hbFBhcmFtcyk7XHJcbiAgICAgIHRoaXMuY2hhbmdlRGV0ZWNvclJlZi5tYXJrRm9yQ2hlY2soKTtcclxuICAgICAgaWYgKHRoaXMuc2hhcmVkUGFyYW1ldGVyICYmIHJlc3BvbnNlW3RoaXMuc2hhcmVkUGFyYW1ldGVyXSkge1xyXG4gICAgICAgIHRoaXMubGFiZWwgPSAocmVzcG9uc2VbdGhpcy5zaGFyZWRQYXJhbWV0ZXJdLmxhYmVsKSA/XHJcbiAgICAgICAgICByZXNwb25zZVt0aGlzLnNoYXJlZFBhcmFtZXRlcl0ubGFiZWwgOiB0aGlzLmxhYmVsO1xyXG4gICAgICB9XHJcbiAgICAgIGlmIChwYXJhbXMuYXBpICYmIHBhcmFtcy5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCkge1xyXG4gICAgICAgIHBhcmFtcy5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCgpO1xyXG4gICAgICB9XHJcbiAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgIHBhcmFtcy5hcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICAgIH0sIDUwMCk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG5cclxuICBjb2x1bW5TZWxlY3Rpb24oY29sdW1uOiBhbnkpIHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5WaXNpYmxlKGNvbHVtbi5maWVsZCwgY29sdW1uLmhpZGUpO1xyXG4gICAgY29sdW1uLmhpZGUgPSAhY29sdW1uLmhpZGU7XHJcbiAgfVxyXG5cclxuICBzYXZlU3RhdGUgPSAoKSA9PiB7XHJcbiAgICBjb25zdCBjb2x1bW5TdGF0ZSA9IHRoaXMuZ3JpZENvbHVtbkFwaS5nZXRDb2x1bW5TdGF0ZSgpO1xyXG4gICAgY29uc3Qgc29ydFN0YXRlID0gdGhpcy5ncmlkQXBpLmdldFNvcnRNb2RlbCgpO1xyXG4gICAgY29uc3Qgb3JpZ2luYWxDb2x1bW5TdGF0ZSA9IHRoaXMuZ3JpZE9wdGlvbnMuY29sdW1uRGVmcztcclxuXHJcbiAgICBsZXQgY29sRGVmID0gSW1tdXRhYmxlLkxpc3QoW10pO1xyXG4gICAgY29sRGVmID0gYnVpbGRDb2x1bW5TdGF0ZShvcmlnaW5hbENvbHVtblN0YXRlLCBjb2x1bW5TdGF0ZSwgc29ydFN0YXRlKTtcclxuICAgIHRoaXMuZ3JpZFNlcnZpY2Uuc2F2ZVN0YXRlKGNvbERlZi50b0FycmF5KCksIHRoaXMuZ3JpZElkKS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGNvbnNvbGUubG9nKHJlc3BvbnNlKTtcclxuICAgIH0pO1xyXG4gICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblN0YXRlKGNvbERlZik7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuID0gZmFsc2U7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW4gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIG9uRmlyc3REYXRhUmVuZGVyZWQocGFyYW1zKSB7XHJcbiAgICBpZiAocGFyYW1zLmFwaSAmJiBwYXJhbXMuYXBpLnNpemVDb2x1bW5zVG9GaXQpIHtcclxuICAgICAgcGFyYW1zLmFwaS5zaXplQ29sdW1uc1RvRml0KCk7XHJcbiAgICB9XHJcbiAgfVxyXG4gIG9uU2VsZWN0aW9uQ2hhbmdlZChldmVudCkge1xyXG4gICAgY29uc3Qgcm93ID0gZXZlbnQuYXBpLmdldFNlbGVjdGVkTm9kZXMoKTtcclxuICAgIHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRTZWxlY3RlZFJvdyhyb3cpO1xyXG4gICAgY29uc3QgYXJnID0ge1xyXG4gICAgICBldmVudHR5cGU6IEV2ZW50VHlwZS5TRUxFQ1RJT05cclxuICAgIH07XHJcbiAgICB0aGlzLmdyaWRFdmVudC5lbWl0KGFyZyk7XHJcbiAgfVxyXG5cclxuICByZXN0b3Jlc3RhdGUgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRTZXJ2aWNlLnJlc3RvcmVTdGF0ZSh0aGlzLmdyaWRJZCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICBjb25zdCBncmlkQ29udGV4dE1lbnUgPSBJbW11dGFibGUuTWFwKEpTT04ucGFyc2UocmVzcG9uc2UpKTtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5EZWZzID0gSlNPTi5wYXJzZShyZXNwb25zZSkuY29sdW1ucztcclxuICAgICAgdGhpcy5ncmlkQ29sdW1uQXBpLnNldENvbHVtblN0YXRlKEpTT04ucGFyc2UocmVzcG9uc2UpLmNvbHVtbnMpO1xyXG4gICAgICB0aGlzLmNoYW5nZURldGVjb3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIHBpblNlbGVjdGlvbihjb2x1bW46IGFueSwga2V5KSB7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5BcGkuc2V0Q29sdW1uUGlubmVkKGNvbHVtbi5maWVsZCwga2V5KTtcclxuICAgIGNvbHVtbi5waW5uZWQgPSBrZXk7XHJcbiAgfVxyXG5cclxuICBvbkhlYWRlckNoYW5nZSA9IChjb2x1bW46IGFueSkgPT4ge1xyXG4gICAgY29uc3QgY29sID0gdGhpcy5ncmlkT3B0aW9ucy5jb2x1bW5BcGkuZ2V0Q29sdW1uKGNvbHVtbi5jb2xJZCk7XHJcblxyXG4gICAgLy8gb2J0YWluIHRoZSBjb2x1bW4gZGVmaW5pdGlvbiBmcm9tIHRoZSBjb2x1bW5cclxuICAgIGNvbnN0IGNvbERlZiA9IGNvbC5nZXRDb2xEZWYoKTtcclxuXHJcbiAgICAvLyB1cGRhdGUgdGhlIGhlYWRlciBuYW1lXHJcbiAgICBjb2xEZWYuaGVhZGVyTmFtZSA9IGNvbHVtbi5oZWFkZXJOYW1lO1xyXG5cclxuICAgIC8vIHRoZSBjb2x1bW4gaXMgbm93IHVwZGF0ZWQuIHRvIHJlZmxlY3QgdGhlIGhlYWRlciBjaGFuZ2UsIGdldCB0aGUgZ3JpZCByZWZyZXNoIHRoZSBoZWFkZXJcclxuICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnJlZnJlc2hIZWFkZXIoKTtcclxuICB9XHJcblxyXG4gIG9uRmlsdGVyQ2hhbmdlZChwYXJtcykge1xyXG4gICAgaWYgKCF0aGlzLmFsbG93U2VydmVyU2lkZUZpbHRlcikge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcbiAgICBjb25zdCBmaWx0ZXJNYW5hZ2VyID0gcGFybXMuYXBpLmZpbHRlck1hbmFnZXIuYWxsRmlsdGVycztcclxuICAgIGNvbnN0IGNvbHVtbnM6IEFycmF5PHN0cmluZz4gPSBPYmplY3Qua2V5cyhmaWx0ZXJNYW5hZ2VyKTtcclxuICAgIGxldCBmaWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBpZiAoY29sdW1ucy5sZW5ndGggPiAwKSB7XHJcbiAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcHJlZmVyLWZvci1vZlxyXG4gICAgICBjb25zdCBxdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG4gICAgICBxdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgICAgbGV0IHZhbHVlID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5nZXQoa2V5KSA6IG51bGw7XHJcbiAgICAgICAgaWYgKHZhbHVlID09PSB1bmRlZmluZWQgfHwgdmFsdWUgPT0gbnVsbCkge1xyXG4gICAgICAgICAgdmFsdWUgPSB0aGlzLmZpbHRlclF1ZXJ5LmdldChrZXkpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZChrZXksIHZhbHVlKTtcclxuICAgICAgfSk7XHJcblxyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IGNvbHVtbnMubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjb25zdCBmaWx0ZXJWYWwgPSBmaWx0ZXJNYW5hZ2VyW2NvbHVtbnNbaV1dLmZpbHRlclByb21pc2UucmVzb2x1dGlvbi5nZXRNb2RlbCgpO1xyXG4gICAgICAgIGlmIChmaWx0ZXJWYWwgJiYgZmlsdGVyVmFsLmZpbHRlciAmJiBmaWx0ZXJWYWwuZmlsdGVyICE9PSAnJykge1xyXG4gICAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoY29sdW1uc1tpXSwgZmlsdGVyVmFsLmZpbHRlcik7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsKHRoaXMuZ3JpZFJlcXVlc3QsIHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9uRmlsdGVyTW9kaWZpZWQocGFybXMpIHtcclxuICB9XHJcblxyXG4gIG9uQ29sdW1uUmVzaXplZChldmVudCkge1xyXG4gICAgaWYgKGV2ZW50LmZpbmlzaGVkKSB7XHJcbiAgICAgIHRoaXMuZ3JpZEFwaS5yZXNldFJvd0hlaWdodHMoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9uU29ydENoYW5nZWQocGFybXMpIHtcclxuICAgIGlmICghdGhpcy5hbGxvd1NlcnZlclNpZGVTb3J0KSB7XHJcbiAgICAgIHJldHVybjtcclxuICAgIH1cclxuICAgIGNvbnN0IHNvcnRpbk1hbmFnZXIgPSBwYXJtcy5hcGkuZ2V0U29ydE1vZGVsKCk7XHJcbiAgICBpZiAoc29ydGluTWFuYWdlci5sZW5ndGggPiAwKSB7XHJcbiAgICAgIGxldCBmaWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKCdfc29ydCcsIChzb3J0aW5NYW5hZ2VyWzBdLnNvcnQgPT09ICdkZXNjJyA/ICctJyA6ICcnKSArIHNvcnRpbk1hbmFnZXJbMF0uY29sSWQpO1xyXG4gICAgICBsZXQgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgICAgY29uc3QgZmlsdGVyUXVlcnlLZXlzID0gdGhpcy5maWx0ZXJRdWVyeSA/IHRoaXMuZmlsdGVyUXVlcnkua2V5cygpIDogW107XHJcbiAgICAgIHF1ZXJ5S2V5cyA9IFsuLi5xdWVyeUtleXMsIC4uLmZpbHRlclF1ZXJ5S2V5c107XHJcbiAgICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKChrZXkpID0+IHtcclxuICAgICAgICBpZiAoa2V5LmluZGV4T2YoJ19zb3J0JykgPCAwKSB7XHJcbiAgICAgICAgICBsZXQgdmFsdWUgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpIDogbnVsbDtcclxuICAgICAgICAgIGlmICh2YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHZhbHVlID09IG51bGwpIHtcclxuICAgICAgICAgICAgdmFsdWUgPSB0aGlzLmZpbHRlclF1ZXJ5LmdldChrZXkpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKGZpbHRlclF1ZXJ5LmdldChrZXkpID09PSBudWxsKSB7XHJcbiAgICAgICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuYXBwZW5kKGtleSwgdmFsdWUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMuZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeTtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgZmlsdGVyUXVlcnkpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcGFnaW5nQ2FsbCA9IChwYWdlTnVtYmVyOiBudW1iZXIsIGFjdGlvbjogUGFnaW5nQWN0aW9uKSA9PiB7XHJcbiAgICBsZXQgcmVjb3JkRmV0Y2hMaW5rOiBJUmVxdWVzdCA9IHtcclxuICAgICAgdXJsOiAnJyxcclxuICAgICAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxuICAgIH1cclxuICAgIHN3aXRjaCAoYWN0aW9uKSB7XHJcbiAgICAgIGNhc2UgdGhpcy5wYWdpbmdBY3Rpb24uRmlyc3Q6XHJcbiAgICAgICAgcmVjb3JkRmV0Y2hMaW5rLnVybCA9IHRoaXMubGlua3MuZmlyc3QuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5OZXh0OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLm5leHQuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5QcmV2OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLnByZXYuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSB0aGlzLnBhZ2luZ0FjdGlvbi5MYXN0OlxyXG4gICAgICAgIHJlY29yZEZldGNoTGluay51cmwgPSB0aGlzLmxpbmtzLmxhc3QuaHJlZjtcclxuICAgICAgICBicmVhaztcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuXHJcbiAgICBpZiAocmVjb3JkRmV0Y2hMaW5rLnVybCA9PT0gbnVsbCkge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcbiAgICB0aGlzLnBhZ2UgPSBwYWdlTnVtYmVyO1xyXG4gICAgdGhpcy5ncmlkUmVxdWVzdCA9IHJlY29yZEZldGNoTGluaztcclxuICAgIHRoaXMubmV4dFJlY29yZCh0aGlzLmdyaWRSZXF1ZXN0KTtcclxuICB9XHJcblxyXG4gIHNlYXJjaENhbGwgPSAoc2VhcmNoQ3JpdGVyaWE6IEFycmF5PElGaWx0ZXI+KSA9PiB7XHJcbiAgICBpZiAodGhpcy5hbGxvd0NsZWludFNpZGVGaWx0ZXIpIHtcclxuICAgICAgdGhpcy5ncmlkT3B0aW9ucy5hcGkuc2V0RmlsdGVyTW9kZWwobnVsbCk7XHJcbiAgICAgIHNlYXJjaENyaXRlcmlhLmZvckVhY2goKGNvbDogSUZpbHRlcikgPT4ge1xyXG4gICAgICAgIGNvbnN0IGZpbHRlckluc3RhbmNlID0gdGhpcy5ncmlkQXBpLmdldEZpbHRlckluc3RhbmNlKGNvbC5maWVsZCk7XHJcbiAgICAgICAgc3dpdGNoIChjb2wudHlwZSkge1xyXG4gICAgICAgICAgY2FzZSAnc3RyaW5nJzpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnY29uc3RhaW5zJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgY2FzZSAnbnVtYmVyJzpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnZXF1YWxzJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgICAgZmlsdGVySW5zdGFuY2Uuc2V0TW9kZWwoeyB0eXBlOiAnY29uc3RhaW5zJywgZmlsdGVyOiBjb2wudmFsdWUgfSk7XHJcbiAgICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgICBmaWx0ZXJJbnN0YW5jZS5hcHBseU1vZGVsKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLmdyaWRBcGkub25GaWx0ZXJDaGFuZ2VkKCk7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMuYWxsb3dTZXJ2ZXJTaWRlRmlsdGVyKSB7XHJcbiAgICAgIGxldCBmaWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgIGxldCBxdWVyeUtleXMgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmtleXMoKSA6IFtdO1xyXG4gICAgICBjb25zdCBmaWx0ZXJRdWVyeUtleXMgPSB0aGlzLmZpbHRlclF1ZXJ5ID8gdGhpcy5maWx0ZXJRdWVyeS5rZXlzKCkgOiBbXTtcclxuICAgICAgcXVlcnlLZXlzID0gWy4uLnF1ZXJ5S2V5cywgLi4uZmlsdGVyUXVlcnlLZXlzXTtcclxuICAgICAgcXVlcnlLZXlzLmZvckVhY2goKGtleSkgPT4ge1xyXG4gICAgICAgIGxldCBpc0ZpbHRlcktleUZvdW5kID0gZmFsc2U7XHJcbiAgICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLnNlYXJjaENyaXRlcmlhLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgICBpZiAodGhpcy5zZWFyY2hDcml0ZXJpYVtpXS5maWVsZC50b0xvd2VyQ2FzZSgpID09PSBrZXkudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgICBpc0ZpbHRlcktleUZvdW5kID0gdHJ1ZTtcclxuICAgICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmICghaXNGaWx0ZXJLZXlGb3VuZCkge1xyXG4gICAgICAgICAgbGV0IHZhbHVlID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5nZXQoa2V5KSA6IG51bGw7XHJcbiAgICAgICAgICBpZiAodmFsdWUgPT09IHVuZGVmaW5lZCB8fCB2YWx1ZSA9PSBudWxsKSB7XHJcbiAgICAgICAgICAgIHZhbHVlID0gdGhpcy5maWx0ZXJRdWVyeS5nZXQoa2V5KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChmaWx0ZXJRdWVyeS5nZXQoa2V5KSA9PT0gbnVsbCkge1xyXG4gICAgICAgICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LnNldChrZXksIHZhbHVlKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICBpZiAoc2VhcmNoQ3JpdGVyaWEubGVuZ3RoID4gMCkge1xyXG4gICAgICAgIHNlYXJjaENyaXRlcmlhLmZvckVhY2goZmlsdGVyID0+IHtcclxuICAgICAgICAgIGZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnkuc2V0KGZpbHRlci5maWVsZCwgZmlsdGVyLnZhbHVlKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgICAvLyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA9IGZpbHRlclF1ZXJ5O1xyXG4gICAgICBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LnNldCgnc3RhcnQnLCAnMCcpO1xyXG4gICAgICB0aGlzLmZpbHRlclF1ZXJ5ID0gZmlsdGVyUXVlcnk7XHJcbiAgICAgIHRoaXMucGFnZSA9IDE7XHJcbiAgICAgIC8vIGlmICh0aGlzLmxpbmtzLmZpcnN0ICYmIHRoaXMubGlua3MuZmlyc3QuaHJlZiAhPT0gbnVsbCkge1xyXG4gICAgICAvLyAgIHRoaXMuZ3JpZFJlcXVlc3QudXJsID0gdGhpcy5saW5rcy5maXJzdC5ocmVmO1xyXG4gICAgICAvLyB9XHJcbiAgICAgIHRoaXMuZ3JpZFJlcXVlc3QudXJsID0gcmVtb3ZlVVJMUGFyYW1ldGVyKHRoaXMuZ3JpZFJlcXVlc3QudXJsLCAnc3RhcnQnKTtcclxuICAgICAgdGhpcy5ncmlkVXBkYXRlUmVxdWVzdENhbGwodGhpcy5ncmlkUmVxdWVzdCwgZmlsdGVyUXVlcnkpO1xyXG4gICAgICB0aGlzLnNlYXJjaENyaXRlcmlhID0gWy4uLnNlYXJjaENyaXRlcmlhXTtcclxuICAgIH1cclxuICB9XHJcblxyXG5cclxuICB2aXNpYmlsaXR5Q2hhbmdlID0gKGZpZWxkczogQXJyYXk8c3RyaW5nPikgPT4ge1xyXG4gICAgdGhpcy5jb2x1bW5WaXNpYmlsdHlPcHRpb25zLmZvckVhY2goKGZpZWxkKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZENvbHVtbkFwaS5zZXRDb2x1bW5WaXNpYmxlKGZpZWxkLnZhbHVlLCAhKGZpZWxkcy5pbmRleE9mKGZpZWxkLnZhbHVlKSA8IDApKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ3JpZEFjdGlvbkNoYW5nZSA9IChhY3Rpb24pID0+IHtcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcmFkaXhcclxuICAgIHN3aXRjaCAocGFyc2VJbnQoYWN0aW9uKSkge1xyXG4gICAgICBjYXNlIEFjdGlvbi5TQVZFOlxyXG4gICAgICAgIHRoaXMuc2F2ZVN0YXRlKCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLlJFRlJFU0g6XHJcbiAgICAgICAgdGhpcy5ncmlkQXBpLnNldFNvcnRNb2RlbChudWxsKTtcclxuICAgICAgICB0aGlzLnNlYXJjaENvbXAucmVtb3ZlQWxsKCk7XHJcbiAgICAgICAgdGhpcy5maWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAgICAgY29uc3QgcXVlcnlLZXlzID0gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMgPyB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcy5rZXlzKCkgOiBbXTtcclxuICAgICAgICBpZiAocXVlcnlLZXlzLmxlbmd0aCA+IDApIHtcclxuICAgICAgICAgIHF1ZXJ5S2V5cy5mb3JFYWNoKGtleSA9PiB7XHJcbiAgICAgICAgICAgIGxldCB2YWx1ZSA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMuZ2V0KGtleSkgOiBudWxsO1xyXG4gICAgICAgICAgICB0aGlzLmZpbHRlclF1ZXJ5ID0gdGhpcy5maWx0ZXJRdWVyeS5zZXQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgdGhpcy5maWx0ZXJRdWVyeSA9IHRoaXMuZmlsdGVyUXVlcnkuc2V0KCdzdGFydCcsICcwJyk7XHJcblxyXG4gICAgICAgIHRoaXMucGFnZSA9IDE7XHJcbiAgICAgICAgLy8gLy8gaWYgKHRoaXMubGlua3MuZmlyc3QgJiYgdGhpcy5saW5rcy5maXJzdC5ocmVmICE9PSBudWxsKSB7XHJcbiAgICAgICAgLy8gLy8gICB0aGlzLmdyaWRSZXF1ZXN0LnVybCA9IHRoaXMubGlua3MuZmlyc3QuaHJlZjtcclxuICAgICAgICAvLyAvLyB9XHJcbiAgICAgICAgdGhpcy5ncmlkUmVxdWVzdC51cmwgPSByZW1vdmVVUkxQYXJhbWV0ZXIodGhpcy5ncmlkUmVxdWVzdC51cmwsICdzdGFydCcpO1xyXG4gICAgICAgIHRoaXMuZ3JpZFJlcXVlc3RDYWxsKHRoaXMuZ3JpZFJlcXVlc3QsIHRoaXMuZmlsdGVyUXVlcnkpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5FWENFTDpcclxuICAgICAgICAvLyBjb25zdCBwYXJhbXMgPSB7IHByb2Nlc3NDZWxsQ2FsbGJhY2s6IGV4cG9ydFRvQ29sdW1uIH07XHJcbiAgICAgICAgLy8gdGhpcy5ncmlkQXBpLmV4cG9ydERhdGFBc0NzdihwYXJhbXMpO1xyXG4gICAgICAgIHRoaXMuZXhwb3J0WExTWCgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5QREY6XHJcbiAgICAgICAgLy8vL3RoaXMuZ2VuZXJhdGVQZGYoKTtcclxuICAgICAgICB0aGlzLnBkZkV4cG9ydCgpO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBjYXNlIEFjdGlvbi5SRVNUT1JFOlxyXG4gICAgICAgIHRoaXMucmVzdG9yZXN0YXRlKCk7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgQWN0aW9uLkVESVQ6XHJcbiAgICAgICAgdGhpcy5ncmlkQ29sdW1uTW9kYWxPcGVuID0gdHJ1ZTtcclxuICAgICAgICBicmVhaztcclxuICAgICAgY2FzZSBBY3Rpb24uVklTSUJJTFRZOlxyXG4gICAgICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW4gPSB0cnVlO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5hY3Rpb25TZWxlY3RlZCA9ICcnO1xyXG4gIH1cclxuXHJcbiAgcHJvY2Vzc0NvbHVtblZpc2liaWx0eVN0YXRlKGNvbERlZjogQXJyYXk8Q29sRGVmPikge1xyXG4gICAgY29uc3Qgb3B0aW9uczogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9W10gPSBbXTtcclxuICAgIGNvbERlZi5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgY29uc3Qgb3B0aW9uOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uU3JjPzogc3RyaW5nIH0gPSB7IHZhbHVlOiAnJyB9O1xyXG4gICAgICBvcHRpb24udmFsdWUgPSBjb2wuZmllbGQsXHJcbiAgICAgICAgb3B0aW9uLmxhYmVsID0gY29sLmhlYWRlck5hbWU7XHJcbiAgICAgIGlmICghY29sLmhpZGUpIHtcclxuICAgICAgICB0aGlzLnZpc2liaWxpdHlTZWxlY3RlZC5wdXNoKGNvbC5maWVsZCk7XHJcbiAgICAgIH1cclxuICAgICAgb3B0aW9ucy5wdXNoKG9wdGlvbik7XHJcbiAgICB9XHJcbiAgICApO1xyXG4gICAgcmV0dXJuIG9wdGlvbnM7XHJcbiAgfVxyXG5cclxuXHJcbiAgZXhwb3J0WExTWCA9ICgpID0+IHtcclxuICAgIGNvbnN0IGRhdGEgPSBbXHJcbiAgICAgIFtdIC8vIGhlYWRlciByb3dcclxuICAgIF07XHJcbiAgICBjb25zdCByb3dzID0gdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhO1xyXG4gICAgY29uc3Qgc2hlZXQgPSB7fTtcclxuICAgIGxldCBqID0gMDtcclxuICAgIGNvbnN0IGNvbHVtbnMgPSB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnM7XHJcbiAgICBjb25zdCBsZWZ0Q29sID0gW107XHJcbiAgICBjb25zdCBtaWRDb2wgPSBbXTtcclxuICAgIGNvbnN0IHJpZ2h0Q29sID0gW107XHJcbiAgICBjb2x1bW5zLmZvckVhY2goKGNvbDogYW55KSA9PiB7XHJcbiAgICAgIGlmICgoY29sLmhlYWRlck5hbWUpICYmIChjb2wuaGVhZGVyTmFtZSAhPT0gJycpKSB7XHJcbiAgICAgICAgaWYgKGNvbC5waW5uZWRMZWZ0ICYmIGNvbC5waW5uZWRMZWZ0ID09PSB0cnVlKSB7XHJcbiAgICAgICAgICBsZWZ0Q29sLnB1c2goY29sKTtcclxuICAgICAgICB9IGVsc2UgaWYgKGNvbC5waW5uZWRSaWdodCAmJiBjb2wucGlubmVkUmlnaHQgPT09IHRydWUpIHtcclxuICAgICAgICAgIHJpZ2h0Q29sLnB1c2goY29sKTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgbWlkQ29sLnB1c2goY29sKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG5cclxuICAgIGNvbnN0IGZpbiA9IGxlZnRDb2wuY29uY2F0KG1pZENvbCkuY29uY2F0KHJpZ2h0Q29sKTtcclxuXHJcbiAgICBmaW4uZm9yRWFjaCgoY29sLCBpKSA9PiB7XHJcbiAgICAgIC8vIGhpZGUgY29sdW1uIGhlYWRlciBpbiBleHBvcnRcclxuICAgICAgbGV0IHNob3dDb2xIZWFkZXIgPSB0cnVlO1xyXG4gICAgICBpZiAoY29sLmV4cG9ydFRvQ29sICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbFxyXG4gICAgICAgICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gJycgJiYgY29sLmV4cG9ydFRvQ29sID09PSBmYWxzZSkge1xyXG4gICAgICAgIHNob3dDb2xIZWFkZXIgPSBmYWxzZTtcclxuICAgICAgfVxyXG5cclxuICAgICAgaWYgKGNvbC5oZWFkZXJOYW1lKSB7XHJcbiAgICAgICAgaWYgKCFjb2wuaGlkZSAmJiBjb2wuaGVhZGVyTmFtZSAhPT0gJycpIHtcclxuICAgICAgICAgIGNvbnN0IGxvYyA9IFhMU1gudXRpbHMuZW5jb2RlX2NlbGwoe1xyXG4gICAgICAgICAgICByOiAwLFxyXG4gICAgICAgICAgICBjOiBqXHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICAgIGlmIChzaG93Q29sSGVhZGVyKSB7XHJcbiAgICAgICAgICAgIHNoZWV0W2xvY10gPSB7XHJcbiAgICAgICAgICAgICAgdjogY29sLmhlYWRlck5hbWVcclxuICAgICAgICAgICAgfTtcclxuICAgICAgICAgICAgaisrO1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gICAgbGV0IGVuZExvYztcclxuICAgIHJvd3MuZm9yRWFjaCgocm93LCByaSkgPT4ge1xyXG5cclxuICAgICAgcmkgKz0gMTtcclxuXHJcbiAgICAgIGxldCBjaSA9IDA7XHJcbiAgICAgIGZpbi5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICBpZiAoY29sLmZpZWxkICE9PSAnc2VsZWN0aW9uUm93SGVhZGVyQ29sJykge1xyXG5cclxuICAgICAgICAgIC8vIGhpZGUgY29sdW1uIGZyb20gZXhwb3J0IHRvIGV4Y2VsXHJcbiAgICAgICAgICBsZXQgc2hvd0NvbCA9IHRydWU7XHJcbiAgICAgICAgICBpZiAoY29sLmV4cG9ydFRvQ29sXHJcbiAgICAgICAgICAgICYmIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbCAmJlxyXG4gICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wgIT09ICcnXHJcbiAgICAgICAgICAgICYmIGNvbC5leHBvcnRUb0NvbCA9PT0gZmFsc2UpIHtcclxuICAgICAgICAgICAgc2hvd0NvbCA9IGZhbHNlO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKHNob3dDb2wgJiYgIWNvbC5oaWRlKSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGxvYyA9IFhMU1gudXRpbHMuZW5jb2RlX2NlbGwoe1xyXG4gICAgICAgICAgICAgIHI6IHJpLFxyXG4gICAgICAgICAgICAgIGM6IGNpXHJcbiAgICAgICAgICAgIH0pO1xyXG5cclxuICAgICAgICAgICAgaWYgKGNvbC5leHBvcnRUb0NvbCAmJlxyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbCAhPT0gbnVsbCAmJlxyXG4gICAgICAgICAgICAgIGNvbC5leHBvcnRUb0NvbCAhPT0gJycgJiZcclxuICAgICAgICAgICAgICBjb2wuZXhwb3J0VG9Db2wubGVuZ3RoID4gMCkge1xyXG5cclxuICAgICAgICAgICAgICBsZXQgdmFsID0gJyc7XHJcbiAgICAgICAgICAgICAgY29sLmV4cG9ydFRvQ29sLmZvckVhY2goY29sLmV4cG9ydFRvQ29sLCAoaXRlbSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgLy8gdmFsICs9IHJvdy5lbnRpdHlbaXRlbS5jb2xdO1xyXG4gICAgICAgICAgICAgICAgdmFsICs9IChyb3cuZW50aXR5W2l0ZW0uY29sXVxyXG4gICAgICAgICAgICAgICAgICAmJiByb3cuZW50aXR5W2l0ZW0uY29sXSAhPSBudWxsKSA/IHJvdy5lbnRpdHlbaXRlbS5jb2xdICsgJyAnIDogJyc7XHJcbiAgICAgICAgICAgICAgfSk7XHJcblxyXG4gICAgICAgICAgICAgIHNoZWV0W2xvY10gPSB7XHJcbiAgICAgICAgICAgICAgICB2OiB2YWwsXHJcbiAgICAgICAgICAgICAgICB0OiAncydcclxuICAgICAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgICAgfSBlbHNlIHtcclxuXHJcbiAgICAgICAgICAgICAgLy9pZiAoY29sLmNvbERlZi52aXNpYmxlKSB7XHJcbiAgICAgICAgICAgICAgc2hlZXRbbG9jXSA9IHtcclxuICAgICAgICAgICAgICAgIHY6ICgocm93W2NvbC5maWVsZF0pXHJcbiAgICAgICAgICAgICAgICAgICYmIHJvd1tjb2wuZmllbGRdICE9IG51bGwpID9cclxuICAgICAgICAgICAgICAgICAgcm93W2NvbC5maWVsZF0gOiAnJyxcclxuICAgICAgICAgICAgICAgIHQ6ICdzJ1xyXG4gICAgICAgICAgICAgIH07XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgZW5kTG9jID0gbG9jO1xyXG4gICAgICAgICAgICBjaSArPSAxO1xyXG4gICAgICAgICAgfVxyXG5cclxuICAgICAgICB9XHJcblxyXG4gICAgICB9KTtcclxuICAgIH0pO1xyXG4gICAgY29uc3QgYWFhOiBhbnkgPSAnQTEnO1xyXG4gICAgc2hlZXRbJyFyZWYnXSA9IFhMU1gudXRpbHMuZW5jb2RlX3JhbmdlKHtcclxuICAgICAgczogYWFhLFxyXG4gICAgICBlOiBlbmRMb2NcclxuICAgIH0pO1xyXG4gICAgY29uc3Qgd29ya2Jvb2sgPSB7XHJcbiAgICAgIFNoZWV0TmFtZXM6IFsnU2hlZXQxJ10sXHJcbiAgICAgIFNoZWV0czoge1xyXG4gICAgICAgIFNoZWV0MTogc2hlZXRcclxuICAgICAgfVxyXG4gICAgfTtcclxuICAgIGNvbnN0IHdvcHRzID0ge1xyXG4gICAgfTtcclxuICAgIGNvbnN0IHdib3V0ID0gWExTWC53cml0ZSh3b3JrYm9vaywge1xyXG4gICAgICBib29rVHlwZTogJ3hsc3gnLFxyXG4gICAgICBib29rU1NUOiBmYWxzZSxcclxuICAgICAgdHlwZTogJ2JpbmFyeSdcclxuICAgIH0pO1xyXG5cclxuICAgIHNhdmVBcyhuZXcgQmxvYihbczJhYih3Ym91dCldLCB7XHJcbiAgICAgIHR5cGU6ICcnXHJcbiAgICB9KSwgdGhpcy5ncmlkSWQgKyAnLnhsc3gnKTtcclxuXHJcbiAgICBmdW5jdGlvbiBzMmFiKHMpIHtcclxuICAgICAgY29uc3QgYnVmID0gbmV3IEFycmF5QnVmZmVyKHMubGVuZ3RoKTtcclxuICAgICAgY29uc3QgdmlldyA9IG5ldyBVaW50OEFycmF5KGJ1Zik7XHJcbiAgICAgIGZvciAodmFyIGkgPSAwOyBpICE9IHMubGVuZ3RoOyArK2kpIHZpZXdbaV0gPSBzLmNoYXJDb2RlQXQoaSkgJiAweEZGO1xyXG4gICAgICByZXR1cm4gYnVmO1xyXG4gICAgfVxyXG4gIH1cclxuICAvLyBncmlkQ29sdW1uTW9kYWxDbG9zZSA9ICgpID0+IHtcclxuXHJcbiAgLy8gfVxyXG5cclxuICBncmlkQ29sdW1uTW9kYWxDbG9zZSA9ICgpID0+IHtcclxuICAgIHRoaXMuZ3JpZENvbHVtbk1vZGFsT3BlbiA9ICF0aGlzLmdyaWRDb2x1bW5Nb2RhbE9wZW47XHJcbiAgfVxyXG5cclxuICBncmlkQ29sdW1uTW9kYWxWaXNpYmlsaXR5Q2xvc2UgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmdyaWRDb2x1bW5Nb2RhbFZpc2liaWxpdHlPcGVuID0gIXRoaXMuZ3JpZENvbHVtbk1vZGFsVmlzaWJpbGl0eU9wZW47XHJcbiAgfVxyXG5cclxuICBnZW5lcmF0ZVBkZigpIHtcclxuICAgIGxldCBrZXlzQXJyYXkgPSBbXTsvL09iamVjdC5rZXlzKHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YVswXSk7XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMuZm9yRWFjaCgoY29sdW1uKSA9PiB7XHJcbiAgICAgIGtleXNBcnJheS5wdXNoKGNvbHVtblsnZmllbGQnXSk7XHJcbiAgICB9KTtcclxuICAgIGxldCBkb2N1bWVudERlZmluaXRpb24gPSB7XHJcbiAgICAgIGNvbnRlbnQ6IFtcclxuICAgICAgICB7XHJcbiAgICAgICAgICBsYXlvdXQ6ICdsaWdodEhvcml6b250YWxMaW5lcycsIC8vIG9wdGlvbmFsXHJcbiAgICAgICAgICB0YWJsZToge1xyXG4gICAgICAgICAgICAvLyBoZWFkZXJzIGFyZSBhdXRvbWF0aWNhbGx5IHJlcGVhdGVkIGlmIHRoZSB0YWJsZSBzcGFucyBvdmVyIG11bHRpcGxlIHBhZ2VzXHJcbiAgICAgICAgICAgIC8vIHlvdSBjYW4gZGVjbGFyZSBob3cgbWFueSByb3dzIHNob3VsZCBiZSB0cmVhdGVkIGFzIGhlYWRlcnNcclxuICAgICAgICAgICAgaGVhZGVyUm93czogMSxcclxuICAgICAgICAgICAgLy8gIHdpZHRoczogWyAnKicsICdhdXRvJywgMTAwLCAnKicgXSxcclxuXHJcbiAgICAgICAgICAgIGJvZHk6IFtcclxuICAgICAgICAgICAgXVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgXSxcclxuICAgICAgc3R5bGVzOiB7XHJcbiAgICAgICAgZm9vdGVyU3R5bGU6IHtcclxuICAgICAgICAgIGZvbnRTaXplOiAxMCxcclxuICAgICAgICAgIGJvbGQ6IHRydWUsXHJcbiAgICAgICAgICBtYXJnaW46IFs0MCwgMCwgMCwgMF1cclxuICAgICAgICB9LFxyXG4gICAgICAgIGhlYWRlcjoge1xyXG4gICAgICAgICAgZm9udFNpemU6IDIwLFxyXG4gICAgICAgICAgYm9sZDogdHJ1ZSxcclxuICAgICAgICAgIG1hcmdpbjogWzQwLCAyMCwgMCwgMF1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH07XHJcbiAgICBkb2N1bWVudERlZmluaXRpb24uY29udGVudFswXS50YWJsZS5ib2R5LnB1c2goa2V5c0FycmF5KTtcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGNvbnN0IHJvdyA9IFtdO1xyXG4gICAgICBmb3IgKGxldCBqID0gMDsgaiA8IGtleXNBcnJheS5sZW5ndGg7IGorKykge1xyXG4gICAgICAgIGNvbnN0IGtleSA9IGtleXNBcnJheVtqXTtcclxuICAgICAgICByb3cucHVzaCh0aGlzLmdyaWRPcHRpb25zLnJvd0RhdGFbaV1ba2V5XSk7XHJcbiAgICAgIH1cclxuICAgICAgZG9jdW1lbnREZWZpbml0aW9uLmNvbnRlbnRbMF0udGFibGUuYm9keS5wdXNoKHJvdyk7XHJcbiAgICB9XHJcbiAgICAvL2NvbnN0IGRvY3VtZW50RGVmaW5pdGlvbiA9IHsgY29udGVudDogJ1RoaXMgaXMgYW4gc2FtcGxlIFBERiBwcmludGVkIHdpdGggcGRmTWFrZScgfTtcclxuICAgIGNvbnN0IHRhYmxlTGF5b3V0cyA9IHtcclxuICAgICAgZXhhbXBsZUxheW91dDoge1xyXG4gICAgICAgIGhMaW5lV2lkdGg6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICBpZiAoaSA9PT0gMCB8fCBpID09PSBub2RlLnRhYmxlLmJvZHkubGVuZ3RoKSB7XHJcbiAgICAgICAgICAgIHJldHVybiAwO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgcmV0dXJuIChpID09PSBub2RlLnRhYmxlLmhlYWRlclJvd3MpID8gMiA6IDE7XHJcbiAgICAgICAgfSxcclxuICAgICAgICB2TGluZVdpZHRoOiAoaSwgbm9kZSkgPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIChpID09PSAwIHx8IGkgPT09IG5vZGUudGFibGUud2lkdGhzLmxlbmd0aCkgPyAyIDogMTtcclxuICAgICAgICB9LFxyXG4gICAgICAgIGhMaW5lQ29sb3I6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS5ib2R5Lmxlbmd0aCkgPyAnYmxhY2snIDogJ2dyYXknO1xyXG4gICAgICAgIH0sXHJcbiAgICAgICAgcGFkZGluZ0xlZnQ6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IDAgfHwgaSA9PT0gbm9kZS50YWJsZS53aWR0aHMubGVuZ3RoKSA/ICdibGFjaycgOiAnZ3JheSc7XHJcbiAgICAgICAgfSxcclxuICAgICAgICBwYWRkaW5nUmlnaHQ6IChpLCBub2RlKSA9PiB7XHJcbiAgICAgICAgICByZXR1cm4gKGkgPT09IG5vZGUudGFibGUud2lkdGhzLmxlbmd0aCAtIDEpID8gMCA6IDg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gICAgdGhpcy5wZGZNYWtlLmNyZWF0ZVBkZihkb2N1bWVudERlZmluaXRpb24sIHRhYmxlTGF5b3V0cykub3BlbigpO1xyXG4gIH1cclxuXHJcbiAgcGRmRXhwb3J0ID0gKCkgPT4ge1xyXG4gICAgY29uc3QgZXhwb3J0Q29sdW1uSGVhZGVycyA9IHRoaXMuZ2V0Q29sdW1uSGVhZGVycygpO1xyXG4gICAgY29uc3QgZXhwb3J0RGF0YSA9IHRoaXMuZ2V0RGF0YShleHBvcnRDb2x1bW5IZWFkZXJzKTtcclxuICAgIGNvbnN0IGRvY0RlZmluaXRpb24gPSB0aGlzLnByZXBhcmVBc1BkZihleHBvcnRDb2x1bW5IZWFkZXJzLCBleHBvcnREYXRhKTtcclxuICAgIGNvbnN0IGlzSUVPckVkZ2UgPSAvbXNpZVxcc3x0cmlkZW50XFwvfGVkZ2VcXC8vaS50ZXN0KHdpbmRvdy5uYXZpZ2F0b3IudXNlckFnZW50KVxyXG5cclxuICAgIGlmIChpc0lFT3JFZGdlKSB7XHJcbiAgICAgIHRoaXMuZG93bmxvYWRQREYodGhpcy5sYWJlbCwgZG9jRGVmaW5pdGlvbik7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICBwZGZNYWtlLmNyZWF0ZVBkZihkb2NEZWZpbml0aW9uKS5vcGVuKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBkb3dubG9hZFBERiA9IChmaWxlTmFtZSwgZG9jRGVmaW5pdGlvbikgPT4ge1xyXG4gICAgY29uc3QgRCA9IGRvY3VtZW50O1xyXG4gICAgY29uc3QgYSA9IEQuY3JlYXRlRWxlbWVudCgnYScpO1xyXG4gICAgY29uc3Qgc3RyTWltZVR5cGUgPSAnYXBwbGljYXRpb24vb2N0ZXQtc3RyZWFtO2NoYXJzZXQ9dXRmLTgnO1xyXG4gICAgbGV0IHJhd0ZpbGU7XHJcbiAgICBsZXQgaWVWZXJzaW9uO1xyXG5cclxuICAgIGllVmVyc2lvbiA9IC8qQGNjX29uIUAqL2ZhbHNlIHx8ICEhZG9jdW1lbnRbJ2RvY3VtZW50TW9kZSddO1xyXG5cclxuICAgIGNvbnN0IGRvYyA9IHBkZk1ha2UuY3JlYXRlUGRmKGRvY0RlZmluaXRpb24pO1xyXG4gICAgbGV0IGJsb2I7XHJcblxyXG4gICAgZG9jLmdldEJ1ZmZlcigoYnVmZmVyKSA9PiB7XHJcbiAgICAgIGJsb2IgPSBuZXcgQmxvYihbYnVmZmVyXSk7XHJcblxyXG4gICAgICAvLyBJRTEwK1xyXG4gICAgICBpZiAobmF2aWdhdG9yLm1zU2F2ZUJsb2IpIHtcclxuICAgICAgICByZXR1cm4gbmF2aWdhdG9yLm1zU2F2ZUJsb2IoXHJcbiAgICAgICAgICBibG9iLCBmaWxlTmFtZVxyXG4gICAgICAgICk7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC8vIFByZXZpb3VzbHk6ICAmJiBpZVZlcnNpb24gPCAxMFxyXG4gICAgICAvLyBpZVZlcnNpb24gbm93IHJldHVybnMgYSBib29sZWFuIGZvciB0aGVcclxuICAgICAgLy8gc2FrZSBvZiBzYW5pdHkuIFdlIGp1c3QgY2hlY2sgYG1zU2F2ZUJsb2JgIGZpcnN0LlxyXG4gICAgICBpZiAoaWVWZXJzaW9uKSB7XHJcbiAgICAgICAgY29uc3QgZnJhbWUgPSBELmNyZWF0ZUVsZW1lbnQoJ2lmcmFtZScpO1xyXG4gICAgICAgIGRvY3VtZW50LmJvZHkuYXBwZW5kQ2hpbGQoZnJhbWUpO1xyXG5cclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50Lm9wZW4oJ3RleHQvaHRtbCcsICdyZXBsYWNlJyk7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5kb2N1bWVudC53cml0ZShibG9iKTtcclxuICAgICAgICBmcmFtZS5jb250ZW50V2luZG93LmRvY3VtZW50LmNsb3NlKCk7XHJcbiAgICAgICAgZnJhbWUuY29udGVudFdpbmRvdy5mb2N1cygpO1xyXG4gICAgICAgIGZyYW1lLmNvbnRlbnRXaW5kb3cuZG9jdW1lbnQuZXhlY0NvbW1hbmQoJ1NhdmVBcycsIHRydWUsIGZpbGVOYW1lKTtcclxuXHJcbiAgICAgICAgZG9jdW1lbnQuYm9keS5yZW1vdmVDaGlsZChmcmFtZSk7XHJcbiAgICAgICAgcmV0dXJuIHRydWU7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ2V0Q29sdW1uSGVhZGVycyA9ICgpID0+IHtcclxuICAgIGxldCBoZWFkZXJzID0gW107XHJcbiAgICB0aGlzLmdyaWRPcHRpb25zLmNvbHVtbkRlZnMuZm9yRWFjaCgoZ3JpZENvbDogYW55LCBpbmRleCkgPT4ge1xyXG4gICAgICBpZiAoKCFncmlkQ29sLmhpZGUpICYmXHJcbiAgICAgICAgZ3JpZENvbC5leHBvcnRlclN1cHByZXNzRXhwb3J0ICE9PSB0cnVlKSB7XHJcbiAgICAgICAgaGVhZGVycy5wdXNoKHtcclxuICAgICAgICAgIG5hbWU6IGdyaWRDb2wuZmllbGQsXHJcbiAgICAgICAgICBkaXNwbGF5TmFtZTogZ3JpZENvbC5oZWFkZXJOYW1lLFxyXG4gICAgICAgICAgd2lkdGg6IGdyaWRDb2wud2lkdGgsXHJcbiAgICAgICAgICBleHBvcnRUb0NvbDogZ3JpZENvbC5ncmlkQ29sLFxyXG4gICAgICAgICAgYWxpZ246IGdyaWRDb2wudHlwZSA9PT0gJ251bWJlcicgPyAncmlnaHQnIDogJ2xlZnQnXHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gICAgaGVhZGVycyA9IGhlYWRlcnMuc2xpY2UoMCwgMTEpO1xyXG4gICAgcmV0dXJuIGhlYWRlcnM7XHJcbiAgfVxyXG5cclxuICBnZXREYXRhID0gKGNvbHVtbkhlYWRlcikgPT4ge1xyXG4gICAgY29uc3QgZGF0YSA9IFtdO1xyXG4gICAgdGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhLmZvckVhY2goKHJvdywgaW5kZXgpID0+IHtcclxuICAgICAgaWYgKHJvdy5leHBvcnRlckVuYWJsZUV4cG9ydGluZyAhPT0gZmFsc2UpIHtcclxuICAgICAgICBjb25zdCBleHRyYWN0ZWRSb3cgPSBbXTtcclxuICAgICAgICBjb2x1bW5IZWFkZXIuZm9yRWFjaCgoZ3JpZENvbDogYW55LCBpbmRleCkgPT4ge1xyXG5cclxuICAgICAgICAgIGNvbnN0IGNlbGxWYWx1ZSA9IHJvd1tncmlkQ29sLm5hbWVdO1xyXG4gICAgICAgICAgY29uc3QgZXh0cmFjdGVkRmllbGQgPSB7XHJcbiAgICAgICAgICAgIHZhbHVlOlxyXG4gICAgICAgICAgICAgIHRoaXMuZXhwb3J0ZXJGaWVsZENhbGxiYWNrKHJvdywgZ3JpZENvbCwgY2VsbFZhbHVlKVxyXG4gICAgICAgICAgfTtcclxuICAgICAgICAgIGV4dHJhY3RlZFJvdy5wdXNoKGV4dHJhY3RlZEZpZWxkKTtcclxuICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgZGF0YS5wdXNoKGV4dHJhY3RlZFJvdyk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gICAgcmV0dXJuIGRhdGE7XHJcbiAgfVxyXG5cclxuICBmb3JtYXRSb3dBc1BkZiA9ICgpID0+IHtcclxuICAgIHJldHVybiAocm93KSA9PiB7XHJcbiAgICAgIHJldHVybiByb3cubWFwKHRoaXMuZm9ybWF0RmllbGRBc1BkZlN0cmluZyk7XHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgcHJlcGFyZUFzUGRmID0gKGV4cG9ydENvbHVtbkhlYWRlcnMsIGV4cG9ydERhdGEpID0+IHtcclxuICAgIGNvbnN0IGhlYWRlcldpZHRocyA9IHRoaXMuY2FsY3VsYXRlUGRmSGVhZGVyV2lkdGhzKGV4cG9ydENvbHVtbkhlYWRlcnMpO1xyXG5cclxuICAgIGNvbnN0IGhlYWRlckNvbHVtbnMgPSBleHBvcnRDb2x1bW5IZWFkZXJzLm1hcCgoaGVhZGVyKSA9PiB7XHJcbiAgICAgIHJldHVybiB7IHRleHQ6IGhlYWRlci5oZWFkZXJOYW1lID09PSB1bmRlZmluZWQgPyBoZWFkZXIuZGlzcGxheU5hbWUgOiBoZWFkZXIuaGVhZGVyTmFtZSwgc3R5bGU6ICd0YWJsZUhlYWRlcicgfTtcclxuICAgIH0pO1xyXG5cclxuICAgIGNvbnN0IHN0cmluZ0RhdGEgPSBleHBvcnREYXRhLm1hcCh0aGlzLmZvcm1hdFJvd0FzUGRmKCkpO1xyXG5cclxuICAgIGNvbnN0IGFsbERhdGEgPSBbaGVhZGVyQ29sdW1uc10uY29uY2F0KHN0cmluZ0RhdGEpO1xyXG5cclxuICAgIGxldCBkb2NEZWZpbml0aW9uOiBhbnkgPSB7XHJcbiAgICAgIHBhZ2VPcmllbnRhdGlvbjogJ2xhbmRzY2FwZScsXHJcbiAgICAgIHBhZ2VTaXplOiAnQTQnLFxyXG4gICAgICBjb250ZW50OiBbe1xyXG4gICAgICAgIHN0eWxlOiAndGFibGVTdHlsZScsXHJcbiAgICAgICAgdGFibGU6IHtcclxuICAgICAgICAgIGhlYWRlclJvd3M6IDEsXHJcbiAgICAgICAgICB3aWR0aHM6IGhlYWRlcldpZHRocyxcclxuICAgICAgICAgIGJvZHk6IGFsbERhdGFcclxuICAgICAgICB9XHJcbiAgICAgIH1dLFxyXG4gICAgICBzdHlsZXM6IHtcclxuICAgICAgICB0YWJsZVN0eWxlOiB7XHJcbiAgICAgICAgICBwYWRkaW5nOiBbMCwgMCwgMCwgMF1cclxuICAgICAgICB9LFxyXG4gICAgICAgIHRhYmxlSGVhZGVyOiB7XHJcbiAgICAgICAgICBmb250U2l6ZTogOSxcclxuICAgICAgICAgIGJvbGQ6IHRydWUsXHJcbiAgICAgICAgICBpdGFsaWNzOiBmYWxzZSxcclxuICAgICAgICAgIGNvbG9yOiAnYmxhY2snXHJcbiAgICAgICAgfVxyXG4gICAgICB9LFxyXG4gICAgICBkZWZhdWx0U3R5bGU6IHtcclxuICAgICAgICBmb250U2l6ZTogN1xyXG4gICAgICB9XHJcbiAgICB9O1xyXG5cclxuXHJcblxyXG4gICAgZG9jRGVmaW5pdGlvbi5oZWFkZXIgPSB7XHJcbiAgICAgIHRleHQ6IHRoaXMubGFiZWwsXHJcbiAgICAgIHN0eWxlOiAnaGVhZGVyU3R5bGUnXHJcbiAgICB9O1xyXG5cclxuICAgIC8vLy9pZiAoZ3JpZC5vcHRpb25zLmV4cG9ydGVyUGRmRm9vdGVyKSB7XHJcbiAgICBkb2NEZWZpbml0aW9uLmZvb3RlciA9IGZ1bmN0aW9uIChjdXJyZW50UGFnZSwgcGFnZUNvdW50KSB7XHJcbiAgICAgIHJldHVybiB7XHJcbiAgICAgICAgdGV4dDogY3VycmVudFBhZ2UudG9TdHJpbmcoKSArICcgb2YgJyArIHBhZ2VDb3VudC50b1N0cmluZygpLFxyXG4gICAgICAgIHN0eWxlOiAnZm9vdGVyU3R5bGUnXHJcbiAgICAgIH07XHJcbiAgICB9O1xyXG4gICAgLy8vLyB9XHJcblxyXG4gICAgLy8vLyAgZG9jRGVmaW5pdGlvbiA9ICgpID0+IHtcclxuICAgIGRvY0RlZmluaXRpb24uc3R5bGVzLmZvb3RlclN0eWxlID0ge1xyXG4gICAgICBmb250U2l6ZTogMTAsXHJcbiAgICAgIGJvbGQ6IHRydWUsXHJcbiAgICAgIG1hcmdpbjogWzQwLCAwLCAwLCAwXVxyXG4gICAgfTtcclxuICAgIGRvY0RlZmluaXRpb24uc3R5bGVzLmhlYWRlclN0eWxlID0ge1xyXG4gICAgICBmb250U2l6ZTogMTAsXHJcbiAgICAgIGJvbGQ6IHRydWUsXHJcbiAgICAgIG1hcmdpbjogWzQwLCAyMCwgMCwgMF1cclxuICAgIH07XHJcbiAgICAvLy8vIHJldHVybiBkb2NEZWZpbml0aW9uO1xyXG4gICAgLy8vLyB9O1xyXG4gICAgcmV0dXJuIGRvY0RlZmluaXRpb247XHJcblxyXG4gIH1cclxuXHJcblxyXG4gIGNhbGN1bGF0ZVBkZkhlYWRlcldpZHRocyA9IChleHBvcnRIZWFkZXJzKSA9PiB7XHJcbiAgICBsZXQgYmFzZUdyaWRXaWR0aCA9IDA7XHJcbiAgICBleHBvcnRIZWFkZXJzLmZvckVhY2goKHZhbHVlKSA9PiB7XHJcbiAgICAgIGlmICh0eXBlb2YgKHZhbHVlLndpZHRoKSA9PT0gJ251bWJlcicpIHtcclxuICAgICAgICBiYXNlR3JpZFdpZHRoICs9IHZhbHVlLndpZHRoO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuXHJcbiAgICBsZXQgZXh0cmFDb2x1bW5zID0gMDtcclxuICAgIGV4cG9ydEhlYWRlcnMuZm9yRWFjaCgodmFsdWUpID0+IHtcclxuICAgICAgaWYgKHZhbHVlLndpZHRoID09PSAnKicpIHtcclxuICAgICAgICBleHRyYUNvbHVtbnMgKz0gMTAwO1xyXG4gICAgICB9XHJcbiAgICAgIGlmICh0eXBlb2YgKHZhbHVlLndpZHRoKSA9PT0gJ3N0cmluZycgJiYgdmFsdWUud2lkdGgubWF0Y2goLyhcXGQpKiUvKSkge1xyXG4gICAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcmFkaXhcclxuICAgICAgICBjb25zdCBwZXJjZW50ID0gcGFyc2VJbnQodmFsdWUud2lkdGgubWF0Y2goLyhcXGQpKiUvKVswXSk7XHJcblxyXG4gICAgICAgIHZhbHVlLndpZHRoID0gYmFzZUdyaWRXaWR0aCAqIHBlcmNlbnQgLyAxMDA7XHJcbiAgICAgICAgZXh0cmFDb2x1bW5zICs9IHZhbHVlLndpZHRoO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuXHJcbiAgICBjb25zdCBncmlkV2lkdGggPSBiYXNlR3JpZFdpZHRoICsgZXh0cmFDb2x1bW5zO1xyXG5cclxuICAgIHJldHVybiBleHBvcnRIZWFkZXJzLm1hcCgoaGVhZGVyKSA9PiB7XHJcbiAgICAgIHJldHVybiBoZWFkZXIud2lkdGggPT09ICcqJyA/IGhlYWRlci53aWR0aCA6IGhlYWRlci53aWR0aCAqXHJcbiAgICAgICAgNjc1IC8gZ3JpZFdpZHRoO1xyXG4gICAgfSk7XHJcblxyXG4gIH1cclxuXHJcbiAgZXhwb3J0ZXJGaWVsZENhbGxiYWNrID0gKHJvdywgY29sLCB2YWx1ZSkgPT4ge1xyXG4gICAgaWYgKGNvbC5leHBvcnRUb0NvbCAmJiBjb2wuZXhwb3J0VG9Db2wgIT09IG51bGxcclxuICAgICAgJiYgY29sLmV4cG9ydFRvQ29sICE9PSAnJykge1xyXG4gICAgICBsZXQgdmFsID0gJyc7XHJcblxyXG4gICAgICBjb2wuZXhwb3J0VG9Db2wuZm9yRWFjaCgoaXRlbSkgPT4ge1xyXG4gICAgICAgIHZhbCArPSByb3dbaXRlbS5jb2xdID8gcm93W2l0ZW0uY29sXSArICcgJyA6ICcnO1xyXG4gICAgICB9KTtcclxuICAgICAgdmFsdWUgPSB2YWwudHJpbSgpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHZhbHVlO1xyXG4gIH1cclxuICBmb3JtYXRGaWVsZEFzUGRmU3RyaW5nID0gKGZpZWxkKSA9PiB7XHJcbiAgICBsZXQgcmV0dXJuVmFsO1xyXG4gICAgaWYgKGZpZWxkLnZhbHVlID09IG51bGwpIHsgLy8gd2Ugd2FudCB0byBjYXRjaCBhbnl0aGluZyBudWxsLWlzaCwgaGVuY2UganVzdCA9PSBub3QgPT09XHJcbiAgICAgIHJldHVyblZhbCA9ICcnO1xyXG4gICAgfSBlbHNlIGlmICh0eXBlb2YgKGZpZWxkLnZhbHVlKSA9PT0gJ251bWJlcicpIHtcclxuICAgICAgcmV0dXJuVmFsID0gZmllbGQudmFsdWUudG9TdHJpbmcoKTtcclxuICAgIH0gZWxzZSBpZiAodHlwZW9mIChmaWVsZC52YWx1ZSkgPT09ICdib29sZWFuJykge1xyXG4gICAgICByZXR1cm5WYWwgPSAoZmllbGQudmFsdWUgPyAnVFJVRScgOiAnRkFMU0UnKTtcclxuICAgIH0gZWxzZSBpZiAodHlwZW9mIChmaWVsZC52YWx1ZSkgPT09ICdzdHJpbmcnKSB7XHJcbiAgICAgIHJldHVyblZhbCA9IGZpZWxkLnZhbHVlLnJlcGxhY2UoL1wiL2csICdcIlwiJyk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm5WYWwgPSBKU09OLnN0cmluZ2lmeShmaWVsZC52YWx1ZSkucmVwbGFjZSgvXlwiLywgJycpLnJlcGxhY2UoL1wiJC8sICcnKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAoZmllbGQuYWxpZ25tZW50ICYmIHR5cGVvZiAoZmllbGQuYWxpZ25tZW50KSA9PT0gJ3N0cmluZycpIHtcclxuICAgICAgcmV0dXJuVmFsID0geyB0ZXh0OiByZXR1cm5WYWwsIGFsaWdubWVudDogZmllbGQuYWxpZ25tZW50IH07XHJcbiAgICB9XHJcblxyXG4gICAgcmV0dXJuIHJldHVyblZhbDtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsID0gKHJlcXVlc3Q6IElSZXF1ZXN0LCBmaWx0ZXJRdWVyeTogSHR0cFBhcmFtcyk6IGFueSA9PiB7XHJcbiAgICB0aGlzLmdyaWRSZXF1ZXN0Q2FsbChyZXF1ZXN0LCBmaWx0ZXJRdWVyeSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdyaWRSZXF1ZXN0Q2FsbCA9IChncmlkUmVxdWVzdDogSVJlcXVlc3QsIGZpbHRlclF1ZXJ5OiBIdHRwUGFyYW1zKSA9PiB7XHJcbiAgICB0aGlzLndhdGNoZXJTdWJzY3JpcHRpb24gPSB0aGlzLmdyaWRTZXJ2aWNlLmdldERhdGEoZ3JpZFJlcXVlc3QsIGZpbHRlclF1ZXJ5KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMucm93RGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdO1xyXG4gICAgICAvLy90aGlzLmdyaWRJZCA9IHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXNbJ2dyaWRJZCddO1xyXG4gICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMudG90YWxDb3VudCA9IHJlc3BvbnNlLnRvdGFsO1xyXG4gICAgICBpZiAocmVzcG9uc2UuX2xpbmtzICE9PSBudWxsICYmIHJlc3BvbnNlLl9saW5rcy5zZWxmICE9PSBudWxsICYmXHJcbiAgICAgICAgcmVzcG9uc2UuX2xpbmtzLnNlbGYuX251bSAhPT0gdW5kZWZpbmVkICYmIHJlc3BvbnNlLl9saW5rcy5zZWxmLl9udW0gIT09IG51bGwpIHtcclxuICAgICAgICB0aGlzLmFkZGl0aW9uYWxQYXJhbXMucGFnZVNpemUgPSByZXNwb25zZS5fbGlua3Muc2VsZi5fbnVtO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuYWRkaXRpb25hbFBhcmFtcy5wYWdlU2l6ZSA9IHJlc3BvbnNlLmNvdW50O1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMubGlua3MgPSByZXNwb25zZS5fbGlua3M7XHJcbiAgICAgIHRoaXMuZ3JpZE9wdGlvbnMuYXBpLnNldFJvd0RhdGEodGhpcy5ncmlkT3B0aW9ucy5yb3dEYXRhKTtcclxuICAgICAgLy8vIHRoaXMuYWRkaXRpb25hbFBhcmFtcyA9IHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXM7XHJcbiAgICAgIC8vL3RoaXMuY29tbW9uU2VydmljZUV2ZW50LmdyaWRBZGRpdG9uYWxQYXJhbXModGhpcy5ncmlkSWQsIHJlc3BvbnNlLmFkZGl0aW9uYWxQYXJhbXMpO1xyXG4gICAgICB0aGlzLmNoYW5nZURldGVjb3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgICAgIGlmICh0aGlzLmdyaWRBcGkuYXBpICYmIHRoaXMuZ3JpZEFwaS5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCkge1xyXG4gICAgICAgIHRoaXMuZ3JpZEFwaS5hcGkuc2l6ZUNvbHVtbnNUb0ZpdCgpO1xyXG4gICAgICB9XHJcbiAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgIHRoaXMuZ3JpZEFwaS5hcGkucmVzZXRSb3dIZWlnaHRzKCk7XHJcbiAgICAgIH0sIDUwMCk7XHJcbiAgICAgIHRoaXMud2F0Y2hlclN1YnNjcmlwdGlvbi51bnN1YnNjcmliZSgpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgbmV4dFJlY29yZCA9IChwYWdlUmVxdWVzdDogSVJlcXVlc3QpID0+IHtcclxuICAgIGxldCBmaWx0ZXJRdWVyeSA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICAvLyBmaWx0ZXJRdWVyeSA9IGZpbHRlclF1ZXJ5LmFwcGVuZCgnUGFnZU51bWJlcicsIHBhZ2VOdW1iZXIpO1xyXG4gICAgLy8gZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoJ3N0YXJ0JywgcGFnZU51bWJlcik7XHJcblxyXG4gICAgbGV0IHF1ZXJ5S2V5cyA9IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zID8gdGhpcy5ncmlkUmVxdWVzdC5wYXJhbXMua2V5cygpIDogW107XHJcbiAgICBjb25zdCBmaWx0ZXJRdWVyeUtleXMgPSB0aGlzLmZpbHRlclF1ZXJ5ID8gdGhpcy5maWx0ZXJRdWVyeS5rZXlzKCkgOiBbXTtcclxuICAgIHF1ZXJ5S2V5cyA9IFsuLi5xdWVyeUtleXMsIC4uLmZpbHRlclF1ZXJ5S2V5c107XHJcbiAgICBxdWVyeUtleXMuZm9yRWFjaCgoa2V5KSA9PiB7XHJcbiAgICAgIGlmICgoa2V5IGFzIHN0cmluZyAhPT0gJ3N0YXJ0JykgJiYgKGtleSBhcyBzdHJpbmcgIT09ICdQYWdlTnVtYmVyJykpIHtcclxuICAgICAgICBsZXQgdmFsdWUgPSB0aGlzLmdyaWRSZXF1ZXN0LnBhcmFtcyA/IHRoaXMuZ3JpZFJlcXVlc3QucGFyYW1zLmdldChrZXkpIDogbnVsbDtcclxuICAgICAgICBpZiAodmFsdWUgPT09IHVuZGVmaW5lZCB8fCB2YWx1ZSA9PSBudWxsKSB7XHJcbiAgICAgICAgICB2YWx1ZSA9IHRoaXMuZmlsdGVyUXVlcnkuZ2V0KGtleSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmIChmaWx0ZXJRdWVyeS5nZXQoa2V5KSA9PT0gbnVsbCkge1xyXG4gICAgICAgICAgZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeS5hcHBlbmQoa2V5LCB2YWx1ZSk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICAgIHRoaXMuZmlsdGVyUXVlcnkgPSBmaWx0ZXJRdWVyeTtcclxuICAgIHRoaXMuZ3JpZFVwZGF0ZVJlcXVlc3RDYWxsKHBhZ2VSZXF1ZXN0LCBmaWx0ZXJRdWVyeSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNhbGNTdHlsZSA9IChkaXNwbGF5UGFuZWxWOiBib29sZWFuID0gdHJ1ZSkgPT4ge1xyXG4gICAgaWYgKHRoaXMud2lkdGggPT09IDApIHtcclxuICAgICAgdGhpcy53aWR0aCA9IHRoaXMuZmllbGQubmF0aXZlRWxlbWVudC5jbGllbnRXaWR0aDtcclxuICAgIH1cclxuICAgIGNvbnN0IHdpZHRoTGVmdCA9IHRoaXMud2lkdGggLSB0aGlzLnBhZ2luYXRvcldpZHRoO1xyXG4gICAgaWYgKHdpZHRoTGVmdCA8IDQwMCkge1xyXG4gICAgICBpZiAoIWRpc3BsYXlQYW5lbFYpIHtcclxuICAgICAgICB0aGlzLnNlYXJjaEJveFdpZHRoID0gdGhpcy53aWR0aCAtIDEwMDtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLnNlYXJjaEJveFdpZHRoID0gMzUwO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuZGlzcGxheVBhbmVsID0gZGlzcGxheVBhbmVsVjtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2VhcmNoQm94V2lkdGggPSB3aWR0aExlZnQgLSA0MDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudENhbGwgPSAoY29sRGVmOiBhbnksIGRhdGE6IGFueSwgZXZlbnRUeXBlOiBhbnkpID0+IHtcclxuICAgIGNvbnN0IGFyZyA9IHtcclxuICAgICAgY2VsbDogY29sRGVmLFxyXG4gICAgICBkYXRhLFxyXG4gICAgICBldmVudHR5cGU6IEV2ZW50VHlwZS5DTElDS1xyXG4gICAgfTtcclxuICAgIHRoaXMuZ3JpZEV2ZW50LmVtaXQoYXJnKTtcclxuICB9XHJcbn1cclxuXHJcbmZ1bmN0aW9uIFNpbXBsZUNlbGxSZW5kZXJlcihwYXJhbXMpIHtcclxuICBjb25zdCBlRGl2ID0gZG9jdW1lbnQuY3JlYXRlRWxlbWVudCgnZGl2Jyk7XHJcbiAgZURpdi5pbm5lckhUTUwgPSAnPHNwYW4gY2xhc3M9XCJteS1jc3MtY2xhc3NcIj48Yj48YSBjbGFzcz1cImJ0bi1zaW1wbGVcIj4nICsgcGFyYW1zLmRhdGFbcGFyYW1zLmNvbERlZi5maWVsZF0gKyAnPC9hID48L2I+PC9zcGFuPic7XHJcbiAgY29uc3QgZUJ1dHRvbiA9IGVEaXYucXVlcnlTZWxlY3RvckFsbCgnLmJ0bi1zaW1wbGUnKVswXTtcclxuXHJcbiAgZUJ1dHRvbi5hZGRFdmVudExpc3RlbmVyKCdjbGljaycsICgpID0+IHtcclxuICAgIHBhcmFtcy5jb250ZXh0LmNvbXBvbmVudFBhcmVudC5ncmlkRXZlbnRDYWxsKHBhcmFtcy5jb2xEZWYsIHBhcmFtcy5kYXRhLCAnY2xpY2snKTtcclxuICB9KTtcclxuXHJcbiAgcmV0dXJuIGVEaXY7XHJcbn1cclxuXHJcblxyXG5cclxuZnVuY3Rpb24gYnVpbGRDb2x1bW5TdGF0ZShvcmlnaW5hbENvbHVtblN0YXRlLCBjb2x1bW5TdGF0ZSwgc29ydFN0YXRlKSB7XHJcbiAgbGV0IGNvbERlZiA9IEltbXV0YWJsZS5MaXN0KFtdKTtcclxuICBmb3IgKGxldCBpID0gMDsgaSA8IGNvbHVtblN0YXRlLmxlbmd0aDsgaSsrKSB7XHJcbiAgICBjb25zdCBjb2x1bW4gPSBvcmlnaW5hbENvbHVtblN0YXRlLmZpbHRlcih4ID0+IHguZmllbGQgPT09IGNvbHVtblN0YXRlW2ldLmNvbElkKVswXTtcclxuICAgIGlmIChjb2x1bW4pIHtcclxuICAgICAgY29sRGVmID0gY29sRGVmLnB1c2goe1xyXG4gICAgICAgIGNvbElkOiBjb2x1bW5TdGF0ZVtpXS5jb2xJZCxcclxuICAgICAgICBoZWFkZXJOYW1lOiBjb2x1bW4uaGVhZGVyTmFtZSA/IGNvbHVtbi5oZWFkZXJOYW1lLnJlcGxhY2UoJzonLCAnJykgOiAnJyxcclxuICAgICAgICBmaWVsZDogY29sdW1uU3RhdGVbaV0uY29sSWQsXHJcbiAgICAgICAgbWluV2lkdGg6IGNvbHVtbi5taW5XaWR0aCxcclxuICAgICAgICB3aWR0aDogY29sdW1uU3RhdGVbaV0ud2lkdGgsXHJcbiAgICAgICAgZmlsdGVyOiBjb2x1bW4uZmlsdGVyLFxyXG4gICAgICAgIGhpZGU6IGNvbHVtblN0YXRlW2ldLmhpZGUsXHJcbiAgICAgICAgY2VsbFJlbmRlcmVyOiBjb2x1bW4uY2VsbFJlbmRlcmVyLFxyXG4gICAgICAgIGZpbHRlclBhcmFtczogY29sdW1uLmZpbHRlclBhcmFtcyxcclxuICAgICAgICBzdXBwcmVzc0ZpbHRlcjogY29sdW1uLnN1cHByZXNzRmlsdGVyLFxyXG4gICAgICAgIHNvcnRhYmxlOiBjb2x1bW4uc29ydGFibGUsXHJcbiAgICAgICAgYXV0b0hlaWdodDogY29sdW1uLmF1dG9IZWlnaHQsXHJcbiAgICAgICAgY2VsbENsYXNzOiBjb2x1bW4uY2VsbENsYXNzLFxyXG4gICAgICAgIGRyYWdnYWJsZTogY29sdW1uLmRyYWdnYWJsZSxcclxuICAgICAgICByZXNpemVhYmxlOiBjb2x1bW4ucmVzaXplYWJsZSxcclxuICAgICAgICBwaW5uZWQ6IGNvbHVtblN0YXRlW2ldLnBpbm5lZFxyXG4gICAgICB9KTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJldHVybiBjb2xEZWY7XHJcbn1cclxuXHJcbmZ1bmN0aW9uIGV4cG9ydFRvQ29sdW1uKHBhcmFtcykge1xyXG4gIGlmIChwYXJhbXMuY29sdW1uLmNvbERlZi5leHBvcnRUb0NvbCkge1xyXG4gICAgbGV0IHZhbCA9ICcnO1xyXG4gICAgcGFyYW1zLmNvbHVtbi5jb2xEZWYuZXhwb3J0VG9Db2wuZm9yRWFjaCgoY29sdW1uKSA9PiB7XHJcbiAgICAgIHZhbCArPSBwYXJhbXMubm9kZS5kYXRhW2NvbHVtbi5uYW1lXSA/IHBhcmFtcy5ub2RlLmRhdGFbY29sdW1uLm5hbWVdIDogJyc7XHJcbiAgICB9KTtcclxuICAgIHJldHVybiB2YWw7XHJcbiAgfSBlbHNlIHtcclxuICAgIHJldHVybiBwYXJhbXMudmFsdWU7XHJcbiAgfVxyXG59XHJcblxyXG5mdW5jdGlvbiBpc0ZpcnN0Q29sdW1uKHBhcmFtcykge1xyXG4gIGNvbnN0IGRpc3BsYXllZENvbHVtbnMgPSBwYXJhbXMuY29sdW1uQXBpLmdldEFsbERpc3BsYXllZENvbHVtbnMoKTtcclxuICBjb25zdCB0aGlzSXNGaXJzdENvbHVtbiA9IGRpc3BsYXllZENvbHVtbnNbMF0gPT09IHBhcmFtcy5jb2x1bW47XHJcbiAgcmV0dXJuIHRoaXNJc0ZpcnN0Q29sdW1uO1xyXG59XHJcblxyXG5cclxuZnVuY3Rpb24gcmVtb3ZlVVJMUGFyYW1ldGVyKHVybCwgcGFyYW1ldGVyKSB7XHJcbiAgLy9wcmVmZXIgdG8gdXNlIGwuc2VhcmNoIGlmIHlvdSBoYXZlIGEgbG9jYXRpb24vbGluayBvYmplY3RcclxuICB2YXIgdXJscGFydHMgPSB1cmwuc3BsaXQoJz8nKTtcclxuICBpZiAodXJscGFydHMubGVuZ3RoID49IDIpIHtcclxuXHJcbiAgICB2YXIgcHJlZml4ID0gZW5jb2RlVVJJQ29tcG9uZW50KHBhcmFtZXRlcikgKyAnPSc7XHJcbiAgICB2YXIgcGFycyA9IHVybHBhcnRzWzFdLnNwbGl0KC9bJjtdL2cpO1xyXG5cclxuICAgIC8vcmV2ZXJzZSBpdGVyYXRpb24gYXMgbWF5IGJlIGRlc3RydWN0aXZlXHJcbiAgICBmb3IgKHZhciBpID0gcGFycy5sZW5ndGg7IGktLSA+IDA7KSB7XHJcbiAgICAgIC8vaWRpb20gZm9yIHN0cmluZy5zdGFydHNXaXRoXHJcbiAgICAgIGlmIChwYXJzW2ldLmxhc3RJbmRleE9mKHByZWZpeCwgMCkgIT09IC0xKSB7XHJcbiAgICAgICAgcGFycy5zcGxpY2UoaSwgMSk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICB1cmwgPSB1cmxwYXJ0c1swXSArICc/JyArIHBhcnMuam9pbignJicpO1xyXG4gICAgcmV0dXJuIHVybDtcclxuICB9IGVsc2Uge1xyXG4gICAgcmV0dXJuIHVybDtcclxuICB9XHJcbn1cclxuIl19