/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-resultable/table.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
/**
 * @license
 * Copyright Google LLC All Rights Reserved.
 *
 * Use of this source code is governed by an MIT-style license that can be
 * found in the LICENSE file at https://angular.io/license
 */
import { Directionality } from '@angular/cdk/bidi';
import { DataSource, isDataSource } from '@angular/cdk/collections';
import { DOCUMENT } from '@angular/common';
import { Attribute, ChangeDetectionStrategy, ChangeDetectorRef, Component, ContentChildren, Directive, ElementRef, EmbeddedViewRef, Inject, Input, isDevMode, IterableDiffers, Optional, QueryList, ViewChild, ViewContainerRef, ViewEncapsulation, ComponentFactoryResolver } from '@angular/core';
import { BehaviorSubject, of as observableOf, Subject, isObservable, } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { DxcCellOutlet } from './row';
import { getTableUnknownDataSourceError } from './table-errors';
import { DXC_RESULTSET_TABLE } from './tokens';
import { DxcHeaderRowComponent } from './components/dxc-header-row/dxc-header-row.component';
import { DxcRowComponent } from './components/dxc-row/dxc-row.component';
import { DxcColumnDef } from './directives/dxc-column-def.directive';
import { PaginationService } from './services/pagination.service';
import { SortService } from './services/sort.service';
import { coerceArray } from '@angular/cdk/coercion';
import { HostBinding } from '@angular/core';
/**
 * Interface used to provide an outlet for rows to be inserted into.
 * @record
 */
export function RowOutlet() { }
if (false) {
    /** @type {?} */
    RowOutlet.prototype.viewContainer;
}
/**
 * Provides a handle for the table to grab the view container's ng-container to insert data rows.
 * \@docs-private
 */
var HeaderOutlet = /** @class */ (function () {
    function HeaderOutlet(viewContainer, elementRef) {
        this.viewContainer = viewContainer;
        this.elementRef = elementRef;
    }
    HeaderOutlet.decorators = [
        { type: Directive, args: [{ selector: '[headerOutlet]' },] }
    ];
    /** @nocollapse */
    HeaderOutlet.ctorParameters = function () { return [
        { type: ViewContainerRef },
        { type: ElementRef }
    ]; };
    return HeaderOutlet;
}());
export { HeaderOutlet };
if (false) {
    /** @type {?} */
    HeaderOutlet.prototype.viewContainer;
    /** @type {?} */
    HeaderOutlet.prototype.elementRef;
}
/**
 * Provides a handle for the table to grab the view container's ng-container to insert data rows.
 * \@docs-private
 */
var DataRowOutlet = /** @class */ (function () {
    function DataRowOutlet(viewContainer, elementRef) {
        this.viewContainer = viewContainer;
        this.elementRef = elementRef;
    }
    DataRowOutlet.decorators = [
        { type: Directive, args: [{ selector: '[rowOutlet]' },] }
    ];
    /** @nocollapse */
    DataRowOutlet.ctorParameters = function () { return [
        { type: ViewContainerRef },
        { type: ElementRef }
    ]; };
    return DataRowOutlet;
}());
export { DataRowOutlet };
if (false) {
    /** @type {?} */
    DataRowOutlet.prototype.viewContainer;
    /** @type {?} */
    DataRowOutlet.prototype.elementRef;
}
/**
 * Interface used to conveniently type the possible context interfaces for the render row.
 * \@docs-private
 * @record
 * @template T
 */
export function RowContext() { }
/**
 * Class used to conveniently type the embedded view ref for rows with a context.
 * \@docs-private
 * @abstract
 * @template T
 */
var /**
 * Class used to conveniently type the embedded view ref for rows with a context.
 * \@docs-private
 * @abstract
 * @template T
 */
RowViewRef = /** @class */ (function (_super) {
    tslib_1.__extends(RowViewRef, _super);
    function RowViewRef() {
        return _super !== null && _super.apply(this, arguments) || this;
    }
    return RowViewRef;
}(EmbeddedViewRef));
/**
 * Set of properties that represents the identity of a single rendered row.
 *
 * When the table needs to determine the list of rows to render, it will do so by iterating through
 * each data object and evaluating its list of row templates to display (when multiTemplateDataRows
 * is false, there is only one template per data object). For each pair of data object and row
 * template, a `RenderRow` is added to the list of rows to render. If the data object and row
 * template pair has already been rendered, the previously used `RenderRow` is added; else a new
 * `RenderRow` is * created. Once the list is complete and all data objects have been itereated
 * through, a diff is performed to determine the changes that need to be made to the rendered rows.
 *
 * \@docs-private
 * @record
 * @template T
 */
export function RenderRow() { }
if (false) {
    /** @type {?} */
    RenderRow.prototype.data;
    /** @type {?} */
    RenderRow.prototype.dataIndex;
    /** @type {?} */
    RenderRow.prototype.rowDef;
}
/**
 * @record
 */
export function Columns() { }
if (false) {
    /** @type {?} */
    Columns.prototype.columns;
    /** @type {?} */
    Columns.prototype.labels;
}
/**
 * The table template that can be used by the mat-table. Should not be used outside of the
 * material library.
 * \@docs-private
 * @type {?}
 */
export var CDK_TABLE_TEMPLATE = "\n    <dxc-table [margin]=\"margin\">\n      <ng-container headerOutlet></ng-container>\n      <ng-container rowOutlet></ng-container>\n    </dxc-table>\n\n    <dxc-paginator *ngIf=\"totalItems !== null\"\n      [totalItems]=\"totalItems\"\n      [itemsPerPage]=\"itemsPerPage\"\n      [currentPage]=\"page\"\n      (nextFunction)=\"navigate($event, 'next')\"\n      (prevFunction)=\"navigate($event, 'prev')\"\n      (firstFunction)=\"navigate($event, 'first')\"\n      (lastFunction)=\"navigate($event, 'last')\"\n    ></dxc-paginator>\n\n\n";
/**
 * A data table that can render a header row, data rows, and a footer row.
 * Uses the dataSource input to determine the data to be rendered. The data can be provided either
 * as a data array, an Observable stream that emits the data array to render, or a DataSource with a
 * connect function that will return an Observable stream that emits the data array to render.
 * @template T
 */
var DxcResultTable = /** @class */ (function () {
    function DxcResultTable(_differs, _changeDetectorRef, _elementRef, role, _dir, _document, resolver, paginationService, sortService) {
        this._differs = _differs;
        this._changeDetectorRef = _changeDetectorRef;
        this._elementRef = _elementRef;
        this._dir = _dir;
        this.resolver = resolver;
        this.paginationService = paginationService;
        this.sortService = sortService;
        this.itemsPerPage = 5;
        this.collectionData = new BehaviorSubject([]);
        this.displayedColumns = [];
        this.totalItems = 0;
        this.page = 1;
        /**
         * List of ordering directives.
         */
        this._allOrderingRefs = [];
        /**
         * Subject that emits when the component has been destroyed.
         */
        this._onDestroy = new Subject();
        /**
         * Map of all the user's defined columns (header, data, and footer cell template) identified by
         * name. Collection populated by the column definitions gathered by `ContentChildren` as well as
         * any custom column definitions added to `_customColumnDefs`.
         */
        this._columnDefsByName = new Map();
        /**
         * Column definitions that were defined outside of the direct content children of the table.
         * These will be defined when, e.g., creating a wrapper around the cdkTable that has
         * column definitions as *its* content child.
         */
        this._customColumnDefs = new Set();
        /**
         * Cache of the latest rendered `RenderRow` objects as a map for easy retrieval when constructing
         * a new list of `RenderRow` objects for rendering rows. Since the new list is constructed with
         * the cached `RenderRow` objects when possible, the row identity is preserved when the data
         * and row template matches, which allows the `IterableDiffer` to check rows by reference
         * and understand which rows are added/moved/removed.
         *
         * Implemented as a map of maps where the first key is the `data: T` object and the second is the
         * `CdkRowDef<T>` object. With the two keys, the cache points to a `RenderRow<T>` object that
         * contains an array of created pairs. The array is necessary to handle cases where the data
         * array contains multiple duplicate data objects and each instantiated `RenderRow` must be
         * stored.
         */
        this._cachedRenderRowsMap = new Map();
        // TODO(andrewseguin): Remove max value as the end index
        //   and instead calculate the view on init and scroll.
        /**
         * Stream containing the latest information on what rows are being displayed on screen.
         * Can be used by the data source to as a heuristic of what data should be provided.
         *
         * \@docs-private
         */
        this.viewChange = new BehaviorSubject({ start: 0, end: Number.MAX_VALUE });
        if (!role) {
            this._elementRef.nativeElement.setAttribute('role', 'grid');
        }
        this._document = _document;
        this._isNativeHtmlTable = this._elementRef.nativeElement.nodeName === 'TABLE';
        this.setClassName();
    }
    Object.defineProperty(DxcResultTable.prototype, "collectionResource", {
        get: /**
         * @return {?}
         */
        function () { return this._collectionResource; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._collectionResource = coerceArray(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DxcResultTable.prototype, "trackBy", {
        /**
         * Tracking function that will be used to check the differences in data changes. Used similarly
         * to `ngFor` `trackBy` function. Optimize row operations by identifying a row based on its data
         * relative to the function to know if a row should be added/removed/moved.
         * Accepts a function that takes two parameters, `index` and `item`.
         */
        get: /**
         * Tracking function that will be used to check the differences in data changes. Used similarly
         * to `ngFor` `trackBy` function. Optimize row operations by identifying a row based on its data
         * relative to the function to know if a row should be added/removed/moved.
         * Accepts a function that takes two parameters, `index` and `item`.
         * @return {?}
         */
        function () {
            return this._trackByFn;
        },
        set: /**
         * @param {?} fn
         * @return {?}
         */
        function (fn) {
            if (isDevMode() && fn != null && typeof fn !== 'function' && (/** @type {?} */ (console)) &&
                (/** @type {?} */ (console.warn))) {
                console.warn("trackBy must be a function, but received " + JSON.stringify(fn) + ".");
            }
            this._trackByFn = fn;
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    DxcResultTable.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        var _this = this;
        this.collectionData.next(this.collectionResource.slice(0, this.itemsPerPage));
        this.dataSource = new TableDataSource(this.collectionData);
        this.totalItems = this.collectionResource.length;
        if (this._isNativeHtmlTable) {
            this._applyNativeTableSections();
        }
        // Set up the trackBy function so that it uses the `RenderRow` as its identity by default. If
        // the user has provided a custom trackBy, return the result of that function as evaluated
        // with the values of the `RenderRow`'s data and index.
        this._dataDiffer = this._differs.find([]).create((/**
         * @param {?} _i
         * @param {?} dataRow
         * @return {?}
         */
        function (_i, dataRow) {
            return _this.trackBy ? _this.trackBy(dataRow.dataIndex, dataRow.data) : dataRow;
        }));
    };
    /**
     * @return {?}
     */
    DxcResultTable.prototype.ngAfterContentChecked = /**
     * @return {?}
     */
    function () {
        // Cache the row and column definitions gathered by ContentChildren and programmatic injection.
        //this._cacheRowDefs();
        this._cacheColumnDefs();
        // Render updates if the list of columns have been changed for the header, row, or footer defs.
        // If there is a data source and row definitions, connect to the data source unless a
        // connection has already been made.
        if (this.dataSource && !this._renderChangeSubscription) {
            this._observeRenderChanges();
        }
    };
    /**
     * @return {?}
     */
    DxcResultTable.prototype.ngOnDestroy = /**
     * @return {?}
     */
    function () {
        this._headerOutlet.viewContainer.clear();
        this._rowOutlet.viewContainer.clear();
        this._cachedRenderRowsMap.clear();
        this._onDestroy.next();
        this._onDestroy.complete();
        if (isDataSource(this.dataSource)) {
            this.dataSource.disconnect(this);
        }
    };
    /**
     * @return {?}
     */
    DxcResultTable.prototype.renderHeaders = /**
     * @return {?}
     */
    function () {
        var _this = this;
        this._headerOutlet.viewContainer.clear();
        if (this._columnDefsByName !== null) {
            this._columnDefsByName.forEach((/**
             * @param {?} value
             * @param {?} key
             * @return {?}
             */
            function (value, key) {
                /** @type {?} */
                var factory = _this.resolver.resolveComponentFactory(DxcHeaderRowComponent);
                /** @type {?} */
                var viewRef = _this._headerOutlet.viewContainer.createComponent(factory);
                viewRef.instance.columnName = key;
                viewRef.instance.isSortable = value._isSortable; //Save if header is sortable in the created component
                viewRef.instance.state = _this.getMapStateHeaders().get(key); //Get header's current state for sorting and save it in the created component
                viewRef.instance.parentClassName = _this.className; // just in case there ar more tables in the page
                if (!_this.displayedColumns.includes(key)) {
                    _this.displayedColumns.push(key);
                }
            }));
        }
    };
    /**
     * Renders rows based on the table's latest set of data, which was either provided directly as an
     * input or retrieved through an Observable stream (directly or from a DataSource).
     * Checks for differences in the data since the last diff to perform only the necessary
     * changes (add/remove/move rows).
     *
     * If the table's data source is a DataSource or Observable, this will be invoked automatically
     * each time the provided Observable stream emits a new data array. Otherwise if your data is
     * an array, this function will need to be called to render any changes.
     */
    /**
     * Renders rows based on the table's latest set of data, which was either provided directly as an
     * input or retrieved through an Observable stream (directly or from a DataSource).
     * Checks for differences in the data since the last diff to perform only the necessary
     * changes (add/remove/move rows).
     *
     * If the table's data source is a DataSource or Observable, this will be invoked automatically
     * each time the provided Observable stream emits a new data array. Otherwise if your data is
     * an array, this function will need to be called to render any changes.
     * @return {?}
     */
    DxcResultTable.prototype.renderRows = /**
     * Renders rows based on the table's latest set of data, which was either provided directly as an
     * input or retrieved through an Observable stream (directly or from a DataSource).
     * Checks for differences in the data since the last diff to perform only the necessary
     * changes (add/remove/move rows).
     *
     * If the table's data source is a DataSource or Observable, this will be invoked automatically
     * each time the provided Observable stream emits a new data array. Otherwise if your data is
     * an array, this function will need to be called to render any changes.
     * @return {?}
     */
    function () {
        var _this = this;
        this._renderRows = this._getAllRenderRows();
        /** @type {?} */
        var changes = this._dataDiffer.diff(this._renderRows);
        if (!changes) {
            return;
        }
        /** @type {?} */
        var viewContainer = this._rowOutlet.viewContainer;
        changes.forEachOperation((/**
         * @param {?} record
         * @param {?} prevIndex
         * @param {?} currentIndex
         * @return {?}
         */
        function (record, prevIndex, currentIndex) {
            if (record.previousIndex == null) {
                _this._insertRow(record.item, (/** @type {?} */ (currentIndex)));
            }
            else if (currentIndex == null) {
                viewContainer.remove((/** @type {?} */ (prevIndex)));
            }
            else {
                /** @type {?} */
                var view = (/** @type {?} */ (viewContainer.get((/** @type {?} */ (prevIndex)))));
                viewContainer.move((/** @type {?} */ (view)), currentIndex);
            }
        }));
        // Update the meta context of a row's context data (index, count, first, last, ...)
        this._updateRowIndexContext();
        // Update rows that did not get added/removed/moved but may have had their identity changed,
        // e.g. if trackBy matched data on some property but the actual data reference changed.
        changes.forEachIdentityChange((/**
         * @param {?} record
         * @return {?}
         */
        function (record) {
            /** @type {?} */
            var rowView = (/** @type {?} */ (viewContainer.get((/** @type {?} */ (record.currentIndex)))));
            rowView.context.$implicit = record.item.data;
        }));
    };
    /**
     * Get the list of RenderRow objects to render according to the current list of data and defined
     * row definitions. If the previous list already contained a particular pair, it should be reused
     * so that the differ equates their references.
     */
    /**
     * Get the list of RenderRow objects to render according to the current list of data and defined
     * row definitions. If the previous list already contained a particular pair, it should be reused
     * so that the differ equates their references.
     * @private
     * @return {?}
     */
    DxcResultTable.prototype._getAllRenderRows = /**
     * Get the list of RenderRow objects to render according to the current list of data and defined
     * row definitions. If the previous list already contained a particular pair, it should be reused
     * so that the differ equates their references.
     * @private
     * @return {?}
     */
    function () {
        /** @type {?} */
        var renderRows = [];
        // Store the cache and create a new one. Any re-used RenderRow objects will be moved into the
        // new cache while unused ones can be picked up by garbage collection.
        /** @type {?} */
        var prevCachedRenderRows = this._cachedRenderRowsMap;
        this._cachedRenderRowsMap = new Map();
        // For each data object, get the list of rows that should be rendered, represented by the
        // respective `RenderRow` object which is the pair of `data` and `CdkRowDef`.
        for (var i = 0; i < this._data.length; i++) {
            /** @type {?} */
            var data = this._data[i];
            /** @type {?} */
            var renderRowsForData = this._getRenderRowsForData(data, i, prevCachedRenderRows.get(data));
            if (!this._cachedRenderRowsMap.has(data)) {
                this._cachedRenderRowsMap.set(data, new WeakMap());
            }
            for (var j = 0; j < renderRowsForData.length; j++) {
                /** @type {?} */
                var renderRow = renderRowsForData[j];
                /** @type {?} */
                var cache = (/** @type {?} */ (this._cachedRenderRowsMap.get(renderRow.data)));
                if (cache.has(renderRow.data)) {
                    (/** @type {?} */ (cache.get(renderRow.data))).push(renderRow);
                }
                else {
                    cache.set(renderRow.data, [renderRow]);
                    renderRows.push(renderRow);
                }
            }
        }
        return renderRows;
    };
    /**
     * Gets a list of `RenderRow<T>` for the provided data object and any `DxcRowDef` objects that
     * should be rendered for this data. Reuses the cached RenderRow objects if they match the same
     * `(T, DxcRowDef)` pair.
     */
    /**
     * Gets a list of `RenderRow<T>` for the provided data object and any `DxcRowDef` objects that
     * should be rendered for this data. Reuses the cached RenderRow objects if they match the same
     * `(T, DxcRowDef)` pair.
     * @private
     * @param {?} data
     * @param {?} dataIndex
     * @param {?=} cache
     * @return {?}
     */
    DxcResultTable.prototype._getRenderRowsForData = /**
     * Gets a list of `RenderRow<T>` for the provided data object and any `DxcRowDef` objects that
     * should be rendered for this data. Reuses the cached RenderRow objects if they match the same
     * `(T, DxcRowDef)` pair.
     * @private
     * @param {?} data
     * @param {?} dataIndex
     * @param {?=} cache
     * @return {?}
     */
    function (data, dataIndex, cache) {
        return this.displayedColumns.map((/**
         * @param {?} rowDef
         * @return {?}
         */
        function (rowDef) {
            /** @type {?} */
            var cachedRenderRows = (cache && cache.has(rowDef)) ? (/** @type {?} */ (cache.get(rowDef))) : [];
            if (cachedRenderRows.length) {
                /** @type {?} */
                var dataRow = (/** @type {?} */ (cachedRenderRows.shift()));
                dataRow.dataIndex = dataIndex;
                return dataRow;
            }
            else {
                return { data: data, rowDef: rowDef, dataIndex: dataIndex };
            }
        }));
    };
    /** Update the map containing the content's column definitions. */
    /**
     * Update the map containing the content's column definitions.
     * @private
     * @return {?}
     */
    DxcResultTable.prototype._cacheColumnDefs = /**
     * Update the map containing the content's column definitions.
     * @private
     * @return {?}
     */
    function () {
        var _this = this;
        this._columnDefsByName.clear();
        /** @type {?} */
        var columnDefs = mergeArrayAndSet(this._getOwnDefs(this._contentColumnDefs), this._customColumnDefs);
        columnDefs.forEach((/**
         * @param {?} columnDef
         * @return {?}
         */
        function (columnDef) {
            // if (this._columnDefsByName.has(columnDef.name)) {
            //   throw getTableDuplicateColumnNameError(columnDef.name);
            // }
            _this._columnDefsByName.set(columnDef.name, columnDef);
        }));
    };
    /** Set up a subscription for the data provided by the data source. */
    /**
     * Set up a subscription for the data provided by the data source.
     * @private
     * @return {?}
     */
    DxcResultTable.prototype._observeRenderChanges = /**
     * Set up a subscription for the data provided by the data source.
     * @private
     * @return {?}
     */
    function () {
        var _this = this;
        // If no data source has been set, there is nothing to observe for changes.
        if (!this.dataSource) {
            return;
        }
        /** @type {?} */
        var dataStream;
        if (isDataSource(this.dataSource)) {
            dataStream = this.dataSource.connect(this);
        }
        else if (isObservable(this.dataSource)) {
            dataStream = this.dataSource;
        }
        else if (Array.isArray(this.dataSource)) {
            dataStream = observableOf(this.dataSource);
        }
        if (dataStream === undefined) {
            throw getTableUnknownDataSourceError();
        }
        this._renderChangeSubscription = dataStream.pipe(takeUntil(this._onDestroy)).subscribe((/**
         * @param {?} data
         * @return {?}
         */
        function (data) {
            _this._data = data || [];
            _this.renderHeaders();
            _this.renderRows();
        }));
    };
    /**
     * Create the embedded view for the data row template and place it in the correct index location
     * within the data row view container.
     */
    /**
     * Create the embedded view for the data row template and place it in the correct index location
     * within the data row view container.
     * @private
     * @param {?} renderRow
     * @param {?} renderIndex
     * @return {?}
     */
    DxcResultTable.prototype._insertRow = /**
     * Create the embedded view for the data row template and place it in the correct index location
     * within the data row view container.
     * @private
     * @param {?} renderRow
     * @param {?} renderIndex
     * @return {?}
     */
    function (renderRow, renderIndex) {
        /** @type {?} */
        var context = { $implicit: renderRow.data };
        this._renderRow(this._rowOutlet, renderRow, renderIndex, context);
    };
    /**
     * Creates a new row template in the outlet and fills it with the set of cell templates.
     * Optionally takes a context to provide to the row and cells, as well as an optional index
     * of where to place the new row template in the outlet.
     */
    /**
     * Creates a new row template in the outlet and fills it with the set of cell templates.
     * Optionally takes a context to provide to the row and cells, as well as an optional index
     * of where to place the new row template in the outlet.
     * @private
     * @param {?} outlet
     * @param {?} renderRow
     * @param {?} index
     * @param {?=} context
     * @return {?}
     */
    DxcResultTable.prototype._renderRow = /**
     * Creates a new row template in the outlet and fills it with the set of cell templates.
     * Optionally takes a context to provide to the row and cells, as well as an optional index
     * of where to place the new row template in the outlet.
     * @private
     * @param {?} outlet
     * @param {?} renderRow
     * @param {?} index
     * @param {?=} context
     * @return {?}
     */
    function (outlet, renderRow, index, context) {
        var e_1, _a;
        if (context === void 0) { context = {}; }
        // TODO(andrewseguin): enforce that one outlet was instantiated from createEmbeddedView
        /** @type {?} */
        var factory = this.resolver.resolveComponentFactory(DxcRowComponent);
        outlet.viewContainer.createComponent(factory, index);
        try {
            //outlet.viewContainer.createEmbeddedView(this.cdkRow.template, context, index);
            for (var _b = tslib_1.__values(this._getCellTemplates(renderRow)), _c = _b.next(); !_c.done; _c = _b.next()) {
                var cellTemplate = _c.value;
                if (DxcCellOutlet.mostRecentCellOutlet) {
                    DxcCellOutlet.mostRecentCellOutlet._viewContainer.createEmbeddedView(cellTemplate, context);
                }
            }
        }
        catch (e_1_1) { e_1 = { error: e_1_1 }; }
        finally {
            try {
                if (_c && !_c.done && (_a = _b.return)) _a.call(_b);
            }
            finally { if (e_1) throw e_1.error; }
        }
        this._changeDetectorRef.markForCheck();
    };
    /**
     * Updates the index-related context for each row to reflect any changes in the index of the rows,
     * e.g. first/last/even/odd.
     */
    /**
     * Updates the index-related context for each row to reflect any changes in the index of the rows,
     * e.g. first/last/even/odd.
     * @private
     * @return {?}
     */
    DxcResultTable.prototype._updateRowIndexContext = /**
     * Updates the index-related context for each row to reflect any changes in the index of the rows,
     * e.g. first/last/even/odd.
     * @private
     * @return {?}
     */
    function () {
        /** @type {?} */
        var viewContainer = this._rowOutlet.viewContainer;
        for (var renderIndex = 0, count = viewContainer.length; renderIndex < count; renderIndex++) {
            /** @type {?} */
            var viewRef = (/** @type {?} */ (viewContainer.get(renderIndex)));
            /** @type {?} */
            var context = (/** @type {?} */ (viewRef.context));
            context.count = count;
            context.first = renderIndex === 0;
            context.last = renderIndex === count - 1;
            context.even = renderIndex % 2 === 0;
            context.odd = !context.even;
            context.index = this._renderRows[renderIndex].dataIndex;
        }
    };
    /** Gets the column definitions for the provided row def. */
    /**
     * Gets the column definitions for the provided row def.
     * @private
     * @param {?} rowDef
     * @return {?}
     */
    DxcResultTable.prototype._getCellTemplates = /**
     * Gets the column definitions for the provided row def.
     * @private
     * @param {?} rowDef
     * @return {?}
     */
    function (rowDef) {
        var _this = this;
        if (!rowDef || !this.displayedColumns) {
            return [];
        }
        return Array.from(this.displayedColumns, (/**
         * @param {?} columnId
         * @return {?}
         */
        function (columnId) {
            /** @type {?} */
            var column = _this._columnDefsByName.get(columnId);
            return column.cell.template;
        }));
    };
    /** Adds native table sections (e.g. tbody) and moves the row outlets into them. */
    /**
     * Adds native table sections (e.g. tbody) and moves the row outlets into them.
     * @private
     * @return {?}
     */
    DxcResultTable.prototype._applyNativeTableSections = /**
     * Adds native table sections (e.g. tbody) and moves the row outlets into them.
     * @private
     * @return {?}
     */
    function () {
        var e_2, _a;
        /** @type {?} */
        var documentFragment = this._document.createDocumentFragment();
        /** @type {?} */
        var sections = [
            // {tag: 'thead', outlet: this._headerRowOutlet},
            { tag: 'tbody', outlet: this._rowOutlet }
        ];
        try {
            for (var sections_1 = tslib_1.__values(sections), sections_1_1 = sections_1.next(); !sections_1_1.done; sections_1_1 = sections_1.next()) {
                var section = sections_1_1.value;
                /** @type {?} */
                var element = this._document.createElement(section.tag);
                element.setAttribute('role', 'rowgroup');
                element.appendChild(section.outlet.elementRef.nativeElement);
                documentFragment.appendChild(element);
            }
        }
        catch (e_2_1) { e_2 = { error: e_2_1 }; }
        finally {
            try {
                if (sections_1_1 && !sections_1_1.done && (_a = sections_1.return)) _a.call(sections_1);
            }
            finally { if (e_2) throw e_2.error; }
        }
        // Use a DocumentFragment so we don't hit the DOM on each iteration.
        this._elementRef.nativeElement.appendChild(documentFragment);
    };
    /** Filters definitions that belong to this table from a QueryList. */
    /**
     * Filters definitions that belong to this table from a QueryList.
     * @private
     * @template I
     * @param {?} items
     * @return {?}
     */
    DxcResultTable.prototype._getOwnDefs = /**
     * Filters definitions that belong to this table from a QueryList.
     * @private
     * @template I
     * @param {?} items
     * @return {?}
     */
    function (items) {
        var _this = this;
        return items.filter((/**
         * @param {?} item
         * @return {?}
         */
        function (item) { return !item._table || item._table === _this; }));
    };
    /** Calculate pagination for the data displayed in the table after click event */
    /**
     * Calculate pagination for the data displayed in the table after click event
     * @param {?} page
     * @param {?} operation
     * @return {?}
     */
    DxcResultTable.prototype.navigate = /**
     * Calculate pagination for the data displayed in the table after click event
     * @param {?} page
     * @param {?} operation
     * @return {?}
     */
    function (page, operation) {
        var _this = this;
        this.page = page;
        this.paginationService.calculatePagination(this.page, this.itemsPerPage, (/**
         * @param {?} parameters
         * @return {?}
         */
        function (parameters) {
            _this.collectionData.next(_this.collectionResource.slice(parameters.start, parameters.end));
        }));
    };
    /** Set to default others header's states if they are different to default state ("up" or "down"). */
    /**
     * Set to default others header's states if they are different to default state ("up" or "down").
     * @param {?} actualIdHeader
     * @return {?}
     */
    DxcResultTable.prototype.removeOtherSorts = /**
     * Set to default others header's states if they are different to default state ("up" or "down").
     * @param {?} actualIdHeader
     * @return {?}
     */
    function (actualIdHeader) {
        var _this = this;
        this._allOrderingRefs.forEach((/**
         * @param {?} element
         * @return {?}
         */
        function (element) {
            /** @type {?} */
            var nativeElement = element.elementRef.nativeElement;
            if (actualIdHeader != nativeElement.id) {
                /** @type {?} */
                var stateElement = nativeElement.getAttribute("state");
                if (stateElement === "up" || stateElement === "down") {
                    _this.sortService.removeOtherSortings(nativeElement.id);
                }
            }
        }));
    };
    /**
     * @return {?}
     */
    DxcResultTable.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        this.setDefaultStateHeaders();
    };
    /** Set to default all headers that are sortable. */
    /**
     * Set to default all headers that are sortable.
     * @return {?}
     */
    DxcResultTable.prototype.setDefaultStateHeaders = /**
     * Set to default all headers that are sortable.
     * @return {?}
     */
    function () {
        var _this = this;
        this._allOrderingRefs.forEach((/**
         * @param {?} element
         * @return {?}
         */
        function (element) {
            /** @type {?} */
            var id = element.elementRef.nativeElement.id;
            /** @type {?} */
            var columnName = id.split("-")[1];
            _this.sortService.mapStatesHeaders.set(columnName, "default");
        }));
    };
    /** Register all ordering directives references. */
    /**
     * Register all ordering directives references.
     * @param {?} ref
     * @return {?}
     */
    DxcResultTable.prototype.registerOrderingRef = /**
     * Register all ordering directives references.
     * @param {?} ref
     * @return {?}
     */
    function (ref) {
        this._allOrderingRefs.push(ref);
    };
    /** Sort row elements from given column depending on given state. */
    /**
     * Sort row elements from given column depending on given state.
     * @param {?} columnName
     * @param {?} state
     * @return {?}
     */
    DxcResultTable.prototype.sortCells = /**
     * Sort row elements from given column depending on given state.
     * @param {?} columnName
     * @param {?} state
     * @return {?}
     */
    function (columnName, state) {
        /** @type {?} */
        var start = this.paginationService.getCurrentStart();
        /** @type {?} */
        var end = this.paginationService.getCurrentEnd();
        /** @type {?} */
        var list;
        if (state === "up") {
            list = this.ascSort(columnName, start, end);
        }
        else if (state === "down") {
            list = this.descSort(columnName, start, end);
        }
        this.collectionData.next(list);
    };
    /** Sort row elements by ascendant */
    /**
     * Sort row elements by ascendant
     * @param {?} columnName
     * @param {?} start
     * @param {?} end
     * @return {?}
     */
    DxcResultTable.prototype.ascSort = /**
     * Sort row elements by ascendant
     * @param {?} columnName
     * @param {?} start
     * @param {?} end
     * @return {?}
     */
    function (columnName, start, end) {
        return this.sortService.getSortedList(this.collectionResource, columnName, 'asc').slice(start, end);
    };
    /** Sort row elements by descendant */
    /**
     * Sort row elements by descendant
     * @param {?} columnName
     * @param {?} start
     * @param {?} end
     * @return {?}
     */
    DxcResultTable.prototype.descSort = /**
     * Sort row elements by descendant
     * @param {?} columnName
     * @param {?} start
     * @param {?} end
     * @return {?}
     */
    function (columnName, start, end) {
        return this.sortService.getSortedList(this.collectionResource, columnName, 'desc').slice(start, end);
    };
    /** Change icon to up icon */
    /**
     * Change icon to up icon
     * @param {?} el
     * @return {?}
     */
    DxcResultTable.prototype.changeAscIcon = /**
     * Change icon to up icon
     * @param {?} el
     * @return {?}
     */
    function (el) {
        this.sortService.setAscIconSort(el);
    };
    /** Change icon to down icon */
    /**
     * Change icon to down icon
     * @param {?} el
     * @return {?}
     */
    DxcResultTable.prototype.changeDescIcon = /**
     * Change icon to down icon
     * @param {?} el
     * @return {?}
     */
    function (el) {
        this.sortService.setDescIconSort(el);
    };
    /** Change icon to default icon */
    /**
     * Change icon to default icon
     * @param {?} el
     * @return {?}
     */
    DxcResultTable.prototype.changeDefaultIcon = /**
     * Change icon to default icon
     * @param {?} el
     * @return {?}
     */
    function (el) {
        this.sortService.setDefaultIconSort(el);
    };
    /** Return map with header's states */
    /**
     * Return map with header's states
     * @return {?}
     */
    DxcResultTable.prototype.getMapStateHeaders = /**
     * Return map with header's states
     * @return {?}
     */
    function () {
        return this.sortService.mapStatesHeaders;
    };
    //It is needed to give a unique id to the resultset table
    //It is needed to give a unique id to the resultset table
    /**
     * @return {?}
     */
    DxcResultTable.prototype.setClassName = 
    //It is needed to give a unique id to the resultset table
    /**
     * @return {?}
     */
    function () {
        this.className = Math.round(Math.random() * 100000000000);
        /** @type {?} */
        var element = document.getElementsByClassName(this.className)[0];
        while (element != undefined) {
            this.className = Math.round(Math.random() * 100000000000);
            element = document.getElementsByClassName(this.className)[0];
        }
    };
    DxcResultTable.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-resultset-table, table[dxc-resultset-table]',
                    exportAs: 'dxcResultsetTable',
                    template: CDK_TABLE_TEMPLATE,
                    encapsulation: ViewEncapsulation.None,
                    // The "OnPush" status for the `MatTable` component is effectively a noop, so we are removing it.
                    // The view for `MatTable` consists entirely of templates declared in other views. As they are
                    // declared elsewhere, they are checked when their declaration points are checked.
                    // tslint:disable-next-line:validate-decorators
                    changeDetection: ChangeDetectionStrategy.Default,
                    providers: [{ provide: DXC_RESULTSET_TABLE, useExisting: DxcResultTable },
                        PaginationService, SortService]
                }] }
    ];
    /** @nocollapse */
    DxcResultTable.ctorParameters = function () { return [
        { type: IterableDiffers },
        { type: ChangeDetectorRef },
        { type: ElementRef },
        { type: String, decorators: [{ type: Attribute, args: ['role',] }] },
        { type: Directionality, decorators: [{ type: Optional }] },
        { type: undefined, decorators: [{ type: Inject, args: [DOCUMENT,] }] },
        { type: ComponentFactoryResolver },
        { type: PaginationService },
        { type: SortService }
    ]; };
    DxcResultTable.propDecorators = {
        itemsPerPage: [{ type: Input }],
        collectionResource: [{ type: Input }],
        margin: [{ type: Input }],
        className: [{ type: HostBinding, args: ["class",] }],
        trackBy: [{ type: Input }],
        _headerOutlet: [{ type: ViewChild, args: [HeaderOutlet, { static: true },] }],
        _rowOutlet: [{ type: ViewChild, args: [DataRowOutlet, { static: true },] }],
        _contentColumnDefs: [{ type: ContentChildren, args: [DxcColumnDef, { descendants: true },] }]
    };
    return DxcResultTable;
}());
export { DxcResultTable };
if (false) {
    /** @type {?} */
    DxcResultTable.prototype.itemsPerPage;
    /**
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._collectionResource;
    /** @type {?} */
    DxcResultTable.prototype.margin;
    /** @type {?} */
    DxcResultTable.prototype.collectionData;
    /** @type {?} */
    DxcResultTable.prototype.displayedColumns;
    /** @type {?} */
    DxcResultTable.prototype.totalItems;
    /** @type {?} */
    DxcResultTable.prototype.fetchStatus;
    /** @type {?} */
    DxcResultTable.prototype.page;
    /** @type {?} */
    DxcResultTable.prototype.className;
    /**
     * List of ordering directives.
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._allOrderingRefs;
    /**
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._document;
    /**
     * Latest data provided by the data source.
     * @type {?}
     * @protected
     */
    DxcResultTable.prototype._data;
    /**
     * Subject that emits when the component has been destroyed.
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._onDestroy;
    /**
     * List of the rendered rows as identified by their `RenderRow` object.
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._renderRows;
    /**
     * Subscription that listens for the data provided by the data source.
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._renderChangeSubscription;
    /**
     * Map of all the user's defined columns (header, data, and footer cell template) identified by
     * name. Collection populated by the column definitions gathered by `ContentChildren` as well as
     * any custom column definitions added to `_customColumnDefs`.
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._columnDefsByName;
    /**
     * Differ used to find the changes in the data provided by the data source.
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._dataDiffer;
    /**
     * Column definitions that were defined outside of the direct content children of the table.
     * These will be defined when, e.g., creating a wrapper around the cdkTable that has
     * column definitions as *its* content child.
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._customColumnDefs;
    /**
     * Cache of the latest rendered `RenderRow` objects as a map for easy retrieval when constructing
     * a new list of `RenderRow` objects for rendering rows. Since the new list is constructed with
     * the cached `RenderRow` objects when possible, the row identity is preserved when the data
     * and row template matches, which allows the `IterableDiffer` to check rows by reference
     * and understand which rows are added/moved/removed.
     *
     * Implemented as a map of maps where the first key is the `data: T` object and the second is the
     * `CdkRowDef<T>` object. With the two keys, the cache points to a `RenderRow<T>` object that
     * contains an array of created pairs. The array is necessary to handle cases where the data
     * array contains multiple duplicate data objects and each instantiated `RenderRow` must be
     * stored.
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._cachedRenderRowsMap;
    /**
     * Whether the table is applied to a native `<table>`.
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._isNativeHtmlTable;
    /**
     * @type {?}
     * @private
     */
    DxcResultTable.prototype._trackByFn;
    /**
     * @type {?}
     * @private
     */
    DxcResultTable.prototype.dataSource;
    /**
     * Stream containing the latest information on what rows are being displayed on screen.
     * Can be used by the data source to as a heuristic of what data should be provided.
     *
     * \@docs-private
     * @type {?}
     */
    DxcResultTable.prototype.viewChange;
    /** @type {?} */
    DxcResultTable.prototype._headerOutlet;
    /** @type {?} */
    DxcResultTable.prototype._rowOutlet;
    /**
     * The column definitions provided by the user that contain what the header, data, and footer
     * cells should render for each column.
     * @type {?}
     */
    DxcResultTable.prototype._contentColumnDefs;
    /**
     * @type {?}
     * @protected
     */
    DxcResultTable.prototype._differs;
    /**
     * @type {?}
     * @protected
     */
    DxcResultTable.prototype._changeDetectorRef;
    /**
     * @type {?}
     * @protected
     */
    DxcResultTable.prototype._elementRef;
    /**
     * @type {?}
     * @protected
     */
    DxcResultTable.prototype._dir;
    /**
     * @type {?}
     * @private
     */
    DxcResultTable.prototype.resolver;
    /**
     * @type {?}
     * @private
     */
    DxcResultTable.prototype.paginationService;
    /**
     * @type {?}
     * @private
     */
    DxcResultTable.prototype.sortService;
}
/**
 * Utility function that gets a merged list of the entries in an array and values of a Set.
 * @template T
 * @param {?} array
 * @param {?} set
 * @return {?}
 */
function mergeArrayAndSet(array, set) {
    return array.concat(Array.from(set));
}
var TableDataSource = /** @class */ (function (_super) {
    tslib_1.__extends(TableDataSource, _super);
    function TableDataSource(items) {
        var _this = _super.call(this) || this;
        /**
         * Stream of data that is provided to the table.
         */
        _this.data = new BehaviorSubject([]);
        _this.data = items;
        return _this;
    }
    /**
     * @return {?}
     */
    TableDataSource.prototype.getData = /**
     * @return {?}
     */
    function () {
        return this.data;
    };
    /** Connect function called by the table to retrieve one stream containing the data to render. */
    /**
     * Connect function called by the table to retrieve one stream containing the data to render.
     * @return {?}
     */
    TableDataSource.prototype.connect = /**
     * Connect function called by the table to retrieve one stream containing the data to render.
     * @return {?}
     */
    function () {
        return this.data;
    };
    /**
     * @return {?}
     */
    TableDataSource.prototype.disconnect = /**
     * @return {?}
     */
    function () { };
    return TableDataSource;
}(DataSource));
export { TableDataSource };
if (false) {
    /**
     * Stream of data that is provided to the table.
     * @type {?}
     */
    TableDataSource.prototype.data;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGFibGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXJlc3VsdGFibGUvdGFibGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7Ozs7OztBQU9BLE9BQU8sRUFBQyxjQUFjLEVBQUMsTUFBTSxtQkFBbUIsQ0FBQztBQUNqRCxPQUFPLEVBQW1CLFVBQVUsRUFBRSxZQUFZLEVBQUMsTUFBTSwwQkFBMEIsQ0FBQztBQUNwRixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDM0MsT0FBTyxFQUVMLFNBQVMsRUFDVCx1QkFBdUIsRUFDdkIsaUJBQWlCLEVBQ2pCLFNBQVMsRUFDVCxlQUFlLEVBQ2YsU0FBUyxFQUNULFVBQVUsRUFDVixlQUFlLEVBQ2YsTUFBTSxFQUNOLEtBQUssRUFDTCxTQUFTLEVBR1QsZUFBZSxFQUdmLFFBQVEsRUFDUixTQUFTLEVBR1QsU0FBUyxFQUNULGdCQUFnQixFQUNoQixpQkFBaUIsRUFDakIsd0JBQXdCLEVBQ3pCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFDTCxlQUFlLEVBRWYsRUFBRSxJQUFJLFlBQVksRUFDbEIsT0FBTyxFQUVQLFlBQVksR0FDYixNQUFNLE1BQU0sQ0FBQztBQUNkLE9BQU8sRUFBQyxTQUFTLEVBQUMsTUFBTSxnQkFBZ0IsQ0FBQztBQUN6QyxPQUFPLEVBQ0wsYUFBYSxFQUVkLE1BQU0sT0FBTyxDQUFDO0FBQ2YsT0FBTyxFQUNMLDhCQUE4QixFQUMvQixNQUFNLGdCQUFnQixDQUFDO0FBQ3hCLE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUMvQyxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSxzREFBc0QsQ0FBQztBQUM3RixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sd0NBQXdDLENBQUM7QUFDekUsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLHVDQUF1QyxDQUFDO0FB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O0lBQ25CLENBQUM7SUFFRCxpR0FBaUc7Ozs7O0lBQ2pHLGlDQUFPOzs7O0lBQVA7UUFDRSxPQUFPLElBQUksQ0FBQyxJQUFJLENBQUM7SUFDbkIsQ0FBQzs7OztJQUVELG9DQUFVOzs7SUFBVixjQUFjLENBQUM7SUFDakIsc0JBQUM7QUFBRCxDQUFDLEFBckJELENBQXFDLFVBQVUsR0FxQjlDOzs7Ozs7O0lBbEJDLCtCQUEwQyIsInNvdXJjZXNDb250ZW50IjpbIi8qKlxyXG4gKiBAbGljZW5zZVxyXG4gKiBDb3B5cmlnaHQgR29vZ2xlIExMQyBBbGwgUmlnaHRzIFJlc2VydmVkLlxyXG4gKlxyXG4gKiBVc2Ugb2YgdGhpcyBzb3VyY2UgY29kZSBpcyBnb3Zlcm5lZCBieSBhbiBNSVQtc3R5bGUgbGljZW5zZSB0aGF0IGNhbiBiZVxyXG4gKiBmb3VuZCBpbiB0aGUgTElDRU5TRSBmaWxlIGF0IGh0dHBzOi8vYW5ndWxhci5pby9saWNlbnNlXHJcbiAqL1xyXG5pbXBvcnQge0RpcmVjdGlvbmFsaXR5fSBmcm9tICdAYW5ndWxhci9jZGsvYmlkaSc7XHJcbmltcG9ydCB7Q29sbGVjdGlvblZpZXdlciwgRGF0YVNvdXJjZSwgaXNEYXRhU291cmNlfSBmcm9tICdAYW5ndWxhci9jZGsvY29sbGVjdGlvbnMnO1xyXG5pbXBvcnQgeyBET0NVTUVOVCB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7XHJcbiAgQWZ0ZXJDb250ZW50Q2hlY2tlZCxcclxuICBBdHRyaWJ1dGUsXHJcbiAgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWYsXHJcbiAgQ29tcG9uZW50LFxyXG4gIENvbnRlbnRDaGlsZHJlbixcclxuICBEaXJlY3RpdmUsXHJcbiAgRWxlbWVudFJlZixcclxuICBFbWJlZGRlZFZpZXdSZWYsXHJcbiAgSW5qZWN0LFxyXG4gIElucHV0LFxyXG4gIGlzRGV2TW9kZSxcclxuICBJdGVyYWJsZUNoYW5nZVJlY29yZCxcclxuICBJdGVyYWJsZURpZmZlcixcclxuICBJdGVyYWJsZURpZmZlcnMsXHJcbiAgT25EZXN0cm95LFxyXG4gIE9uSW5pdCxcclxuICBPcHRpb25hbCxcclxuICBRdWVyeUxpc3QsXHJcbiAgVGVtcGxhdGVSZWYsXHJcbiAgVHJhY2tCeUZ1bmN0aW9uLFxyXG4gIFZpZXdDaGlsZCxcclxuICBWaWV3Q29udGFpbmVyUmVmLFxyXG4gIFZpZXdFbmNhcHN1bGF0aW9uLFxyXG4gIENvbXBvbmVudEZhY3RvcnlSZXNvbHZlclxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQge1xyXG4gIEJlaGF2aW9yU3ViamVjdCxcclxuICBPYnNlcnZhYmxlLFxyXG4gIG9mIGFzIG9ic2VydmFibGVPZixcclxuICBTdWJqZWN0LFxyXG4gIFN1YnNjcmlwdGlvbixcclxuICBpc09ic2VydmFibGUsXHJcbn0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7dGFrZVVudGlsfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7XHJcbiAgRHhjQ2VsbE91dGxldCxcclxuICBEeGNDZWxsT3V0bGV0Um93Q29udGV4dFxyXG59IGZyb20gJy4vcm93JztcclxuaW1wb3J0IHtcclxuICBnZXRUYWJsZVVua25vd25EYXRhU291cmNlRXJyb3JcclxufSBmcm9tICcuL3RhYmxlLWVycm9ycyc7XHJcbmltcG9ydCB7IERYQ19SRVNVTFRTRVRfVEFCTEUgfSBmcm9tICcuL3Rva2Vucyc7XHJcbmltcG9ydCB7IER4Y0hlYWRlclJvd0NvbXBvbmVudCB9IGZyb20gJy4vY29tcG9uZW50cy9keGMtaGVhZGVyLXJvdy9keGMtaGVhZGVyLXJvdy5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBEeGNSb3dDb21wb25lbnQgfSBmcm9tICcuL2NvbXBvbmVudHMvZHhjLXJvdy9keGMtcm93LmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IER4Y0NvbHVtbkRlZiB9IGZyb20gJy4vZGlyZWN0aXZlcy9keGMtY29sdW1uLWRlZi5kaXJlY3RpdmUnO1xyXG5pbXBvcnQgeyBQYWdpbmF0aW9uU2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvcGFnaW5hdGlvbi5zZXJ2aWNlJztcclxuaW1wb3J0IHsgU29ydFNlcnZpY2UgfSBmcm9tICcuL3NlcnZpY2VzL3NvcnQuc2VydmljZSc7XHJcbmltcG9ydCB7IE9yZGVyaW5nIH0gZnJvbSAnLi9kaXJlY3RpdmVzL3NvcnRpbmcuZGlyZWN0aXZlJztcclxuaW1wb3J0IHsgY29lcmNlQXJyYXkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5pbXBvcnQgeyBIb3N0QmluZGluZyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuLyoqIEludGVyZmFjZSB1c2VkIHRvIHByb3ZpZGUgYW4gb3V0bGV0IGZvciByb3dzIHRvIGJlIGluc2VydGVkIGludG8uICovXHJcbmV4cG9ydCBpbnRlcmZhY2UgUm93T3V0bGV0IHtcclxuICB2aWV3Q29udGFpbmVyOiBWaWV3Q29udGFpbmVyUmVmO1xyXG59XHJcblxyXG4vKipcclxuICogVW5pb24gb2YgdGhlIHR5cGVzIHRoYXQgY2FuIGJlIHNldCBhcyB0aGUgZGF0YSBzb3VyY2UgZm9yIGEgYENka1RhYmxlYC5cclxuICogQGRvY3MtcHJpdmF0ZVxyXG4gKi9cclxudHlwZSBkeGNSZXN1bHRzZXRUYWJsZURhdGFTb3VyY2VJbnB1dDxUPiA9XHJcbiAgICBEYXRhU291cmNlPFQ+fE9ic2VydmFibGU8UmVhZG9ubHlBcnJheTxUPnxUW10+fFJlYWRvbmx5QXJyYXk8VD58VFtdO1xyXG5cclxuLyoqXHJcbiAqIFByb3ZpZGVzIGEgaGFuZGxlIGZvciB0aGUgdGFibGUgdG8gZ3JhYiB0aGUgdmlldyBjb250YWluZXIncyBuZy1jb250YWluZXIgdG8gaW5zZXJ0IGRhdGEgcm93cy5cclxuICogQGRvY3MtcHJpdmF0ZVxyXG4gKi9cclxuQERpcmVjdGl2ZSh7c2VsZWN0b3I6ICdbaGVhZGVyT3V0bGV0XSd9KVxyXG5leHBvcnQgY2xhc3MgSGVhZGVyT3V0bGV0IGltcGxlbWVudHMgUm93T3V0bGV0IHtcclxuICBjb25zdHJ1Y3RvcihwdWJsaWMgdmlld0NvbnRhaW5lcjogVmlld0NvbnRhaW5lclJlZiwgcHVibGljIGVsZW1lbnRSZWY6IEVsZW1lbnRSZWYpIHt9XHJcbn1cclxuXHJcblxyXG4vKipcclxuICogUHJvdmlkZXMgYSBoYW5kbGUgZm9yIHRoZSB0YWJsZSB0byBncmFiIHRoZSB2aWV3IGNvbnRhaW5lcidzIG5nLWNvbnRhaW5lciB0byBpbnNlcnQgZGF0YSByb3dzLlxyXG4gKiBAZG9jcy1wcml2YXRlXHJcbiAqL1xyXG5ARGlyZWN0aXZlKHtzZWxlY3RvcjogJ1tyb3dPdXRsZXRdJ30pXHJcbmV4cG9ydCBjbGFzcyBEYXRhUm93T3V0bGV0IGltcGxlbWVudHMgUm93T3V0bGV0IHtcclxuICBjb25zdHJ1Y3RvcihwdWJsaWMgdmlld0NvbnRhaW5lcjogVmlld0NvbnRhaW5lclJlZiwgcHVibGljIGVsZW1lbnRSZWY6IEVsZW1lbnRSZWYpIHt9XHJcbn1cclxuXHJcbi8qKlxyXG4gKiBJbnRlcmZhY2UgdXNlZCB0byBjb252ZW5pZW50bHkgdHlwZSB0aGUgcG9zc2libGUgY29udGV4dCBpbnRlcmZhY2VzIGZvciB0aGUgcmVuZGVyIHJvdy5cclxuICogQGRvY3MtcHJpdmF0ZVxyXG4gKi9cclxuZXhwb3J0IGludGVyZmFjZSBSb3dDb250ZXh0PFQ+IGV4dGVuZHMgRHhjQ2VsbE91dGxldFJvd0NvbnRleHQ8VD4ge31cclxuXHJcbi8qKlxyXG4gKiBDbGFzcyB1c2VkIHRvIGNvbnZlbmllbnRseSB0eXBlIHRoZSBlbWJlZGRlZCB2aWV3IHJlZiBmb3Igcm93cyB3aXRoIGEgY29udGV4dC5cclxuICogQGRvY3MtcHJpdmF0ZVxyXG4gKi9cclxuYWJzdHJhY3QgY2xhc3MgUm93Vmlld1JlZjxUPiBleHRlbmRzIEVtYmVkZGVkVmlld1JlZjxSb3dDb250ZXh0PFQ+PiB7fVxyXG5cclxuLyoqXHJcbiAqIFNldCBvZiBwcm9wZXJ0aWVzIHRoYXQgcmVwcmVzZW50cyB0aGUgaWRlbnRpdHkgb2YgYSBzaW5nbGUgcmVuZGVyZWQgcm93LlxyXG4gKlxyXG4gKiBXaGVuIHRoZSB0YWJsZSBuZWVkcyB0byBkZXRlcm1pbmUgdGhlIGxpc3Qgb2Ygcm93cyB0byByZW5kZXIsIGl0IHdpbGwgZG8gc28gYnkgaXRlcmF0aW5nIHRocm91Z2hcclxuICogZWFjaCBkYXRhIG9iamVjdCBhbmQgZXZhbHVhdGluZyBpdHMgbGlzdCBvZiByb3cgdGVtcGxhdGVzIHRvIGRpc3BsYXkgKHdoZW4gbXVsdGlUZW1wbGF0ZURhdGFSb3dzXHJcbiAqIGlzIGZhbHNlLCB0aGVyZSBpcyBvbmx5IG9uZSB0ZW1wbGF0ZSBwZXIgZGF0YSBvYmplY3QpLiBGb3IgZWFjaCBwYWlyIG9mIGRhdGEgb2JqZWN0IGFuZCByb3dcclxuICogdGVtcGxhdGUsIGEgYFJlbmRlclJvd2AgaXMgYWRkZWQgdG8gdGhlIGxpc3Qgb2Ygcm93cyB0byByZW5kZXIuIElmIHRoZSBkYXRhIG9iamVjdCBhbmQgcm93XHJcbiAqIHRlbXBsYXRlIHBhaXIgaGFzIGFscmVhZHkgYmVlbiByZW5kZXJlZCwgdGhlIHByZXZpb3VzbHkgdXNlZCBgUmVuZGVyUm93YCBpcyBhZGRlZDsgZWxzZSBhIG5ld1xyXG4gKiBgUmVuZGVyUm93YCBpcyAqIGNyZWF0ZWQuIE9uY2UgdGhlIGxpc3QgaXMgY29tcGxldGUgYW5kIGFsbCBkYXRhIG9iamVjdHMgaGF2ZSBiZWVuIGl0ZXJlYXRlZFxyXG4gKiB0aHJvdWdoLCBhIGRpZmYgaXMgcGVyZm9ybWVkIHRvIGRldGVybWluZSB0aGUgY2hhbmdlcyB0aGF0IG5lZWQgdG8gYmUgbWFkZSB0byB0aGUgcmVuZGVyZWQgcm93cy5cclxuICpcclxuICogQGRvY3MtcHJpdmF0ZVxyXG4gKi9cclxuZXhwb3J0IGludGVyZmFjZSBSZW5kZXJSb3c8VD4ge1xyXG4gIGRhdGE6IFQ7XHJcbiAgZGF0YUluZGV4OiBudW1iZXI7XHJcbiAgcm93RGVmOiBPYmplY3Q7XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgQ29sdW1ucyB7XHJcbiAgICBjb2x1bW5zOiBBcnJheTxzdHJpbmc+O1xyXG4gICAgbGFiZWxzOkFycmF5PHN0cmluZz47XHJcbn1cclxuLyoqXHJcbiAqIFRoZSB0YWJsZSB0ZW1wbGF0ZSB0aGF0IGNhbiBiZSB1c2VkIGJ5IHRoZSBtYXQtdGFibGUuIFNob3VsZCBub3QgYmUgdXNlZCBvdXRzaWRlIG9mIHRoZVxyXG4gKiBtYXRlcmlhbCBsaWJyYXJ5LlxyXG4gKiBAZG9jcy1wcml2YXRlXHJcbiAqL1xyXG5leHBvcnQgY29uc3QgQ0RLX1RBQkxFX1RFTVBMQVRFID1cclxuICAgIGBcclxuICAgIDxkeGMtdGFibGUgW21hcmdpbl09XCJtYXJnaW5cIj5cclxuICAgICAgPG5nLWNvbnRhaW5lciBoZWFkZXJPdXRsZXQ+PC9uZy1jb250YWluZXI+XHJcbiAgICAgIDxuZy1jb250YWluZXIgcm93T3V0bGV0PjwvbmctY29udGFpbmVyPlxyXG4gICAgPC9keGMtdGFibGU+XHJcblxyXG4gICAgPGR4Yy1wYWdpbmF0b3IgKm5nSWY9XCJ0b3RhbEl0ZW1zICE9PSBudWxsXCJcclxuICAgICAgW3RvdGFsSXRlbXNdPVwidG90YWxJdGVtc1wiXHJcbiAgICAgIFtpdGVtc1BlclBhZ2VdPVwiaXRlbXNQZXJQYWdlXCJcclxuICAgICAgW2N1cnJlbnRQYWdlXT1cInBhZ2VcIlxyXG4gICAgICAobmV4dEZ1bmN0aW9uKT1cIm5hdmlnYXRlKCRldmVudCwgJ25leHQnKVwiXHJcbiAgICAgIChwcmV2RnVuY3Rpb24pPVwibmF2aWdhdGUoJGV2ZW50LCAncHJldicpXCJcclxuICAgICAgKGZpcnN0RnVuY3Rpb24pPVwibmF2aWdhdGUoJGV2ZW50LCAnZmlyc3QnKVwiXHJcbiAgICAgIChsYXN0RnVuY3Rpb24pPVwibmF2aWdhdGUoJGV2ZW50LCAnbGFzdCcpXCJcclxuICAgID48L2R4Yy1wYWdpbmF0b3I+XHJcblxyXG5cclxuYDtcclxuLyoqXHJcbiAqIEEgZGF0YSB0YWJsZSB0aGF0IGNhbiByZW5kZXIgYSBoZWFkZXIgcm93LCBkYXRhIHJvd3MsIGFuZCBhIGZvb3RlciByb3cuXHJcbiAqIFVzZXMgdGhlIGRhdGFTb3VyY2UgaW5wdXQgdG8gZGV0ZXJtaW5lIHRoZSBkYXRhIHRvIGJlIHJlbmRlcmVkLiBUaGUgZGF0YSBjYW4gYmUgcHJvdmlkZWQgZWl0aGVyXHJcbiAqIGFzIGEgZGF0YSBhcnJheSwgYW4gT2JzZXJ2YWJsZSBzdHJlYW0gdGhhdCBlbWl0cyB0aGUgZGF0YSBhcnJheSB0byByZW5kZXIsIG9yIGEgRGF0YVNvdXJjZSB3aXRoIGFcclxuICogY29ubmVjdCBmdW5jdGlvbiB0aGF0IHdpbGwgcmV0dXJuIGFuIE9ic2VydmFibGUgc3RyZWFtIHRoYXQgZW1pdHMgdGhlIGRhdGEgYXJyYXkgdG8gcmVuZGVyLlxyXG4gKi9cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtcmVzdWx0c2V0LXRhYmxlLCB0YWJsZVtkeGMtcmVzdWx0c2V0LXRhYmxlXScsXHJcbiAgZXhwb3J0QXM6ICdkeGNSZXN1bHRzZXRUYWJsZScsXHJcbiAgdGVtcGxhdGU6IENES19UQUJMRV9URU1QTEFURSxcclxuICBlbmNhcHN1bGF0aW9uOiBWaWV3RW5jYXBzdWxhdGlvbi5Ob25lLFxyXG4gIC8vIFRoZSBcIk9uUHVzaFwiIHN0YXR1cyBmb3IgdGhlIGBNYXRUYWJsZWAgY29tcG9uZW50IGlzIGVmZmVjdGl2ZWx5IGEgbm9vcCwgc28gd2UgYXJlIHJlbW92aW5nIGl0LlxyXG4gIC8vIFRoZSB2aWV3IGZvciBgTWF0VGFibGVgIGNvbnNpc3RzIGVudGlyZWx5IG9mIHRlbXBsYXRlcyBkZWNsYXJlZCBpbiBvdGhlciB2aWV3cy4gQXMgdGhleSBhcmVcclxuICAvLyBkZWNsYXJlZCBlbHNld2hlcmUsIHRoZXkgYXJlIGNoZWNrZWQgd2hlbiB0aGVpciBkZWNsYXJhdGlvbiBwb2ludHMgYXJlIGNoZWNrZWQuXHJcbiAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOnZhbGlkYXRlLWRlY29yYXRvcnNcclxuICBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5LkRlZmF1bHQsXHJcbiAgcHJvdmlkZXJzOiBbe3Byb3ZpZGU6IERYQ19SRVNVTFRTRVRfVEFCTEUsIHVzZUV4aXN0aW5nOiBEeGNSZXN1bHRUYWJsZX0sIFxyXG4gICAgICAgICAgICAgIFBhZ2luYXRpb25TZXJ2aWNlLFNvcnRTZXJ2aWNlXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjUmVzdWx0VGFibGU8VD4gaW1wbGVtZW50cyBBZnRlckNvbnRlbnRDaGVja2VkLCBDb2xsZWN0aW9uVmlld2VyLCBPbkRlc3Ryb3ksIE9uSW5pdCB7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgaXRlbXNQZXJQYWdlOiBudW1iZXIgPSA1O1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBjb2xsZWN0aW9uUmVzb3VyY2UoKTogQXJyYXk8YW55PiB7IHJldHVybiB0aGlzLl9jb2xsZWN0aW9uUmVzb3VyY2U7IH1cclxuICBzZXQgY29sbGVjdGlvblJlc291cmNlKHZhbHVlOiBBcnJheTxhbnk+KSB7XHJcbiAgICB0aGlzLl9jb2xsZWN0aW9uUmVzb3VyY2UgPSBjb2VyY2VBcnJheSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2NvbGxlY3Rpb25SZXNvdXJjZTtcclxuXHJcbiAgQElucHV0KCkgbWFyZ2luOnN0cmluZztcclxuXHJcbiAgY29sbGVjdGlvbkRhdGE6IEJlaGF2aW9yU3ViamVjdDxBcnJheTxhbnk+PiA9IG5ldyBCZWhhdmlvclN1YmplY3QoW10pO1xyXG5cclxuICBkaXNwbGF5ZWRDb2x1bW5zOnN0cmluZ1tdID0gW107XHJcblxyXG4gIHRvdGFsSXRlbXM6TnVtYmVyID0gMDtcclxuXHJcbiAgZmV0Y2hTdGF0dXM7XHJcblxyXG4gIHBhZ2UgOiBudW1iZXIgPSAxO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIC8qKiBMaXN0IG9mIG9yZGVyaW5nIGRpcmVjdGl2ZXMuICovXHJcbiAgcHJpdmF0ZSBfYWxsT3JkZXJpbmdSZWZzOiBPcmRlcmluZ1tdID0gW107XHJcblxyXG4gIHByaXZhdGUgX2RvY3VtZW50OiBEb2N1bWVudDtcclxuXHJcbiAgLyoqIExhdGVzdCBkYXRhIHByb3ZpZGVkIGJ5IHRoZSBkYXRhIHNvdXJjZS4gKi9cclxuICBwcm90ZWN0ZWQgX2RhdGE6IFRbXXxSZWFkb25seUFycmF5PFQ+O1xyXG5cclxuICAvKiogU3ViamVjdCB0aGF0IGVtaXRzIHdoZW4gdGhlIGNvbXBvbmVudCBoYXMgYmVlbiBkZXN0cm95ZWQuICovXHJcbiAgcHJpdmF0ZSBfb25EZXN0cm95ID0gbmV3IFN1YmplY3Q8dm9pZD4oKTtcclxuXHJcbiAgLyoqIExpc3Qgb2YgdGhlIHJlbmRlcmVkIHJvd3MgYXMgaWRlbnRpZmllZCBieSB0aGVpciBgUmVuZGVyUm93YCBvYmplY3QuICovXHJcbiAgcHJpdmF0ZSBfcmVuZGVyUm93czogUmVuZGVyUm93PFQ+W107XHJcblxyXG4gIC8qKiBTdWJzY3JpcHRpb24gdGhhdCBsaXN0ZW5zIGZvciB0aGUgZGF0YSBwcm92aWRlZCBieSB0aGUgZGF0YSBzb3VyY2UuICovXHJcbiAgcHJpdmF0ZSBfcmVuZGVyQ2hhbmdlU3Vic2NyaXB0aW9uOiBTdWJzY3JpcHRpb258bnVsbDtcclxuXHJcbiAgLyoqXHJcbiAgICogTWFwIG9mIGFsbCB0aGUgdXNlcidzIGRlZmluZWQgY29sdW1ucyAoaGVhZGVyLCBkYXRhLCBhbmQgZm9vdGVyIGNlbGwgdGVtcGxhdGUpIGlkZW50aWZpZWQgYnlcclxuICAgKiBuYW1lLiBDb2xsZWN0aW9uIHBvcHVsYXRlZCBieSB0aGUgY29sdW1uIGRlZmluaXRpb25zIGdhdGhlcmVkIGJ5IGBDb250ZW50Q2hpbGRyZW5gIGFzIHdlbGwgYXNcclxuICAgKiBhbnkgY3VzdG9tIGNvbHVtbiBkZWZpbml0aW9ucyBhZGRlZCB0byBgX2N1c3RvbUNvbHVtbkRlZnNgLlxyXG4gICAqL1xyXG4gIHByaXZhdGUgX2NvbHVtbkRlZnNCeU5hbWUgPSBuZXcgTWFwPHN0cmluZywgRHhjQ29sdW1uRGVmPigpO1xyXG5cclxuICAvKipcclxuICAgKiBTZXQgb2YgYWxsIHJvdyBkZWZpbml0aW9ucyB0aGF0IGNhbiBiZSB1c2VkIGJ5IHRoaXMgdGFibGUuIFBvcHVsYXRlZCBieSB0aGUgcm93cyBnYXRoZXJlZCBieVxyXG4gICAqIHVzaW5nIGBDb250ZW50Q2hpbGRyZW5gIGFzIHdlbGwgYXMgYW55IGN1c3RvbSByb3cgZGVmaW5pdGlvbnMgYWRkZWQgdG8gYF9jdXN0b21Sb3dEZWZzYC5cclxuICAgKi9cclxuICAvL3ByaXZhdGUgX3Jvd0RlZnM6IENka1Jvd0RlZjxUPltdO1xyXG5cclxuICAvKiogRGlmZmVyIHVzZWQgdG8gZmluZCB0aGUgY2hhbmdlcyBpbiB0aGUgZGF0YSBwcm92aWRlZCBieSB0aGUgZGF0YSBzb3VyY2UuICovXHJcbiAgcHJpdmF0ZSBfZGF0YURpZmZlcjogSXRlcmFibGVEaWZmZXI8UmVuZGVyUm93PFQ+PjtcclxuXHJcbiAgLyoqXHJcbiAgICogQ29sdW1uIGRlZmluaXRpb25zIHRoYXQgd2VyZSBkZWZpbmVkIG91dHNpZGUgb2YgdGhlIGRpcmVjdCBjb250ZW50IGNoaWxkcmVuIG9mIHRoZSB0YWJsZS5cclxuICAgKiBUaGVzZSB3aWxsIGJlIGRlZmluZWQgd2hlbiwgZS5nLiwgY3JlYXRpbmcgYSB3cmFwcGVyIGFyb3VuZCB0aGUgY2RrVGFibGUgdGhhdCBoYXNcclxuICAgKiBjb2x1bW4gZGVmaW5pdGlvbnMgYXMgKml0cyogY29udGVudCBjaGlsZC5cclxuICAgKi9cclxuICBwcml2YXRlIF9jdXN0b21Db2x1bW5EZWZzID0gbmV3IFNldDxEeGNDb2x1bW5EZWY+KCk7XHJcblxyXG4gIC8qKlxyXG4gICAqIENhY2hlIG9mIHRoZSBsYXRlc3QgcmVuZGVyZWQgYFJlbmRlclJvd2Agb2JqZWN0cyBhcyBhIG1hcCBmb3IgZWFzeSByZXRyaWV2YWwgd2hlbiBjb25zdHJ1Y3RpbmdcclxuICAgKiBhIG5ldyBsaXN0IG9mIGBSZW5kZXJSb3dgIG9iamVjdHMgZm9yIHJlbmRlcmluZyByb3dzLiBTaW5jZSB0aGUgbmV3IGxpc3QgaXMgY29uc3RydWN0ZWQgd2l0aFxyXG4gICAqIHRoZSBjYWNoZWQgYFJlbmRlclJvd2Agb2JqZWN0cyB3aGVuIHBvc3NpYmxlLCB0aGUgcm93IGlkZW50aXR5IGlzIHByZXNlcnZlZCB3aGVuIHRoZSBkYXRhXHJcbiAgICogYW5kIHJvdyB0ZW1wbGF0ZSBtYXRjaGVzLCB3aGljaCBhbGxvd3MgdGhlIGBJdGVyYWJsZURpZmZlcmAgdG8gY2hlY2sgcm93cyBieSByZWZlcmVuY2VcclxuICAgKiBhbmQgdW5kZXJzdGFuZCB3aGljaCByb3dzIGFyZSBhZGRlZC9tb3ZlZC9yZW1vdmVkLlxyXG4gICAqXHJcbiAgICogSW1wbGVtZW50ZWQgYXMgYSBtYXAgb2YgbWFwcyB3aGVyZSB0aGUgZmlyc3Qga2V5IGlzIHRoZSBgZGF0YTogVGAgb2JqZWN0IGFuZCB0aGUgc2Vjb25kIGlzIHRoZVxyXG4gICAqIGBDZGtSb3dEZWY8VD5gIG9iamVjdC4gV2l0aCB0aGUgdHdvIGtleXMsIHRoZSBjYWNoZSBwb2ludHMgdG8gYSBgUmVuZGVyUm93PFQ+YCBvYmplY3QgdGhhdFxyXG4gICAqIGNvbnRhaW5zIGFuIGFycmF5IG9mIGNyZWF0ZWQgcGFpcnMuIFRoZSBhcnJheSBpcyBuZWNlc3NhcnkgdG8gaGFuZGxlIGNhc2VzIHdoZXJlIHRoZSBkYXRhXHJcbiAgICogYXJyYXkgY29udGFpbnMgbXVsdGlwbGUgZHVwbGljYXRlIGRhdGEgb2JqZWN0cyBhbmQgZWFjaCBpbnN0YW50aWF0ZWQgYFJlbmRlclJvd2AgbXVzdCBiZVxyXG4gICAqIHN0b3JlZC5cclxuICAgKi9cclxuICBwcml2YXRlIF9jYWNoZWRSZW5kZXJSb3dzTWFwID0gbmV3IE1hcDxULCBXZWFrTWFwPE9iamVjdCwgUmVuZGVyUm93PFQ+W10+PigpO1xyXG5cclxuICAvKiogV2hldGhlciB0aGUgdGFibGUgaXMgYXBwbGllZCB0byBhIG5hdGl2ZSBgPHRhYmxlPmAuICovXHJcbiAgcHJpdmF0ZSBfaXNOYXRpdmVIdG1sVGFibGU6IGJvb2xlYW47XHJcblxyXG4gIC8qKlxyXG4gICAqIFRyYWNraW5nIGZ1bmN0aW9uIHRoYXQgd2lsbCBiZSB1c2VkIHRvIGNoZWNrIHRoZSBkaWZmZXJlbmNlcyBpbiBkYXRhIGNoYW5nZXMuIFVzZWQgc2ltaWxhcmx5XHJcbiAgICogdG8gYG5nRm9yYCBgdHJhY2tCeWAgZnVuY3Rpb24uIE9wdGltaXplIHJvdyBvcGVyYXRpb25zIGJ5IGlkZW50aWZ5aW5nIGEgcm93IGJhc2VkIG9uIGl0cyBkYXRhXHJcbiAgICogcmVsYXRpdmUgdG8gdGhlIGZ1bmN0aW9uIHRvIGtub3cgaWYgYSByb3cgc2hvdWxkIGJlIGFkZGVkL3JlbW92ZWQvbW92ZWQuXHJcbiAgICogQWNjZXB0cyBhIGZ1bmN0aW9uIHRoYXQgdGFrZXMgdHdvIHBhcmFtZXRlcnMsIGBpbmRleGAgYW5kIGBpdGVtYC5cclxuICAgKi9cclxuICBASW5wdXQoKVxyXG4gIGdldCB0cmFja0J5KCk6IFRyYWNrQnlGdW5jdGlvbjxUPiB7XHJcbiAgICByZXR1cm4gdGhpcy5fdHJhY2tCeUZuO1xyXG4gIH1cclxuICBzZXQgdHJhY2tCeShmbjogVHJhY2tCeUZ1bmN0aW9uPFQ+KSB7XHJcbiAgICBpZiAoaXNEZXZNb2RlKCkgJiYgZm4gIT0gbnVsbCAmJiB0eXBlb2YgZm4gIT09ICdmdW5jdGlvbicgJiYgPGFueT5jb25zb2xlICYmXHJcbiAgICAgICAgPGFueT5jb25zb2xlLndhcm4pIHtcclxuICAgICAgY29uc29sZS53YXJuKGB0cmFja0J5IG11c3QgYmUgYSBmdW5jdGlvbiwgYnV0IHJlY2VpdmVkICR7SlNPTi5zdHJpbmdpZnkoZm4pfS5gKTtcclxuICAgIH1cclxuICAgIHRoaXMuX3RyYWNrQnlGbiA9IGZuO1xyXG4gIH1cclxuICBwcml2YXRlIF90cmFja0J5Rm46IFRyYWNrQnlGdW5jdGlvbjxUPjtcclxuXHJcbiAgcHJpdmF0ZSBkYXRhU291cmNlOiBkeGNSZXN1bHRzZXRUYWJsZURhdGFTb3VyY2VJbnB1dDxUPjtcclxuXHJcbiAgLy8gVE9ETyhhbmRyZXdzZWd1aW4pOiBSZW1vdmUgbWF4IHZhbHVlIGFzIHRoZSBlbmQgaW5kZXhcclxuICAvLyAgIGFuZCBpbnN0ZWFkIGNhbGN1bGF0ZSB0aGUgdmlldyBvbiBpbml0IGFuZCBzY3JvbGwuXHJcbiAgLyoqXHJcbiAgICogU3RyZWFtIGNvbnRhaW5pbmcgdGhlIGxhdGVzdCBpbmZvcm1hdGlvbiBvbiB3aGF0IHJvd3MgYXJlIGJlaW5nIGRpc3BsYXllZCBvbiBzY3JlZW4uXHJcbiAgICogQ2FuIGJlIHVzZWQgYnkgdGhlIGRhdGEgc291cmNlIHRvIGFzIGEgaGV1cmlzdGljIG9mIHdoYXQgZGF0YSBzaG91bGQgYmUgcHJvdmlkZWQuXHJcbiAgICpcclxuICAgKiBAZG9jcy1wcml2YXRlXHJcbiAgICovXHJcbiAgdmlld0NoYW5nZTogQmVoYXZpb3JTdWJqZWN0PHtzdGFydDogbnVtYmVyLCBlbmQ6IG51bWJlcn0+ID1cclxuICAgICAgbmV3IEJlaGF2aW9yU3ViamVjdDx7c3RhcnQ6IG51bWJlciwgZW5kOiBudW1iZXJ9Pih7c3RhcnQ6IDAsIGVuZDogTnVtYmVyLk1BWF9WQUxVRX0pO1xyXG5cclxuICAvLyBPdXRsZXRzIGluIHRoZSB0YWJsZSdzIHRlbXBsYXRlIHdoZXJlIHRoZSBoZWFkZXIsIGRhdGEgcm93cywgYW5kIGZvb3RlciB3aWxsIGJlIGluc2VydGVkLlxyXG4gIEBWaWV3Q2hpbGQoSGVhZGVyT3V0bGV0LCB7c3RhdGljOiB0cnVlfSkgX2hlYWRlck91dGxldDogSGVhZGVyT3V0bGV0O1xyXG4gIEBWaWV3Q2hpbGQoRGF0YVJvd091dGxldCwge3N0YXRpYzogdHJ1ZX0pIF9yb3dPdXRsZXQ6IERhdGFSb3dPdXRsZXQ7XHJcblxyXG4gIC8qKlxyXG4gICAqIFRoZSBjb2x1bW4gZGVmaW5pdGlvbnMgcHJvdmlkZWQgYnkgdGhlIHVzZXIgdGhhdCBjb250YWluIHdoYXQgdGhlIGhlYWRlciwgZGF0YSwgYW5kIGZvb3RlclxyXG4gICAqIGNlbGxzIHNob3VsZCByZW5kZXIgZm9yIGVhY2ggY29sdW1uLlxyXG4gICAqL1xyXG4gIEBDb250ZW50Q2hpbGRyZW4oRHhjQ29sdW1uRGVmLCB7ZGVzY2VuZGFudHM6IHRydWV9KSBfY29udGVudENvbHVtbkRlZnM6IFF1ZXJ5TGlzdDxEeGNDb2x1bW5EZWY+O1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgICAgcHJvdGVjdGVkIHJlYWRvbmx5IF9kaWZmZXJzOiBJdGVyYWJsZURpZmZlcnMsXHJcbiAgICAgIHByb3RlY3RlZCByZWFkb25seSBfY2hhbmdlRGV0ZWN0b3JSZWY6IENoYW5nZURldGVjdG9yUmVmLFxyXG4gICAgICBwcm90ZWN0ZWQgcmVhZG9ubHkgX2VsZW1lbnRSZWY6IEVsZW1lbnRSZWYsIEBBdHRyaWJ1dGUoJ3JvbGUnKSByb2xlOiBzdHJpbmcsXHJcbiAgICAgIEBPcHRpb25hbCgpIHByb3RlY3RlZCByZWFkb25seSBfZGlyOiBEaXJlY3Rpb25hbGl0eSwgQEluamVjdChET0NVTUVOVCkgX2RvY3VtZW50OiBhbnksXHJcbiAgICAgIHByaXZhdGUgcmVzb2x2ZXI6IENvbXBvbmVudEZhY3RvcnlSZXNvbHZlciwgXHJcbiAgICAgIHByaXZhdGUgcGFnaW5hdGlvblNlcnZpY2U6IFBhZ2luYXRpb25TZXJ2aWNlLCBwcml2YXRlIHNvcnRTZXJ2aWNlOiBTb3J0U2VydmljZSkge1xyXG5cclxuICAgIGlmICghcm9sZSkge1xyXG4gICAgICB0aGlzLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuc2V0QXR0cmlidXRlKCdyb2xlJywgJ2dyaWQnKTtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLl9kb2N1bWVudCA9IF9kb2N1bWVudDtcclxuICAgIHRoaXMuX2lzTmF0aXZlSHRtbFRhYmxlID0gdGhpcy5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50Lm5vZGVOYW1lID09PSAnVEFCTEUnO1xyXG5cclxuICAgIHRoaXMuc2V0Q2xhc3NOYW1lKCk7XHJcblxyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcblxyXG4gICAgdGhpcy5jb2xsZWN0aW9uRGF0YS5uZXh0KHRoaXMuY29sbGVjdGlvblJlc291cmNlLnNsaWNlKDAsIHRoaXMuaXRlbXNQZXJQYWdlKSk7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UgPSAgbmV3IFRhYmxlRGF0YVNvdXJjZSh0aGlzLmNvbGxlY3Rpb25EYXRhKTtcclxuICAgIHRoaXMudG90YWxJdGVtcyA9IHRoaXMuY29sbGVjdGlvblJlc291cmNlLmxlbmd0aDtcclxuXHJcbiAgICBpZiAodGhpcy5faXNOYXRpdmVIdG1sVGFibGUpIHtcclxuICAgICAgdGhpcy5fYXBwbHlOYXRpdmVUYWJsZVNlY3Rpb25zKCk7XHJcbiAgICB9XHJcblxyXG5cclxuICAgIC8vIFNldCB1cCB0aGUgdHJhY2tCeSBmdW5jdGlvbiBzbyB0aGF0IGl0IHVzZXMgdGhlIGBSZW5kZXJSb3dgIGFzIGl0cyBpZGVudGl0eSBieSBkZWZhdWx0LiBJZlxyXG4gICAgLy8gdGhlIHVzZXIgaGFzIHByb3ZpZGVkIGEgY3VzdG9tIHRyYWNrQnksIHJldHVybiB0aGUgcmVzdWx0IG9mIHRoYXQgZnVuY3Rpb24gYXMgZXZhbHVhdGVkXHJcbiAgICAvLyB3aXRoIHRoZSB2YWx1ZXMgb2YgdGhlIGBSZW5kZXJSb3dgJ3MgZGF0YSBhbmQgaW5kZXguXHJcbiAgICB0aGlzLl9kYXRhRGlmZmVyID0gdGhpcy5fZGlmZmVycy5maW5kKFtdKS5jcmVhdGUoKF9pOiBudW1iZXIsIGRhdGFSb3c6IFJlbmRlclJvdzxUPikgPT4ge1xyXG4gICAgICByZXR1cm4gdGhpcy50cmFja0J5ID8gdGhpcy50cmFja0J5KGRhdGFSb3cuZGF0YUluZGV4LCBkYXRhUm93LmRhdGEpIDogZGF0YVJvdztcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlckNvbnRlbnRDaGVja2VkKCkge1xyXG4gICAgLy8gQ2FjaGUgdGhlIHJvdyBhbmQgY29sdW1uIGRlZmluaXRpb25zIGdhdGhlcmVkIGJ5IENvbnRlbnRDaGlsZHJlbiBhbmQgcHJvZ3JhbW1hdGljIGluamVjdGlvbi5cclxuICAgIC8vdGhpcy5fY2FjaGVSb3dEZWZzKCk7XHJcbiAgICB0aGlzLl9jYWNoZUNvbHVtbkRlZnMoKTtcclxuICAgLy8gUmVuZGVyIHVwZGF0ZXMgaWYgdGhlIGxpc3Qgb2YgY29sdW1ucyBoYXZlIGJlZW4gY2hhbmdlZCBmb3IgdGhlIGhlYWRlciwgcm93LCBvciBmb290ZXIgZGVmcy5cclxuXHJcbiAgICAvLyBJZiB0aGVyZSBpcyBhIGRhdGEgc291cmNlIGFuZCByb3cgZGVmaW5pdGlvbnMsIGNvbm5lY3QgdG8gdGhlIGRhdGEgc291cmNlIHVubGVzcyBhXHJcbiAgICAvLyBjb25uZWN0aW9uIGhhcyBhbHJlYWR5IGJlZW4gbWFkZS5cclxuICAgIGlmICh0aGlzLmRhdGFTb3VyY2UgICYmICF0aGlzLl9yZW5kZXJDaGFuZ2VTdWJzY3JpcHRpb24pIHtcclxuICAgICAgdGhpcy5fb2JzZXJ2ZVJlbmRlckNoYW5nZXMoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG5nT25EZXN0cm95KCkge1xyXG4gICAgdGhpcy5faGVhZGVyT3V0bGV0LnZpZXdDb250YWluZXIuY2xlYXIoKTtcclxuICAgIHRoaXMuX3Jvd091dGxldC52aWV3Q29udGFpbmVyLmNsZWFyKCk7XHJcbiAgICB0aGlzLl9jYWNoZWRSZW5kZXJSb3dzTWFwLmNsZWFyKCk7XHJcbiAgICB0aGlzLl9vbkRlc3Ryb3kubmV4dCgpO1xyXG4gICAgdGhpcy5fb25EZXN0cm95LmNvbXBsZXRlKCk7XHJcblxyXG4gICAgaWYgKGlzRGF0YVNvdXJjZSh0aGlzLmRhdGFTb3VyY2UpKSB7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kaXNjb25uZWN0KHRoaXMpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcmVuZGVySGVhZGVycygpe1xyXG4gICAgdGhpcy5faGVhZGVyT3V0bGV0LnZpZXdDb250YWluZXIuY2xlYXIoKTtcclxuICAgIGlmICh0aGlzLl9jb2x1bW5EZWZzQnlOYW1lICE9PSBudWxsICl7XHJcbiAgICAgIHRoaXMuX2NvbHVtbkRlZnNCeU5hbWUuZm9yRWFjaCgodmFsdWU6IER4Y0NvbHVtbkRlZiAsIGtleTogc3RyaW5nKSA9PiB7XHJcbiAgICAgICAgY29uc3QgZmFjdG9yeSA9IHRoaXMucmVzb2x2ZXIucmVzb2x2ZUNvbXBvbmVudEZhY3RvcnkoRHhjSGVhZGVyUm93Q29tcG9uZW50KTtcclxuICAgICAgICBjb25zdCB2aWV3UmVmID0gdGhpcy5faGVhZGVyT3V0bGV0LnZpZXdDb250YWluZXIuY3JlYXRlQ29tcG9uZW50KGZhY3RvcnkpO1xyXG4gICAgICAgIHZpZXdSZWYuaW5zdGFuY2UuY29sdW1uTmFtZSA9IGtleTtcclxuICAgICAgICB2aWV3UmVmLmluc3RhbmNlLmlzU29ydGFibGUgPSB2YWx1ZS5faXNTb3J0YWJsZTsgLy9TYXZlIGlmIGhlYWRlciBpcyBzb3J0YWJsZSBpbiB0aGUgY3JlYXRlZCBjb21wb25lbnRcclxuICAgICAgICB2aWV3UmVmLmluc3RhbmNlLnN0YXRlID0gdGhpcy5nZXRNYXBTdGF0ZUhlYWRlcnMoKS5nZXQoa2V5KTsgLy9HZXQgaGVhZGVyJ3MgY3VycmVudCBzdGF0ZSBmb3Igc29ydGluZyBhbmQgc2F2ZSBpdCBpbiB0aGUgY3JlYXRlZCBjb21wb25lbnRcclxuICAgICAgICB2aWV3UmVmLmluc3RhbmNlLnBhcmVudENsYXNzTmFtZSA9IHRoaXMuY2xhc3NOYW1lOyAvLyBqdXN0IGluIGNhc2UgdGhlcmUgYXIgbW9yZSB0YWJsZXMgaW4gdGhlIHBhZ2VcclxuICAgICAgICBpZiAoIXRoaXMuZGlzcGxheWVkQ29sdW1ucy5pbmNsdWRlcyhrZXkpKXtcclxuICAgICAgICAgIHRoaXMuZGlzcGxheWVkQ29sdW1ucy5wdXNoKCBrZXkgKTtcclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogUmVuZGVycyByb3dzIGJhc2VkIG9uIHRoZSB0YWJsZSdzIGxhdGVzdCBzZXQgb2YgZGF0YSwgd2hpY2ggd2FzIGVpdGhlciBwcm92aWRlZCBkaXJlY3RseSBhcyBhblxyXG4gICAqIGlucHV0IG9yIHJldHJpZXZlZCB0aHJvdWdoIGFuIE9ic2VydmFibGUgc3RyZWFtIChkaXJlY3RseSBvciBmcm9tIGEgRGF0YVNvdXJjZSkuXHJcbiAgICogQ2hlY2tzIGZvciBkaWZmZXJlbmNlcyBpbiB0aGUgZGF0YSBzaW5jZSB0aGUgbGFzdCBkaWZmIHRvIHBlcmZvcm0gb25seSB0aGUgbmVjZXNzYXJ5XHJcbiAgICogY2hhbmdlcyAoYWRkL3JlbW92ZS9tb3ZlIHJvd3MpLlxyXG4gICAqXHJcbiAgICogSWYgdGhlIHRhYmxlJ3MgZGF0YSBzb3VyY2UgaXMgYSBEYXRhU291cmNlIG9yIE9ic2VydmFibGUsIHRoaXMgd2lsbCBiZSBpbnZva2VkIGF1dG9tYXRpY2FsbHlcclxuICAgKiBlYWNoIHRpbWUgdGhlIHByb3ZpZGVkIE9ic2VydmFibGUgc3RyZWFtIGVtaXRzIGEgbmV3IGRhdGEgYXJyYXkuIE90aGVyd2lzZSBpZiB5b3VyIGRhdGEgaXNcclxuICAgKiBhbiBhcnJheSwgdGhpcyBmdW5jdGlvbiB3aWxsIG5lZWQgdG8gYmUgY2FsbGVkIHRvIHJlbmRlciBhbnkgY2hhbmdlcy5cclxuICAgKi9cclxuICByZW5kZXJSb3dzKCkge1xyXG4gICAgdGhpcy5fcmVuZGVyUm93cyA9IHRoaXMuX2dldEFsbFJlbmRlclJvd3MoKTtcclxuICAgIGNvbnN0IGNoYW5nZXMgPSB0aGlzLl9kYXRhRGlmZmVyLmRpZmYodGhpcy5fcmVuZGVyUm93cyk7XHJcbiAgICBpZiAoIWNoYW5nZXMpIHtcclxuICAgICAgcmV0dXJuO1xyXG4gICAgfVxyXG4gICAgY29uc3Qgdmlld0NvbnRhaW5lciA9IHRoaXMuX3Jvd091dGxldC52aWV3Q29udGFpbmVyO1xyXG4gICAgY2hhbmdlcy5mb3JFYWNoT3BlcmF0aW9uKFxyXG4gICAgICAgIChyZWNvcmQ6IEl0ZXJhYmxlQ2hhbmdlUmVjb3JkPFJlbmRlclJvdzxUPj4sIHByZXZJbmRleDogbnVtYmVyfG51bGwsXHJcbiAgICAgICAgIGN1cnJlbnRJbmRleDogbnVtYmVyfG51bGwpID0+IHtcclxuICAgICAgICAgIGlmIChyZWNvcmQucHJldmlvdXNJbmRleCA9PSBudWxsKSB7XHJcbiAgICAgICAgICAgIHRoaXMuX2luc2VydFJvdyhyZWNvcmQuaXRlbSwgY3VycmVudEluZGV4ISk7XHJcbiAgICAgICAgICB9IGVsc2UgaWYgKGN1cnJlbnRJbmRleCA9PSBudWxsKSB7XHJcbiAgICAgICAgICAgIHZpZXdDb250YWluZXIucmVtb3ZlKHByZXZJbmRleCEpO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgY29uc3QgdmlldyA9IDxSb3dWaWV3UmVmPFQ+PnZpZXdDb250YWluZXIuZ2V0KHByZXZJbmRleCEpO1xyXG4gICAgICAgICAgICB2aWV3Q29udGFpbmVyLm1vdmUodmlldyEsIGN1cnJlbnRJbmRleCk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSk7XHJcblxyXG4gICAgLy8gVXBkYXRlIHRoZSBtZXRhIGNvbnRleHQgb2YgYSByb3cncyBjb250ZXh0IGRhdGEgKGluZGV4LCBjb3VudCwgZmlyc3QsIGxhc3QsIC4uLilcclxuICAgIHRoaXMuX3VwZGF0ZVJvd0luZGV4Q29udGV4dCgpO1xyXG5cclxuICAgIC8vIFVwZGF0ZSByb3dzIHRoYXQgZGlkIG5vdCBnZXQgYWRkZWQvcmVtb3ZlZC9tb3ZlZCBidXQgbWF5IGhhdmUgaGFkIHRoZWlyIGlkZW50aXR5IGNoYW5nZWQsXHJcbiAgICAvLyBlLmcuIGlmIHRyYWNrQnkgbWF0Y2hlZCBkYXRhIG9uIHNvbWUgcHJvcGVydHkgYnV0IHRoZSBhY3R1YWwgZGF0YSByZWZlcmVuY2UgY2hhbmdlZC5cclxuICAgIGNoYW5nZXMuZm9yRWFjaElkZW50aXR5Q2hhbmdlKChyZWNvcmQ6IEl0ZXJhYmxlQ2hhbmdlUmVjb3JkPFJlbmRlclJvdzxUPj4pID0+IHtcclxuICAgICAgY29uc3Qgcm93VmlldyA9IDxSb3dWaWV3UmVmPFQ+PnZpZXdDb250YWluZXIuZ2V0KHJlY29yZC5jdXJyZW50SW5kZXghKTtcclxuICAgICAgcm93Vmlldy5jb250ZXh0LiRpbXBsaWNpdCA9IHJlY29yZC5pdGVtLmRhdGE7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIEdldCB0aGUgbGlzdCBvZiBSZW5kZXJSb3cgb2JqZWN0cyB0byByZW5kZXIgYWNjb3JkaW5nIHRvIHRoZSBjdXJyZW50IGxpc3Qgb2YgZGF0YSBhbmQgZGVmaW5lZFxyXG4gICAqIHJvdyBkZWZpbml0aW9ucy4gSWYgdGhlIHByZXZpb3VzIGxpc3QgYWxyZWFkeSBjb250YWluZWQgYSBwYXJ0aWN1bGFyIHBhaXIsIGl0IHNob3VsZCBiZSByZXVzZWRcclxuICAgKiBzbyB0aGF0IHRoZSBkaWZmZXIgZXF1YXRlcyB0aGVpciByZWZlcmVuY2VzLlxyXG4gICAqL1xyXG4gIHByaXZhdGUgX2dldEFsbFJlbmRlclJvd3MoKTogUmVuZGVyUm93PFQ+W10ge1xyXG4gICAgY29uc3QgcmVuZGVyUm93czogUmVuZGVyUm93PFQ+W10gPSBbXTtcclxuXHJcbiAgICAvLyBTdG9yZSB0aGUgY2FjaGUgYW5kIGNyZWF0ZSBhIG5ldyBvbmUuIEFueSByZS11c2VkIFJlbmRlclJvdyBvYmplY3RzIHdpbGwgYmUgbW92ZWQgaW50byB0aGVcclxuICAgIC8vIG5ldyBjYWNoZSB3aGlsZSB1bnVzZWQgb25lcyBjYW4gYmUgcGlja2VkIHVwIGJ5IGdhcmJhZ2UgY29sbGVjdGlvbi5cclxuICAgIGNvbnN0IHByZXZDYWNoZWRSZW5kZXJSb3dzID0gdGhpcy5fY2FjaGVkUmVuZGVyUm93c01hcDtcclxuICAgIHRoaXMuX2NhY2hlZFJlbmRlclJvd3NNYXAgPSBuZXcgTWFwKCk7XHJcblxyXG4gICAgLy8gRm9yIGVhY2ggZGF0YSBvYmplY3QsIGdldCB0aGUgbGlzdCBvZiByb3dzIHRoYXQgc2hvdWxkIGJlIHJlbmRlcmVkLCByZXByZXNlbnRlZCBieSB0aGVcclxuICAgIC8vIHJlc3BlY3RpdmUgYFJlbmRlclJvd2Agb2JqZWN0IHdoaWNoIGlzIHRoZSBwYWlyIG9mIGBkYXRhYCBhbmQgYENka1Jvd0RlZmAuXHJcbiAgICBmb3IgKGxldCBpID0gMDsgaSA8IHRoaXMuX2RhdGEubGVuZ3RoOyBpKyspIHtcclxuICAgICAgbGV0IGRhdGEgPSB0aGlzLl9kYXRhW2ldO1xyXG4gICAgICBjb25zdCByZW5kZXJSb3dzRm9yRGF0YSA9IHRoaXMuX2dldFJlbmRlclJvd3NGb3JEYXRhKGRhdGEsIGksIHByZXZDYWNoZWRSZW5kZXJSb3dzLmdldChkYXRhKSk7XHJcblxyXG4gICAgICBpZiAoIXRoaXMuX2NhY2hlZFJlbmRlclJvd3NNYXAuaGFzKGRhdGEpKSB7XHJcbiAgICAgICAgdGhpcy5fY2FjaGVkUmVuZGVyUm93c01hcC5zZXQoZGF0YSwgbmV3IFdlYWtNYXAoKSk7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGZvciAobGV0IGogPSAwOyBqIDwgcmVuZGVyUm93c0ZvckRhdGEubGVuZ3RoOyBqKyspIHtcclxuICAgICAgICBsZXQgcmVuZGVyUm93ID0gcmVuZGVyUm93c0ZvckRhdGFbal07XHJcbiAgICAgICAgY29uc3QgY2FjaGUgPSB0aGlzLl9jYWNoZWRSZW5kZXJSb3dzTWFwLmdldChyZW5kZXJSb3cuZGF0YSkhO1xyXG4gICAgICAgIGlmIChjYWNoZS5oYXMocmVuZGVyUm93LmRhdGEpKSB7XHJcbiAgICAgICAgICBjYWNoZS5nZXQocmVuZGVyUm93LmRhdGEpIS5wdXNoKHJlbmRlclJvdyk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIGNhY2hlLnNldChyZW5kZXJSb3cuZGF0YSwgW3JlbmRlclJvd10pO1xyXG4gICAgICAgICAgcmVuZGVyUm93cy5wdXNoKHJlbmRlclJvdyk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgcmV0dXJuIHJlbmRlclJvd3M7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBHZXRzIGEgbGlzdCBvZiBgUmVuZGVyUm93PFQ+YCBmb3IgdGhlIHByb3ZpZGVkIGRhdGEgb2JqZWN0IGFuZCBhbnkgYER4Y1Jvd0RlZmAgb2JqZWN0cyB0aGF0XHJcbiAgICogc2hvdWxkIGJlIHJlbmRlcmVkIGZvciB0aGlzIGRhdGEuIFJldXNlcyB0aGUgY2FjaGVkIFJlbmRlclJvdyBvYmplY3RzIGlmIHRoZXkgbWF0Y2ggdGhlIHNhbWVcclxuICAgKiBgKFQsIER4Y1Jvd0RlZilgIHBhaXIuXHJcbiAgICovXHJcbiAgcHJpdmF0ZSBfZ2V0UmVuZGVyUm93c0ZvckRhdGEoXHJcbiAgICAgIGRhdGE6IFQsIGRhdGFJbmRleDogbnVtYmVyLCBjYWNoZT86IFdlYWtNYXA8T2JqZWN0LCBSZW5kZXJSb3c8VD5bXT4pOiBSZW5kZXJSb3c8VD5bXSB7XHJcblxyXG4gICAgcmV0dXJuIHRoaXMuZGlzcGxheWVkQ29sdW1ucy5tYXAocm93RGVmID0+IHtcclxuICAgICAgY29uc3QgY2FjaGVkUmVuZGVyUm93cyA9IChjYWNoZSAmJiBjYWNoZS5oYXMocm93RGVmKSkgPyBjYWNoZS5nZXQocm93RGVmKSEgOiBbXTtcclxuICAgICAgaWYgKGNhY2hlZFJlbmRlclJvd3MubGVuZ3RoKSB7XHJcbiAgICAgICAgY29uc3QgZGF0YVJvdyA9IGNhY2hlZFJlbmRlclJvd3Muc2hpZnQoKSE7XHJcbiAgICAgICAgZGF0YVJvdy5kYXRhSW5kZXggPSBkYXRhSW5kZXg7XHJcbiAgICAgICAgcmV0dXJuIGRhdGFSb3c7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgcmV0dXJuIHtkYXRhLCByb3dEZWYsIGRhdGFJbmRleH07XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgLyoqIFVwZGF0ZSB0aGUgbWFwIGNvbnRhaW5pbmcgdGhlIGNvbnRlbnQncyBjb2x1bW4gZGVmaW5pdGlvbnMuICovXHJcbiAgcHJpdmF0ZSBfY2FjaGVDb2x1bW5EZWZzKCkge1xyXG4gICAgdGhpcy5fY29sdW1uRGVmc0J5TmFtZS5jbGVhcigpO1xyXG4gICAgY29uc3QgY29sdW1uRGVmcyA9IG1lcmdlQXJyYXlBbmRTZXQoXHJcbiAgICAgICAgdGhpcy5fZ2V0T3duRGVmcyh0aGlzLl9jb250ZW50Q29sdW1uRGVmcyksIHRoaXMuX2N1c3RvbUNvbHVtbkRlZnMpO1xyXG4gICAgY29sdW1uRGVmcy5mb3JFYWNoKGNvbHVtbkRlZiA9PiB7XHJcbiAgICAgIC8vIGlmICh0aGlzLl9jb2x1bW5EZWZzQnlOYW1lLmhhcyhjb2x1bW5EZWYubmFtZSkpIHtcclxuICAgICAgLy8gICB0aHJvdyBnZXRUYWJsZUR1cGxpY2F0ZUNvbHVtbk5hbWVFcnJvcihjb2x1bW5EZWYubmFtZSk7XHJcbiAgICAgIC8vIH1cclxuICAgICAgdGhpcy5fY29sdW1uRGVmc0J5TmFtZS5zZXQoY29sdW1uRGVmLm5hbWUsIGNvbHVtbkRlZik7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgdXAgYSBzdWJzY3JpcHRpb24gZm9yIHRoZSBkYXRhIHByb3ZpZGVkIGJ5IHRoZSBkYXRhIHNvdXJjZS4gKi9cclxuICBwcml2YXRlIF9vYnNlcnZlUmVuZGVyQ2hhbmdlcygpIHtcclxuICAgIC8vIElmIG5vIGRhdGEgc291cmNlIGhhcyBiZWVuIHNldCwgdGhlcmUgaXMgbm90aGluZyB0byBvYnNlcnZlIGZvciBjaGFuZ2VzLlxyXG4gICAgaWYgKCF0aGlzLmRhdGFTb3VyY2UpIHtcclxuICAgICAgcmV0dXJuO1xyXG4gICAgfVxyXG5cclxuICAgIGxldCBkYXRhU3RyZWFtOiBPYnNlcnZhYmxlPFRbXXxSZWFkb25seUFycmF5PFQ+Pnx1bmRlZmluZWQ7XHJcblxyXG4gICAgaWYgKGlzRGF0YVNvdXJjZSh0aGlzLmRhdGFTb3VyY2UpKSB7XHJcbiAgICAgIGRhdGFTdHJlYW0gPSB0aGlzLmRhdGFTb3VyY2UuY29ubmVjdCh0aGlzKTtcclxuICAgIH0gZWxzZSBpZiAoaXNPYnNlcnZhYmxlKHRoaXMuZGF0YVNvdXJjZSkpIHtcclxuICAgICAgZGF0YVN0cmVhbSA9IHRoaXMuZGF0YVNvdXJjZTtcclxuICAgIH0gZWxzZSBpZiAoQXJyYXkuaXNBcnJheSh0aGlzLmRhdGFTb3VyY2UpKSB7XHJcbiAgICAgIGRhdGFTdHJlYW0gPSBvYnNlcnZhYmxlT2YodGhpcy5kYXRhU291cmNlKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAoZGF0YVN0cmVhbSA9PT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgIHRocm93IGdldFRhYmxlVW5rbm93bkRhdGFTb3VyY2VFcnJvcigpO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuX3JlbmRlckNoYW5nZVN1YnNjcmlwdGlvbiA9IGRhdGFTdHJlYW0ucGlwZSh0YWtlVW50aWwodGhpcy5fb25EZXN0cm95KSkuc3Vic2NyaWJlKGRhdGEgPT4ge1xyXG4gICAgICB0aGlzLl9kYXRhID0gZGF0YSB8fCBbXTtcclxuICAgICAgdGhpcy5yZW5kZXJIZWFkZXJzKCk7XHJcbiAgICAgIHRoaXMucmVuZGVyUm93cygpO1xyXG4gICAgfSk7XHJcbiAgXHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBDcmVhdGUgdGhlIGVtYmVkZGVkIHZpZXcgZm9yIHRoZSBkYXRhIHJvdyB0ZW1wbGF0ZSBhbmQgcGxhY2UgaXQgaW4gdGhlIGNvcnJlY3QgaW5kZXggbG9jYXRpb25cclxuICAgKiB3aXRoaW4gdGhlIGRhdGEgcm93IHZpZXcgY29udGFpbmVyLlxyXG4gICAqL1xyXG4gIHByaXZhdGUgX2luc2VydFJvdyhyZW5kZXJSb3c6IFJlbmRlclJvdzxUPiwgcmVuZGVySW5kZXg6IG51bWJlcikge1xyXG4gICAgY29uc3QgY29udGV4dDogUm93Q29udGV4dDxUPiA9IHskaW1wbGljaXQ6IHJlbmRlclJvdy5kYXRhfTtcclxuICAgIHRoaXMuX3JlbmRlclJvdyh0aGlzLl9yb3dPdXRsZXQscmVuZGVyUm93LCByZW5kZXJJbmRleCwgY29udGV4dCk7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBDcmVhdGVzIGEgbmV3IHJvdyB0ZW1wbGF0ZSBpbiB0aGUgb3V0bGV0IGFuZCBmaWxscyBpdCB3aXRoIHRoZSBzZXQgb2YgY2VsbCB0ZW1wbGF0ZXMuXHJcbiAgICogT3B0aW9uYWxseSB0YWtlcyBhIGNvbnRleHQgdG8gcHJvdmlkZSB0byB0aGUgcm93IGFuZCBjZWxscywgYXMgd2VsbCBhcyBhbiBvcHRpb25hbCBpbmRleFxyXG4gICAqIG9mIHdoZXJlIHRvIHBsYWNlIHRoZSBuZXcgcm93IHRlbXBsYXRlIGluIHRoZSBvdXRsZXQuXHJcbiAgICovXHJcbiAgcHJpdmF0ZSBfcmVuZGVyUm93KFxyXG4gICAgICBvdXRsZXQ6IFJvd091dGxldCxyZW5kZXJSb3c6IE9iamVjdCwgaW5kZXg6IG51bWJlciwgY29udGV4dDogUm93Q29udGV4dDxUPiA9IHt9KSB7XHJcbiAgICAvLyBUT0RPKGFuZHJld3NlZ3Vpbik6IGVuZm9yY2UgdGhhdCBvbmUgb3V0bGV0IHdhcyBpbnN0YW50aWF0ZWQgZnJvbSBjcmVhdGVFbWJlZGRlZFZpZXdcclxuICAgIGNvbnN0IGZhY3RvcnkgPSB0aGlzLnJlc29sdmVyLnJlc29sdmVDb21wb25lbnRGYWN0b3J5KER4Y1Jvd0NvbXBvbmVudCk7XHJcbiAgICBvdXRsZXQudmlld0NvbnRhaW5lci5jcmVhdGVDb21wb25lbnQoZmFjdG9yeSwgaW5kZXgpO1xyXG4gICAgLy9vdXRsZXQudmlld0NvbnRhaW5lci5jcmVhdGVFbWJlZGRlZFZpZXcodGhpcy5jZGtSb3cudGVtcGxhdGUsIGNvbnRleHQsIGluZGV4KTtcclxuXHJcbiAgICBmb3IgKGxldCBjZWxsVGVtcGxhdGUgb2YgdGhpcy5fZ2V0Q2VsbFRlbXBsYXRlcyhyZW5kZXJSb3cpKSB7XHJcbiAgICAgIGlmIChEeGNDZWxsT3V0bGV0Lm1vc3RSZWNlbnRDZWxsT3V0bGV0KSB7XHJcbiAgICAgICAgRHhjQ2VsbE91dGxldC5tb3N0UmVjZW50Q2VsbE91dGxldC5fdmlld0NvbnRhaW5lci5jcmVhdGVFbWJlZGRlZFZpZXcoY2VsbFRlbXBsYXRlLCBjb250ZXh0KTtcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuX2NoYW5nZURldGVjdG9yUmVmLm1hcmtGb3JDaGVjaygpO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogVXBkYXRlcyB0aGUgaW5kZXgtcmVsYXRlZCBjb250ZXh0IGZvciBlYWNoIHJvdyB0byByZWZsZWN0IGFueSBjaGFuZ2VzIGluIHRoZSBpbmRleCBvZiB0aGUgcm93cyxcclxuICAgKiBlLmcuIGZpcnN0L2xhc3QvZXZlbi9vZGQuXHJcbiAgICovXHJcbiAgcHJpdmF0ZSBfdXBkYXRlUm93SW5kZXhDb250ZXh0KCkge1xyXG4gICAgY29uc3Qgdmlld0NvbnRhaW5lciA9IHRoaXMuX3Jvd091dGxldC52aWV3Q29udGFpbmVyO1xyXG4gICAgZm9yIChsZXQgcmVuZGVySW5kZXggPSAwLCBjb3VudCA9IHZpZXdDb250YWluZXIubGVuZ3RoOyByZW5kZXJJbmRleCA8IGNvdW50OyByZW5kZXJJbmRleCsrKSB7XHJcbiAgICAgIGNvbnN0IHZpZXdSZWYgPSB2aWV3Q29udGFpbmVyLmdldChyZW5kZXJJbmRleCkgYXMgUm93Vmlld1JlZjxUPjtcclxuICAgICAgY29uc3QgY29udGV4dCA9IHZpZXdSZWYuY29udGV4dCBhcyBSb3dDb250ZXh0PFQ+O1xyXG4gICAgICBjb250ZXh0LmNvdW50ID0gY291bnQ7XHJcbiAgICAgIGNvbnRleHQuZmlyc3QgPSByZW5kZXJJbmRleCA9PT0gMDtcclxuICAgICAgY29udGV4dC5sYXN0ID0gcmVuZGVySW5kZXggPT09IGNvdW50IC0gMTtcclxuICAgICAgY29udGV4dC5ldmVuID0gcmVuZGVySW5kZXggJSAyID09PSAwO1xyXG4gICAgICBjb250ZXh0Lm9kZCA9ICFjb250ZXh0LmV2ZW47XHJcbiAgICAgIGNvbnRleHQuaW5kZXggPSB0aGlzLl9yZW5kZXJSb3dzW3JlbmRlckluZGV4XS5kYXRhSW5kZXg7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKiogR2V0cyB0aGUgY29sdW1uIGRlZmluaXRpb25zIGZvciB0aGUgcHJvdmlkZWQgcm93IGRlZi4gKi9cclxuICBwcml2YXRlIF9nZXRDZWxsVGVtcGxhdGVzKHJvd0RlZjogT2JqZWN0KTogVGVtcGxhdGVSZWY8YW55PltdIHtcclxuICAgIGlmICghcm93RGVmIHx8ICF0aGlzLmRpc3BsYXllZENvbHVtbnMpIHtcclxuICAgICAgcmV0dXJuIFtdO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIEFycmF5LmZyb20odGhpcy5kaXNwbGF5ZWRDb2x1bW5zLCBjb2x1bW5JZCA9PiB7XHJcbiAgICAgIGNvbnN0IGNvbHVtbiA9IHRoaXMuX2NvbHVtbkRlZnNCeU5hbWUuZ2V0KGNvbHVtbklkKTtcclxuXHJcbiAgICAgIHJldHVybiBjb2x1bW4uY2VsbC50ZW1wbGF0ZTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgLyoqIEFkZHMgbmF0aXZlIHRhYmxlIHNlY3Rpb25zIChlLmcuIHRib2R5KSBhbmQgbW92ZXMgdGhlIHJvdyBvdXRsZXRzIGludG8gdGhlbS4gKi9cclxuICBwcml2YXRlIF9hcHBseU5hdGl2ZVRhYmxlU2VjdGlvbnMoKSB7XHJcbiAgICBjb25zdCBkb2N1bWVudEZyYWdtZW50ID0gdGhpcy5fZG9jdW1lbnQuY3JlYXRlRG9jdW1lbnRGcmFnbWVudCgpO1xyXG4gICAgY29uc3Qgc2VjdGlvbnMgPSBbXHJcbiAgICAgIC8vIHt0YWc6ICd0aGVhZCcsIG91dGxldDogdGhpcy5faGVhZGVyUm93T3V0bGV0fSxcclxuICAgICAge3RhZzogJ3Rib2R5Jywgb3V0bGV0OiB0aGlzLl9yb3dPdXRsZXR9XHJcbiAgICBdO1xyXG5cclxuICAgIGZvciAoY29uc3Qgc2VjdGlvbiBvZiBzZWN0aW9ucykge1xyXG4gICAgICBjb25zdCBlbGVtZW50ID0gdGhpcy5fZG9jdW1lbnQuY3JlYXRlRWxlbWVudChzZWN0aW9uLnRhZyk7XHJcbiAgICAgIGVsZW1lbnQuc2V0QXR0cmlidXRlKCdyb2xlJywgJ3Jvd2dyb3VwJyk7XHJcbiAgICAgIGVsZW1lbnQuYXBwZW5kQ2hpbGQoc2VjdGlvbi5vdXRsZXQuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50KTtcclxuICAgICAgZG9jdW1lbnRGcmFnbWVudC5hcHBlbmRDaGlsZChlbGVtZW50KTtcclxuICAgIH1cclxuXHJcbiAgICAvLyBVc2UgYSBEb2N1bWVudEZyYWdtZW50IHNvIHdlIGRvbid0IGhpdCB0aGUgRE9NIG9uIGVhY2ggaXRlcmF0aW9uLlxyXG4gICAgdGhpcy5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmFwcGVuZENoaWxkKGRvY3VtZW50RnJhZ21lbnQpO1xyXG4gIH1cclxuXHJcbiAgLyoqIEZpbHRlcnMgZGVmaW5pdGlvbnMgdGhhdCBiZWxvbmcgdG8gdGhpcyB0YWJsZSBmcm9tIGEgUXVlcnlMaXN0LiAqL1xyXG4gIHByaXZhdGUgX2dldE93bkRlZnM8SSBleHRlbmRzIHtfdGFibGU/OiBhbnl9PihpdGVtczogUXVlcnlMaXN0PEk+KTogSVtdIHtcclxuICAgIHJldHVybiBpdGVtcy5maWx0ZXIoaXRlbSA9PiAhaXRlbS5fdGFibGUgfHwgaXRlbS5fdGFibGUgPT09IHRoaXMpO1xyXG4gIH1cclxuXHJcbiAgLyoqIENhbGN1bGF0ZSBwYWdpbmF0aW9uIGZvciB0aGUgZGF0YSBkaXNwbGF5ZWQgaW4gdGhlIHRhYmxlIGFmdGVyIGNsaWNrIGV2ZW50ICovXHJcbiAgbmF2aWdhdGUocGFnZTogbnVtYmVyLCBvcGVyYXRpb246c3RyaW5nKXtcclxuICAgIHRoaXMucGFnZT1wYWdlO1xyXG4gICAgdGhpcy5wYWdpbmF0aW9uU2VydmljZS5jYWxjdWxhdGVQYWdpbmF0aW9uKHRoaXMucGFnZSwgdGhpcy5pdGVtc1BlclBhZ2UsIChwYXJhbWV0ZXJzKSA9PiB7ICAgICAgICAgXHJcbiAgICAgIHRoaXMuY29sbGVjdGlvbkRhdGEubmV4dCh0aGlzLmNvbGxlY3Rpb25SZXNvdXJjZS5zbGljZShwYXJhbWV0ZXJzLnN0YXJ0LHBhcmFtZXRlcnMuZW5kKSk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgdG8gZGVmYXVsdCBvdGhlcnMgaGVhZGVyJ3Mgc3RhdGVzIGlmIHRoZXkgYXJlIGRpZmZlcmVudCB0byBkZWZhdWx0IHN0YXRlIChcInVwXCIgb3IgXCJkb3duXCIpLiAqL1xyXG4gIHJlbW92ZU90aGVyU29ydHMoYWN0dWFsSWRIZWFkZXIpe1xyXG4gICAgdGhpcy5fYWxsT3JkZXJpbmdSZWZzLmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgIGxldCBuYXRpdmVFbGVtZW50ID0gZWxlbWVudC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQ7XHJcbiAgICAgIGlmKGFjdHVhbElkSGVhZGVyICE9IG5hdGl2ZUVsZW1lbnQuaWQpe1xyXG4gICAgICAgIGxldCBzdGF0ZUVsZW1lbnQgPSBuYXRpdmVFbGVtZW50LmdldEF0dHJpYnV0ZShcInN0YXRlXCIpO1xyXG4gICAgICAgIGlmKHN0YXRlRWxlbWVudCA9PT0gXCJ1cFwiIHx8IHN0YXRlRWxlbWVudCA9PT0gXCJkb3duXCIpe1xyXG4gICAgICAgICAgdGhpcy5zb3J0U2VydmljZS5yZW1vdmVPdGhlclNvcnRpbmdzKG5hdGl2ZUVsZW1lbnQuaWQpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLnNldERlZmF1bHRTdGF0ZUhlYWRlcnMoKTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgdG8gZGVmYXVsdCBhbGwgaGVhZGVycyB0aGF0IGFyZSBzb3J0YWJsZS4gKi9cclxuICBzZXREZWZhdWx0U3RhdGVIZWFkZXJzKCl7XHJcbiAgICB0aGlzLl9hbGxPcmRlcmluZ1JlZnMuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgbGV0IGlkID0gZWxlbWVudC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuaWQ7XHJcbiAgICAgIGxldCBjb2x1bW5OYW1lID0gaWQuc3BsaXQoXCItXCIpWzFdO1xyXG4gICAgICB0aGlzLnNvcnRTZXJ2aWNlLm1hcFN0YXRlc0hlYWRlcnMuc2V0KGNvbHVtbk5hbWUsIFwiZGVmYXVsdFwiKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgLyoqIFJlZ2lzdGVyIGFsbCBvcmRlcmluZyBkaXJlY3RpdmVzIHJlZmVyZW5jZXMuICovXHJcbiAgcmVnaXN0ZXJPcmRlcmluZ1JlZihyZWY6IE9yZGVyaW5nKSB7XHJcbiAgICB0aGlzLl9hbGxPcmRlcmluZ1JlZnMucHVzaChyZWYpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNvcnQgcm93IGVsZW1lbnRzIGZyb20gZ2l2ZW4gY29sdW1uIGRlcGVuZGluZyBvbiBnaXZlbiBzdGF0ZS4gKi9cclxuICBzb3J0Q2VsbHMoY29sdW1uTmFtZSxzdGF0ZSkge1xyXG4gICAgbGV0IHN0YXJ0ID0gdGhpcy5wYWdpbmF0aW9uU2VydmljZS5nZXRDdXJyZW50U3RhcnQoKTtcclxuICAgIGxldCBlbmQgPSB0aGlzLnBhZ2luYXRpb25TZXJ2aWNlLmdldEN1cnJlbnRFbmQoKTtcclxuICAgIGxldCBsaXN0O1xyXG4gICAgaWYoc3RhdGUgPT09IFwidXBcIil7XHJcbiAgICAgIGxpc3QgPSB0aGlzLmFzY1NvcnQoY29sdW1uTmFtZSwgc3RhcnQsIGVuZCk7XHJcbiAgICB9XHJcbiAgICBlbHNlIGlmKHN0YXRlID09PSBcImRvd25cIil7XHJcbiAgICAgIGxpc3QgPSB0aGlzLmRlc2NTb3J0KGNvbHVtbk5hbWUsIHN0YXJ0LCBlbmQpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5jb2xsZWN0aW9uRGF0YS5uZXh0KGxpc3QpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNvcnQgcm93IGVsZW1lbnRzIGJ5IGFzY2VuZGFudCAqL1xyXG4gIGFzY1NvcnQoY29sdW1uTmFtZSwgc3RhcnQsIGVuZCl7XHJcbiAgICByZXR1cm4gdGhpcy5zb3J0U2VydmljZS5nZXRTb3J0ZWRMaXN0KHRoaXMuY29sbGVjdGlvblJlc291cmNlLGNvbHVtbk5hbWUsJ2FzYycpLnNsaWNlKHN0YXJ0LCBlbmQpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNvcnQgcm93IGVsZW1lbnRzIGJ5IGRlc2NlbmRhbnQgKi9cclxuICBkZXNjU29ydChjb2x1bW5OYW1lLCBzdGFydCwgZW5kKXtcclxuICAgIHJldHVybiB0aGlzLnNvcnRTZXJ2aWNlLmdldFNvcnRlZExpc3QodGhpcy5jb2xsZWN0aW9uUmVzb3VyY2UsY29sdW1uTmFtZSwnZGVzYycpLnNsaWNlKHN0YXJ0LCBlbmQpO1xyXG4gIH1cclxuXHJcbiAgLyoqIENoYW5nZSBpY29uIHRvIHVwIGljb24gKi9cclxuICBjaGFuZ2VBc2NJY29uKGVsOiBPcmRlcmluZyl7XHJcbiAgICB0aGlzLnNvcnRTZXJ2aWNlLnNldEFzY0ljb25Tb3J0KGVsKTtcclxuICB9XHJcblxyXG4gIC8qKiBDaGFuZ2UgaWNvbiB0byBkb3duIGljb24gKi9cclxuICBjaGFuZ2VEZXNjSWNvbihlbDogT3JkZXJpbmcpe1xyXG4gICAgdGhpcy5zb3J0U2VydmljZS5zZXREZXNjSWNvblNvcnQoZWwpO1xyXG4gIH1cclxuXHJcbiAgLyoqIENoYW5nZSBpY29uIHRvIGRlZmF1bHQgaWNvbiAqL1xyXG4gIGNoYW5nZURlZmF1bHRJY29uKGVsOiBPcmRlcmluZyl7XHJcbiAgICB0aGlzLnNvcnRTZXJ2aWNlLnNldERlZmF1bHRJY29uU29ydChlbCk7XHJcbiAgfVxyXG5cclxuICAvKiogUmV0dXJuIG1hcCB3aXRoIGhlYWRlcidzIHN0YXRlcyAqL1xyXG4gIGdldE1hcFN0YXRlSGVhZGVycygpe1xyXG4gICAgcmV0dXJuIHRoaXMuc29ydFNlcnZpY2UubWFwU3RhdGVzSGVhZGVycztcclxuICB9XHJcblxyXG4gIC8vSXQgaXMgbmVlZGVkIHRvIGdpdmUgYSB1bmlxdWUgaWQgdG8gdGhlIHJlc3VsdHNldCB0YWJsZVxyXG4gIHNldENsYXNzTmFtZSgpe1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBNYXRoLnJvdW5kKE1hdGgucmFuZG9tKCkgKiAxMDAwMDAwMDAwMDApO1xyXG4gICAgbGV0IGVsZW1lbnQgPSBkb2N1bWVudC5nZXRFbGVtZW50c0J5Q2xhc3NOYW1lKHRoaXMuY2xhc3NOYW1lKVswXTtcclxuICAgIHdoaWxlKGVsZW1lbnQgIT0gdW5kZWZpbmVkKXtcclxuICAgICAgdGhpcy5jbGFzc05hbWUgPSBNYXRoLnJvdW5kKE1hdGgucmFuZG9tKCkgKiAxMDAwMDAwMDAwMDApO1xyXG4gICAgICBlbGVtZW50ID0gZG9jdW1lbnQuZ2V0RWxlbWVudHNCeUNsYXNzTmFtZSh0aGlzLmNsYXNzTmFtZSlbMF07XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuXHJcbn1cclxuXHJcbi8qKiBVdGlsaXR5IGZ1bmN0aW9uIHRoYXQgZ2V0cyBhIG1lcmdlZCBsaXN0IG9mIHRoZSBlbnRyaWVzIGluIGFuIGFycmF5IGFuZCB2YWx1ZXMgb2YgYSBTZXQuICovXHJcbmZ1bmN0aW9uIG1lcmdlQXJyYXlBbmRTZXQ8VD4oYXJyYXk6IFRbXSwgc2V0OiBTZXQ8VD4pOiBUW10ge1xyXG4gIHJldHVybiBhcnJheS5jb25jYXQoQXJyYXkuZnJvbShzZXQpKTtcclxufVxyXG5cclxuXHJcbmV4cG9ydCBjbGFzcyBUYWJsZURhdGFTb3VyY2UgZXh0ZW5kcyBEYXRhU291cmNlPGFueT4ge1xyXG4gIC8qKiBTdHJlYW0gb2YgZGF0YSB0aGF0IGlzIHByb3ZpZGVkIHRvIHRoZSB0YWJsZS4gKi9cclxuXHJcbiAgcHVibGljIGRhdGEgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PFtdPihbXSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKGl0ZW1zKXtcclxuICAgIHN1cGVyKCk7XHJcbiAgICB0aGlzLmRhdGEgPSBpdGVtcztcclxuICB9XHJcblxyXG5cclxuICBnZXREYXRhKCl7XHJcbiAgICByZXR1cm4gdGhpcy5kYXRhO1xyXG4gIH1cclxuXHJcbiAgLyoqIENvbm5lY3QgZnVuY3Rpb24gY2FsbGVkIGJ5IHRoZSB0YWJsZSB0byByZXRyaWV2ZSBvbmUgc3RyZWFtIGNvbnRhaW5pbmcgdGhlIGRhdGEgdG8gcmVuZGVyLiAqL1xyXG4gIGNvbm5lY3QoKTogT2JzZXJ2YWJsZTxbXT4ge1xyXG4gICAgcmV0dXJuIHRoaXMuZGF0YTtcclxuICB9XHJcblxyXG4gIGRpc2Nvbm5lY3QoKSB7fVxyXG59XHJcbiJdfQ==