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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGFibGUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtcmVzdWx0YWJsZS90YWJsZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7Ozs7Ozs7O0FBT0EsT0FBTyxFQUFDLGNBQWMsRUFBQyxNQUFNLG1CQUFtQixDQUFDO0FBQ2pELE9BQU8sRUFBbUIsVUFBVSxFQUFFLFlBQVksRUFBQyxNQUFNLDBCQUEwQixDQUFDO0FBQ3BGLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMzQyxPQUFPLEVBRUwsU0FBUyxFQUNULHVCQUF1QixFQUN2QixpQkFBaUIsRUFDakIsU0FBUyxFQUNULGVBQWUsRUFDZixTQUFTLEVBQ1QsVUFBVSxFQUNWLGVBQWUsRUFDZixNQUFNLEVBQ04sS0FBSyxFQUNMLFNBQVMsRUFHVCxlQUFlLEVBR2YsUUFBUSxFQUNSLFNBQVMsRUFHVCxTQUFTLEVBQ1QsZ0JBQWdCLEVBQ2hCLGlCQUFpQixFQUNqQix3QkFBd0IsRUFDekIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUNMLGVBQWUsRUFFZixFQUFFLElBQUksWUFBWSxFQUNsQixPQUFPLEVBRVAsWUFBWSxHQUNiLE1BQU0sTUFBTSxDQUFDO0FBQ2QsT0FBTyxFQUFDLFNBQVMsRUFBQyxNQUFNLGdCQUFnQixDQUFDO0FBQ3pDLE9BQU8sRUFDTCxhQUFhLEVBRWQsTUFBTSxPQUFPLENBQUM7QUFDZixPQUFPLEVBQ0wsOEJBQThCLEVBQy9CLE1BQU0sZ0JBQWdCLENBQUM7QUFDeEIsT0FBTyxFQUFFLG1CQUFtQixFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQy9DLE9BQU8sRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHNEQUFzRCxDQUFDO0FBQzdGLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSx3Q0FBd0MsQ0FBQztBQUN6RSxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sdUNBQXVDLENBQUM7QUFDckUsT0FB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Q0FBQztJQUVELGlHQUFpRzs7Ozs7SUFDakcsaUNBQU87Ozs7SUFBUDtRQUNFLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQztJQUNuQixDQUFDOzs7O0lBRUQsb0NBQVU7OztJQUFWLGNBQWMsQ0FBQztJQUNqQixzQkFBQztBQUFELENBQUMsQUFyQkQsQ0FBcUMsVUFBVSxHQXFCOUM7Ozs7Ozs7SUFsQkMsK0JBQTBDIiwic291cmNlc0NvbnRlbnQiOlsiLyoqXHJcbiAqIEBsaWNlbnNlXHJcbiAqIENvcHlyaWdodCBHb29nbGUgTExDIEFsbCBSaWdodHMgUmVzZXJ2ZWQuXHJcbiAqXHJcbiAqIFVzZSBvZiB0aGlzIHNvdXJjZSBjb2RlIGlzIGdvdmVybmVkIGJ5IGFuIE1JVC1zdHlsZSBsaWNlbnNlIHRoYXQgY2FuIGJlXHJcbiAqIGZvdW5kIGluIHRoZSBMSUNFTlNFIGZpbGUgYXQgaHR0cHM6Ly9hbmd1bGFyLmlvL2xpY2Vuc2VcclxuICovXHJcbmltcG9ydCB7RGlyZWN0aW9uYWxpdHl9IGZyb20gJ0Bhbmd1bGFyL2Nkay9iaWRpJztcclxuaW1wb3J0IHtDb2xsZWN0aW9uVmlld2VyLCBEYXRhU291cmNlLCBpc0RhdGFTb3VyY2V9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2xsZWN0aW9ucyc7XHJcbmltcG9ydCB7IERPQ1VNRU5UIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHtcclxuICBBZnRlckNvbnRlbnRDaGVja2VkLFxyXG4gIEF0dHJpYnV0ZSxcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSxcclxuICBDaGFuZ2VEZXRlY3RvclJlZixcclxuICBDb21wb25lbnQsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG4gIERpcmVjdGl2ZSxcclxuICBFbGVtZW50UmVmLFxyXG4gIEVtYmVkZGVkVmlld1JlZixcclxuICBJbmplY3QsXHJcbiAgSW5wdXQsXHJcbiAgaXNEZXZNb2RlLFxyXG4gIEl0ZXJhYmxlQ2hhbmdlUmVjb3JkLFxyXG4gIEl0ZXJhYmxlRGlmZmVyLFxyXG4gIEl0ZXJhYmxlRGlmZmVycyxcclxuICBPbkRlc3Ryb3ksXHJcbiAgT25Jbml0LFxyXG4gIE9wdGlvbmFsLFxyXG4gIFF1ZXJ5TGlzdCxcclxuICBUZW1wbGF0ZVJlZixcclxuICBUcmFja0J5RnVuY3Rpb24sXHJcbiAgVmlld0NoaWxkLFxyXG4gIFZpZXdDb250YWluZXJSZWYsXHJcbiAgVmlld0VuY2Fwc3VsYXRpb24sXHJcbiAgQ29tcG9uZW50RmFjdG9yeVJlc29sdmVyXHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7XHJcbiAgQmVoYXZpb3JTdWJqZWN0LFxyXG4gIE9ic2VydmFibGUsXHJcbiAgb2YgYXMgb2JzZXJ2YWJsZU9mLFxyXG4gIFN1YmplY3QsXHJcbiAgU3Vic2NyaXB0aW9uLFxyXG4gIGlzT2JzZXJ2YWJsZSxcclxufSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHt0YWtlVW50aWx9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHtcclxuICBEeGNDZWxsT3V0bGV0LFxyXG4gIER4Y0NlbGxPdXRsZXRSb3dDb250ZXh0XHJcbn0gZnJvbSAnLi9yb3cnO1xyXG5pbXBvcnQge1xyXG4gIGdldFRhYmxlVW5rbm93bkRhdGFTb3VyY2VFcnJvclxyXG59IGZyb20gJy4vdGFibGUtZXJyb3JzJztcclxuaW1wb3J0IHsgRFhDX1JFU1VMVFNFVF9UQUJMRSB9IGZyb20gJy4vdG9rZW5zJztcclxuaW1wb3J0IHsgRHhjSGVhZGVyUm93Q29tcG9uZW50IH0gZnJvbSAnLi9jb21wb25lbnRzL2R4Yy1oZWFkZXItcm93L2R4Yy1oZWFkZXItcm93LmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IER4Y1Jvd0NvbXBvbmVudCB9IGZyb20gJy4vY29tcG9uZW50cy9keGMtcm93L2R4Yy1yb3cuY29tcG9uZW50JztcclxuaW1wb3J0IHsgRHhjQ29sdW1uRGVmIH0gZnJvbSAnLi9kaXJlY3RpdmVzL2R4Yy1jb2x1bW4tZGVmLmRpcmVjdGl2ZSc7XHJcbmltcG9ydCB7IFBhZ2luYXRpb25TZXJ2aWNlIH0gZnJvbSAnLi9zZXJ2aWNlcy9wYWdpbmF0aW9uLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBTb3J0U2VydmljZSB9IGZyb20gJy4vc2VydmljZXMvc29ydC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgT3JkZXJpbmcgfSBmcm9tICcuL2RpcmVjdGl2ZXMvc29ydGluZy5kaXJlY3RpdmUnO1xyXG5pbXBvcnQgeyBjb2VyY2VBcnJheSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcbmltcG9ydCB7IEhvc3RCaW5kaW5nIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG4vKiogSW50ZXJmYWNlIHVzZWQgdG8gcHJvdmlkZSBhbiBvdXRsZXQgZm9yIHJvd3MgdG8gYmUgaW5zZXJ0ZWQgaW50by4gKi9cclxuZXhwb3J0IGludGVyZmFjZSBSb3dPdXRsZXQge1xyXG4gIHZpZXdDb250YWluZXI6IFZpZXdDb250YWluZXJSZWY7XHJcbn1cclxuXHJcbi8qKlxyXG4gKiBVbmlvbiBvZiB0aGUgdHlwZXMgdGhhdCBjYW4gYmUgc2V0IGFzIHRoZSBkYXRhIHNvdXJjZSBmb3IgYSBgQ2RrVGFibGVgLlxyXG4gKiBAZG9jcy1wcml2YXRlXHJcbiAqL1xyXG50eXBlIGR4Y1Jlc3VsdHNldFRhYmxlRGF0YVNvdXJjZUlucHV0PFQ+ID1cclxuICAgIERhdGFTb3VyY2U8VD58T2JzZXJ2YWJsZTxSZWFkb25seUFycmF5PFQ+fFRbXT58UmVhZG9ubHlBcnJheTxUPnxUW107XHJcblxyXG4vKipcclxuICogUHJvdmlkZXMgYSBoYW5kbGUgZm9yIHRoZSB0YWJsZSB0byBncmFiIHRoZSB2aWV3IGNvbnRhaW5lcidzIG5nLWNvbnRhaW5lciB0byBpbnNlcnQgZGF0YSByb3dzLlxyXG4gKiBAZG9jcy1wcml2YXRlXHJcbiAqL1xyXG5ARGlyZWN0aXZlKHtzZWxlY3RvcjogJ1toZWFkZXJPdXRsZXRdJ30pXHJcbmV4cG9ydCBjbGFzcyBIZWFkZXJPdXRsZXQgaW1wbGVtZW50cyBSb3dPdXRsZXQge1xyXG4gIGNvbnN0cnVjdG9yKHB1YmxpYyB2aWV3Q29udGFpbmVyOiBWaWV3Q29udGFpbmVyUmVmLCBwdWJsaWMgZWxlbWVudFJlZjogRWxlbWVudFJlZikge31cclxufVxyXG5cclxuXHJcbi8qKlxyXG4gKiBQcm92aWRlcyBhIGhhbmRsZSBmb3IgdGhlIHRhYmxlIHRvIGdyYWIgdGhlIHZpZXcgY29udGFpbmVyJ3MgbmctY29udGFpbmVyIHRvIGluc2VydCBkYXRhIHJvd3MuXHJcbiAqIEBkb2NzLXByaXZhdGVcclxuICovXHJcbkBEaXJlY3RpdmUoe3NlbGVjdG9yOiAnW3Jvd091dGxldF0nfSlcclxuZXhwb3J0IGNsYXNzIERhdGFSb3dPdXRsZXQgaW1wbGVtZW50cyBSb3dPdXRsZXQge1xyXG4gIGNvbnN0cnVjdG9yKHB1YmxpYyB2aWV3Q29udGFpbmVyOiBWaWV3Q29udGFpbmVyUmVmLCBwdWJsaWMgZWxlbWVudFJlZjogRWxlbWVudFJlZikge31cclxufVxyXG5cclxuLyoqXHJcbiAqIEludGVyZmFjZSB1c2VkIHRvIGNvbnZlbmllbnRseSB0eXBlIHRoZSBwb3NzaWJsZSBjb250ZXh0IGludGVyZmFjZXMgZm9yIHRoZSByZW5kZXIgcm93LlxyXG4gKiBAZG9jcy1wcml2YXRlXHJcbiAqL1xyXG5leHBvcnQgaW50ZXJmYWNlIFJvd0NvbnRleHQ8VD4gZXh0ZW5kcyBEeGNDZWxsT3V0bGV0Um93Q29udGV4dDxUPiB7fVxyXG5cclxuLyoqXHJcbiAqIENsYXNzIHVzZWQgdG8gY29udmVuaWVudGx5IHR5cGUgdGhlIGVtYmVkZGVkIHZpZXcgcmVmIGZvciByb3dzIHdpdGggYSBjb250ZXh0LlxyXG4gKiBAZG9jcy1wcml2YXRlXHJcbiAqL1xyXG5hYnN0cmFjdCBjbGFzcyBSb3dWaWV3UmVmPFQ+IGV4dGVuZHMgRW1iZWRkZWRWaWV3UmVmPFJvd0NvbnRleHQ8VD4+IHt9XHJcblxyXG4vKipcclxuICogU2V0IG9mIHByb3BlcnRpZXMgdGhhdCByZXByZXNlbnRzIHRoZSBpZGVudGl0eSBvZiBhIHNpbmdsZSByZW5kZXJlZCByb3cuXHJcbiAqXHJcbiAqIFdoZW4gdGhlIHRhYmxlIG5lZWRzIHRvIGRldGVybWluZSB0aGUgbGlzdCBvZiByb3dzIHRvIHJlbmRlciwgaXQgd2lsbCBkbyBzbyBieSBpdGVyYXRpbmcgdGhyb3VnaFxyXG4gKiBlYWNoIGRhdGEgb2JqZWN0IGFuZCBldmFsdWF0aW5nIGl0cyBsaXN0IG9mIHJvdyB0ZW1wbGF0ZXMgdG8gZGlzcGxheSAod2hlbiBtdWx0aVRlbXBsYXRlRGF0YVJvd3NcclxuICogaXMgZmFsc2UsIHRoZXJlIGlzIG9ubHkgb25lIHRlbXBsYXRlIHBlciBkYXRhIG9iamVjdCkuIEZvciBlYWNoIHBhaXIgb2YgZGF0YSBvYmplY3QgYW5kIHJvd1xyXG4gKiB0ZW1wbGF0ZSwgYSBgUmVuZGVyUm93YCBpcyBhZGRlZCB0byB0aGUgbGlzdCBvZiByb3dzIHRvIHJlbmRlci4gSWYgdGhlIGRhdGEgb2JqZWN0IGFuZCByb3dcclxuICogdGVtcGxhdGUgcGFpciBoYXMgYWxyZWFkeSBiZWVuIHJlbmRlcmVkLCB0aGUgcHJldmlvdXNseSB1c2VkIGBSZW5kZXJSb3dgIGlzIGFkZGVkOyBlbHNlIGEgbmV3XHJcbiAqIGBSZW5kZXJSb3dgIGlzICogY3JlYXRlZC4gT25jZSB0aGUgbGlzdCBpcyBjb21wbGV0ZSBhbmQgYWxsIGRhdGEgb2JqZWN0cyBoYXZlIGJlZW4gaXRlcmVhdGVkXHJcbiAqIHRocm91Z2gsIGEgZGlmZiBpcyBwZXJmb3JtZWQgdG8gZGV0ZXJtaW5lIHRoZSBjaGFuZ2VzIHRoYXQgbmVlZCB0byBiZSBtYWRlIHRvIHRoZSByZW5kZXJlZCByb3dzLlxyXG4gKlxyXG4gKiBAZG9jcy1wcml2YXRlXHJcbiAqL1xyXG5leHBvcnQgaW50ZXJmYWNlIFJlbmRlclJvdzxUPiB7XHJcbiAgZGF0YTogVDtcclxuICBkYXRhSW5kZXg6IG51bWJlcjtcclxuICByb3dEZWY6IE9iamVjdDtcclxufVxyXG5cclxuZXhwb3J0IGludGVyZmFjZSBDb2x1bW5zIHtcclxuICAgIGNvbHVtbnM6IEFycmF5PHN0cmluZz47XHJcbiAgICBsYWJlbHM6QXJyYXk8c3RyaW5nPjtcclxufVxyXG4vKipcclxuICogVGhlIHRhYmxlIHRlbXBsYXRlIHRoYXQgY2FuIGJlIHVzZWQgYnkgdGhlIG1hdC10YWJsZS4gU2hvdWxkIG5vdCBiZSB1c2VkIG91dHNpZGUgb2YgdGhlXHJcbiAqIG1hdGVyaWFsIGxpYnJhcnkuXHJcbiAqIEBkb2NzLXByaXZhdGVcclxuICovXHJcbmV4cG9ydCBjb25zdCBDREtfVEFCTEVfVEVNUExBVEUgPVxyXG4gICAgYFxyXG4gICAgPGR4Yy10YWJsZSBbbWFyZ2luXT1cIm1hcmdpblwiPlxyXG4gICAgICA8bmctY29udGFpbmVyIGhlYWRlck91dGxldD48L25nLWNvbnRhaW5lcj5cclxuICAgICAgPG5nLWNvbnRhaW5lciByb3dPdXRsZXQ+PC9uZy1jb250YWluZXI+XHJcbiAgICA8L2R4Yy10YWJsZT5cclxuXHJcbiAgICA8ZHhjLXBhZ2luYXRvciAqbmdJZj1cInRvdGFsSXRlbXMgIT09IG51bGxcIlxyXG4gICAgICBbdG90YWxJdGVtc109XCJ0b3RhbEl0ZW1zXCJcclxuICAgICAgW2l0ZW1zUGVyUGFnZV09XCJpdGVtc1BlclBhZ2VcIlxyXG4gICAgICBbY3VycmVudFBhZ2VdPVwicGFnZVwiXHJcbiAgICAgIChuZXh0RnVuY3Rpb24pPVwibmF2aWdhdGUoJGV2ZW50LCAnbmV4dCcpXCJcclxuICAgICAgKHByZXZGdW5jdGlvbik9XCJuYXZpZ2F0ZSgkZXZlbnQsICdwcmV2JylcIlxyXG4gICAgICAoZmlyc3RGdW5jdGlvbik9XCJuYXZpZ2F0ZSgkZXZlbnQsICdmaXJzdCcpXCJcclxuICAgICAgKGxhc3RGdW5jdGlvbik9XCJuYXZpZ2F0ZSgkZXZlbnQsICdsYXN0JylcIlxyXG4gICAgPjwvZHhjLXBhZ2luYXRvcj5cclxuXHJcblxyXG5gO1xyXG4vKipcclxuICogQSBkYXRhIHRhYmxlIHRoYXQgY2FuIHJlbmRlciBhIGhlYWRlciByb3csIGRhdGEgcm93cywgYW5kIGEgZm9vdGVyIHJvdy5cclxuICogVXNlcyB0aGUgZGF0YVNvdXJjZSBpbnB1dCB0byBkZXRlcm1pbmUgdGhlIGRhdGEgdG8gYmUgcmVuZGVyZWQuIFRoZSBkYXRhIGNhbiBiZSBwcm92aWRlZCBlaXRoZXJcclxuICogYXMgYSBkYXRhIGFycmF5LCBhbiBPYnNlcnZhYmxlIHN0cmVhbSB0aGF0IGVtaXRzIHRoZSBkYXRhIGFycmF5IHRvIHJlbmRlciwgb3IgYSBEYXRhU291cmNlIHdpdGggYVxyXG4gKiBjb25uZWN0IGZ1bmN0aW9uIHRoYXQgd2lsbCByZXR1cm4gYW4gT2JzZXJ2YWJsZSBzdHJlYW0gdGhhdCBlbWl0cyB0aGUgZGF0YSBhcnJheSB0byByZW5kZXIuXHJcbiAqL1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1yZXN1bHRzZXQtdGFibGUsIHRhYmxlW2R4Yy1yZXN1bHRzZXQtdGFibGVdJyxcclxuICBleHBvcnRBczogJ2R4Y1Jlc3VsdHNldFRhYmxlJyxcclxuICB0ZW1wbGF0ZTogQ0RLX1RBQkxFX1RFTVBMQVRFLFxyXG4gIGVuY2Fwc3VsYXRpb246IFZpZXdFbmNhcHN1bGF0aW9uLk5vbmUsXHJcbiAgLy8gVGhlIFwiT25QdXNoXCIgc3RhdHVzIGZvciB0aGUgYE1hdFRhYmxlYCBjb21wb25lbnQgaXMgZWZmZWN0aXZlbHkgYSBub29wLCBzbyB3ZSBhcmUgcmVtb3ZpbmcgaXQuXHJcbiAgLy8gVGhlIHZpZXcgZm9yIGBNYXRUYWJsZWAgY29uc2lzdHMgZW50aXJlbHkgb2YgdGVtcGxhdGVzIGRlY2xhcmVkIGluIG90aGVyIHZpZXdzLiBBcyB0aGV5IGFyZVxyXG4gIC8vIGRlY2xhcmVkIGVsc2V3aGVyZSwgdGhleSBhcmUgY2hlY2tlZCB3aGVuIHRoZWlyIGRlY2xhcmF0aW9uIHBvaW50cyBhcmUgY2hlY2tlZC5cclxuICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6dmFsaWRhdGUtZGVjb3JhdG9yc1xyXG4gIGNoYW5nZURldGVjdGlvbjogQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3kuRGVmYXVsdCxcclxuICBwcm92aWRlcnM6IFt7cHJvdmlkZTogRFhDX1JFU1VMVFNFVF9UQUJMRSwgdXNlRXhpc3Rpbmc6IER4Y1Jlc3VsdFRhYmxlfSwgXHJcbiAgICAgICAgICAgICAgUGFnaW5hdGlvblNlcnZpY2UsU29ydFNlcnZpY2VdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNSZXN1bHRUYWJsZTxUPiBpbXBsZW1lbnRzIEFmdGVyQ29udGVudENoZWNrZWQsIENvbGxlY3Rpb25WaWV3ZXIsIE9uRGVzdHJveSwgT25Jbml0IHtcclxuXHJcbiAgQElucHV0KClcclxuICBpdGVtc1BlclBhZ2U6IG51bWJlciA9IDU7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGNvbGxlY3Rpb25SZXNvdXJjZSgpOiBBcnJheTxhbnk+IHsgcmV0dXJuIHRoaXMuX2NvbGxlY3Rpb25SZXNvdXJjZTsgfVxyXG4gIHNldCBjb2xsZWN0aW9uUmVzb3VyY2UodmFsdWU6IEFycmF5PGFueT4pIHtcclxuICAgIHRoaXMuX2NvbGxlY3Rpb25SZXNvdXJjZSA9IGNvZXJjZUFycmF5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfY29sbGVjdGlvblJlc291cmNlO1xyXG5cclxuICBASW5wdXQoKSBtYXJnaW46c3RyaW5nO1xyXG5cclxuICBjb2xsZWN0aW9uRGF0YTogQmVoYXZpb3JTdWJqZWN0PEFycmF5PGFueT4+ID0gbmV3IEJlaGF2aW9yU3ViamVjdChbXSk7XHJcblxyXG4gIGRpc3BsYXllZENvbHVtbnM6c3RyaW5nW10gPSBbXTtcclxuXHJcbiAgdG90YWxJdGVtczpOdW1iZXIgPSAwO1xyXG5cclxuICBmZXRjaFN0YXR1cztcclxuXHJcbiAgcGFnZSA6IG51bWJlciA9IDE7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgLyoqIExpc3Qgb2Ygb3JkZXJpbmcgZGlyZWN0aXZlcy4gKi9cclxuICBwcml2YXRlIF9hbGxPcmRlcmluZ1JlZnM6IE9yZGVyaW5nW10gPSBbXTtcclxuXHJcbiAgcHJpdmF0ZSBfZG9jdW1lbnQ6IERvY3VtZW50O1xyXG5cclxuICAvKiogTGF0ZXN0IGRhdGEgcHJvdmlkZWQgYnkgdGhlIGRhdGEgc291cmNlLiAqL1xyXG4gIHByb3RlY3RlZCBfZGF0YTogVFtdfFJlYWRvbmx5QXJyYXk8VD47XHJcblxyXG4gIC8qKiBTdWJqZWN0IHRoYXQgZW1pdHMgd2hlbiB0aGUgY29tcG9uZW50IGhhcyBiZWVuIGRlc3Ryb3llZC4gKi9cclxuICBwcml2YXRlIF9vbkRlc3Ryb3kgPSBuZXcgU3ViamVjdDx2b2lkPigpO1xyXG5cclxuICAvKiogTGlzdCBvZiB0aGUgcmVuZGVyZWQgcm93cyBhcyBpZGVudGlmaWVkIGJ5IHRoZWlyIGBSZW5kZXJSb3dgIG9iamVjdC4gKi9cclxuICBwcml2YXRlIF9yZW5kZXJSb3dzOiBSZW5kZXJSb3c8VD5bXTtcclxuXHJcbiAgLyoqIFN1YnNjcmlwdGlvbiB0aGF0IGxpc3RlbnMgZm9yIHRoZSBkYXRhIHByb3ZpZGVkIGJ5IHRoZSBkYXRhIHNvdXJjZS4gKi9cclxuICBwcml2YXRlIF9yZW5kZXJDaGFuZ2VTdWJzY3JpcHRpb246IFN1YnNjcmlwdGlvbnxudWxsO1xyXG5cclxuICAvKipcclxuICAgKiBNYXAgb2YgYWxsIHRoZSB1c2VyJ3MgZGVmaW5lZCBjb2x1bW5zIChoZWFkZXIsIGRhdGEsIGFuZCBmb290ZXIgY2VsbCB0ZW1wbGF0ZSkgaWRlbnRpZmllZCBieVxyXG4gICAqIG5hbWUuIENvbGxlY3Rpb24gcG9wdWxhdGVkIGJ5IHRoZSBjb2x1bW4gZGVmaW5pdGlvbnMgZ2F0aGVyZWQgYnkgYENvbnRlbnRDaGlsZHJlbmAgYXMgd2VsbCBhc1xyXG4gICAqIGFueSBjdXN0b20gY29sdW1uIGRlZmluaXRpb25zIGFkZGVkIHRvIGBfY3VzdG9tQ29sdW1uRGVmc2AuXHJcbiAgICovXHJcbiAgcHJpdmF0ZSBfY29sdW1uRGVmc0J5TmFtZSA9IG5ldyBNYXA8c3RyaW5nLCBEeGNDb2x1bW5EZWY+KCk7XHJcblxyXG4gIC8qKlxyXG4gICAqIFNldCBvZiBhbGwgcm93IGRlZmluaXRpb25zIHRoYXQgY2FuIGJlIHVzZWQgYnkgdGhpcyB0YWJsZS4gUG9wdWxhdGVkIGJ5IHRoZSByb3dzIGdhdGhlcmVkIGJ5XHJcbiAgICogdXNpbmcgYENvbnRlbnRDaGlsZHJlbmAgYXMgd2VsbCBhcyBhbnkgY3VzdG9tIHJvdyBkZWZpbml0aW9ucyBhZGRlZCB0byBgX2N1c3RvbVJvd0RlZnNgLlxyXG4gICAqL1xyXG4gIC8vcHJpdmF0ZSBfcm93RGVmczogQ2RrUm93RGVmPFQ+W107XHJcblxyXG4gIC8qKiBEaWZmZXIgdXNlZCB0byBmaW5kIHRoZSBjaGFuZ2VzIGluIHRoZSBkYXRhIHByb3ZpZGVkIGJ5IHRoZSBkYXRhIHNvdXJjZS4gKi9cclxuICBwcml2YXRlIF9kYXRhRGlmZmVyOiBJdGVyYWJsZURpZmZlcjxSZW5kZXJSb3c8VD4+O1xyXG5cclxuICAvKipcclxuICAgKiBDb2x1bW4gZGVmaW5pdGlvbnMgdGhhdCB3ZXJlIGRlZmluZWQgb3V0c2lkZSBvZiB0aGUgZGlyZWN0IGNvbnRlbnQgY2hpbGRyZW4gb2YgdGhlIHRhYmxlLlxyXG4gICAqIFRoZXNlIHdpbGwgYmUgZGVmaW5lZCB3aGVuLCBlLmcuLCBjcmVhdGluZyBhIHdyYXBwZXIgYXJvdW5kIHRoZSBjZGtUYWJsZSB0aGF0IGhhc1xyXG4gICAqIGNvbHVtbiBkZWZpbml0aW9ucyBhcyAqaXRzKiBjb250ZW50IGNoaWxkLlxyXG4gICAqL1xyXG4gIHByaXZhdGUgX2N1c3RvbUNvbHVtbkRlZnMgPSBuZXcgU2V0PER4Y0NvbHVtbkRlZj4oKTtcclxuXHJcbiAgLyoqXHJcbiAgICogQ2FjaGUgb2YgdGhlIGxhdGVzdCByZW5kZXJlZCBgUmVuZGVyUm93YCBvYmplY3RzIGFzIGEgbWFwIGZvciBlYXN5IHJldHJpZXZhbCB3aGVuIGNvbnN0cnVjdGluZ1xyXG4gICAqIGEgbmV3IGxpc3Qgb2YgYFJlbmRlclJvd2Agb2JqZWN0cyBmb3IgcmVuZGVyaW5nIHJvd3MuIFNpbmNlIHRoZSBuZXcgbGlzdCBpcyBjb25zdHJ1Y3RlZCB3aXRoXHJcbiAgICogdGhlIGNhY2hlZCBgUmVuZGVyUm93YCBvYmplY3RzIHdoZW4gcG9zc2libGUsIHRoZSByb3cgaWRlbnRpdHkgaXMgcHJlc2VydmVkIHdoZW4gdGhlIGRhdGFcclxuICAgKiBhbmQgcm93IHRlbXBsYXRlIG1hdGNoZXMsIHdoaWNoIGFsbG93cyB0aGUgYEl0ZXJhYmxlRGlmZmVyYCB0byBjaGVjayByb3dzIGJ5IHJlZmVyZW5jZVxyXG4gICAqIGFuZCB1bmRlcnN0YW5kIHdoaWNoIHJvd3MgYXJlIGFkZGVkL21vdmVkL3JlbW92ZWQuXHJcbiAgICpcclxuICAgKiBJbXBsZW1lbnRlZCBhcyBhIG1hcCBvZiBtYXBzIHdoZXJlIHRoZSBmaXJzdCBrZXkgaXMgdGhlIGBkYXRhOiBUYCBvYmplY3QgYW5kIHRoZSBzZWNvbmQgaXMgdGhlXHJcbiAgICogYENka1Jvd0RlZjxUPmAgb2JqZWN0LiBXaXRoIHRoZSB0d28ga2V5cywgdGhlIGNhY2hlIHBvaW50cyB0byBhIGBSZW5kZXJSb3c8VD5gIG9iamVjdCB0aGF0XHJcbiAgICogY29udGFpbnMgYW4gYXJyYXkgb2YgY3JlYXRlZCBwYWlycy4gVGhlIGFycmF5IGlzIG5lY2Vzc2FyeSB0byBoYW5kbGUgY2FzZXMgd2hlcmUgdGhlIGRhdGFcclxuICAgKiBhcnJheSBjb250YWlucyBtdWx0aXBsZSBkdXBsaWNhdGUgZGF0YSBvYmplY3RzIGFuZCBlYWNoIGluc3RhbnRpYXRlZCBgUmVuZGVyUm93YCBtdXN0IGJlXHJcbiAgICogc3RvcmVkLlxyXG4gICAqL1xyXG4gIHByaXZhdGUgX2NhY2hlZFJlbmRlclJvd3NNYXAgPSBuZXcgTWFwPFQsIFdlYWtNYXA8T2JqZWN0LCBSZW5kZXJSb3c8VD5bXT4+KCk7XHJcblxyXG4gIC8qKiBXaGV0aGVyIHRoZSB0YWJsZSBpcyBhcHBsaWVkIHRvIGEgbmF0aXZlIGA8dGFibGU+YC4gKi9cclxuICBwcml2YXRlIF9pc05hdGl2ZUh0bWxUYWJsZTogYm9vbGVhbjtcclxuXHJcbiAgLyoqXHJcbiAgICogVHJhY2tpbmcgZnVuY3Rpb24gdGhhdCB3aWxsIGJlIHVzZWQgdG8gY2hlY2sgdGhlIGRpZmZlcmVuY2VzIGluIGRhdGEgY2hhbmdlcy4gVXNlZCBzaW1pbGFybHlcclxuICAgKiB0byBgbmdGb3JgIGB0cmFja0J5YCBmdW5jdGlvbi4gT3B0aW1pemUgcm93IG9wZXJhdGlvbnMgYnkgaWRlbnRpZnlpbmcgYSByb3cgYmFzZWQgb24gaXRzIGRhdGFcclxuICAgKiByZWxhdGl2ZSB0byB0aGUgZnVuY3Rpb24gdG8ga25vdyBpZiBhIHJvdyBzaG91bGQgYmUgYWRkZWQvcmVtb3ZlZC9tb3ZlZC5cclxuICAgKiBBY2NlcHRzIGEgZnVuY3Rpb24gdGhhdCB0YWtlcyB0d28gcGFyYW1ldGVycywgYGluZGV4YCBhbmQgYGl0ZW1gLlxyXG4gICAqL1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHRyYWNrQnkoKTogVHJhY2tCeUZ1bmN0aW9uPFQ+IHtcclxuICAgIHJldHVybiB0aGlzLl90cmFja0J5Rm47XHJcbiAgfVxyXG4gIHNldCB0cmFja0J5KGZuOiBUcmFja0J5RnVuY3Rpb248VD4pIHtcclxuICAgIGlmIChpc0Rldk1vZGUoKSAmJiBmbiAhPSBudWxsICYmIHR5cGVvZiBmbiAhPT0gJ2Z1bmN0aW9uJyAmJiA8YW55PmNvbnNvbGUgJiZcclxuICAgICAgICA8YW55PmNvbnNvbGUud2Fybikge1xyXG4gICAgICBjb25zb2xlLndhcm4oYHRyYWNrQnkgbXVzdCBiZSBhIGZ1bmN0aW9uLCBidXQgcmVjZWl2ZWQgJHtKU09OLnN0cmluZ2lmeShmbil9LmApO1xyXG4gICAgfVxyXG4gICAgdGhpcy5fdHJhY2tCeUZuID0gZm47XHJcbiAgfVxyXG4gIHByaXZhdGUgX3RyYWNrQnlGbjogVHJhY2tCeUZ1bmN0aW9uPFQ+O1xyXG5cclxuICBwcml2YXRlIGRhdGFTb3VyY2U6IGR4Y1Jlc3VsdHNldFRhYmxlRGF0YVNvdXJjZUlucHV0PFQ+O1xyXG5cclxuICAvLyBUT0RPKGFuZHJld3NlZ3Vpbik6IFJlbW92ZSBtYXggdmFsdWUgYXMgdGhlIGVuZCBpbmRleFxyXG4gIC8vICAgYW5kIGluc3RlYWQgY2FsY3VsYXRlIHRoZSB2aWV3IG9uIGluaXQgYW5kIHNjcm9sbC5cclxuICAvKipcclxuICAgKiBTdHJlYW0gY29udGFpbmluZyB0aGUgbGF0ZXN0IGluZm9ybWF0aW9uIG9uIHdoYXQgcm93cyBhcmUgYmVpbmcgZGlzcGxheWVkIG9uIHNjcmVlbi5cclxuICAgKiBDYW4gYmUgdXNlZCBieSB0aGUgZGF0YSBzb3VyY2UgdG8gYXMgYSBoZXVyaXN0aWMgb2Ygd2hhdCBkYXRhIHNob3VsZCBiZSBwcm92aWRlZC5cclxuICAgKlxyXG4gICAqIEBkb2NzLXByaXZhdGVcclxuICAgKi9cclxuICB2aWV3Q2hhbmdlOiBCZWhhdmlvclN1YmplY3Q8e3N0YXJ0OiBudW1iZXIsIGVuZDogbnVtYmVyfT4gPVxyXG4gICAgICBuZXcgQmVoYXZpb3JTdWJqZWN0PHtzdGFydDogbnVtYmVyLCBlbmQ6IG51bWJlcn0+KHtzdGFydDogMCwgZW5kOiBOdW1iZXIuTUFYX1ZBTFVFfSk7XHJcblxyXG4gIC8vIE91dGxldHMgaW4gdGhlIHRhYmxlJ3MgdGVtcGxhdGUgd2hlcmUgdGhlIGhlYWRlciwgZGF0YSByb3dzLCBhbmQgZm9vdGVyIHdpbGwgYmUgaW5zZXJ0ZWQuXHJcbiAgQFZpZXdDaGlsZChIZWFkZXJPdXRsZXQsIHtzdGF0aWM6IHRydWV9KSBfaGVhZGVyT3V0bGV0OiBIZWFkZXJPdXRsZXQ7XHJcbiAgQFZpZXdDaGlsZChEYXRhUm93T3V0bGV0LCB7c3RhdGljOiB0cnVlfSkgX3Jvd091dGxldDogRGF0YVJvd091dGxldDtcclxuXHJcbiAgLyoqXHJcbiAgICogVGhlIGNvbHVtbiBkZWZpbml0aW9ucyBwcm92aWRlZCBieSB0aGUgdXNlciB0aGF0IGNvbnRhaW4gd2hhdCB0aGUgaGVhZGVyLCBkYXRhLCBhbmQgZm9vdGVyXHJcbiAgICogY2VsbHMgc2hvdWxkIHJlbmRlciBmb3IgZWFjaCBjb2x1bW4uXHJcbiAgICovXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNDb2x1bW5EZWYsIHtkZXNjZW5kYW50czogdHJ1ZX0pIF9jb250ZW50Q29sdW1uRGVmczogUXVlcnlMaXN0PER4Y0NvbHVtbkRlZj47XHJcblxyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgICBwcm90ZWN0ZWQgcmVhZG9ubHkgX2RpZmZlcnM6IEl0ZXJhYmxlRGlmZmVycyxcclxuICAgICAgcHJvdGVjdGVkIHJlYWRvbmx5IF9jaGFuZ2VEZXRlY3RvclJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYsXHJcbiAgICAgIHByb3RlY3RlZCByZWFkb25seSBfZWxlbWVudFJlZjogRWxlbWVudFJlZiwgQEF0dHJpYnV0ZSgncm9sZScpIHJvbGU6IHN0cmluZyxcclxuICAgICAgQE9wdGlvbmFsKCkgcHJvdGVjdGVkIHJlYWRvbmx5IF9kaXI6IERpcmVjdGlvbmFsaXR5LCBASW5qZWN0KERPQ1VNRU5UKSBfZG9jdW1lbnQ6IGFueSxcclxuICAgICAgcHJpdmF0ZSByZXNvbHZlcjogQ29tcG9uZW50RmFjdG9yeVJlc29sdmVyLCBcclxuICAgICAgcHJpdmF0ZSBwYWdpbmF0aW9uU2VydmljZTogUGFnaW5hdGlvblNlcnZpY2UsIHByaXZhdGUgc29ydFNlcnZpY2U6IFNvcnRTZXJ2aWNlKSB7XHJcblxyXG4gICAgaWYgKCFyb2xlKSB7XHJcbiAgICAgIHRoaXMuX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5zZXRBdHRyaWJ1dGUoJ3JvbGUnLCAnZ3JpZCcpO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuX2RvY3VtZW50ID0gX2RvY3VtZW50O1xyXG4gICAgdGhpcy5faXNOYXRpdmVIdG1sVGFibGUgPSB0aGlzLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQubm9kZU5hbWUgPT09ICdUQUJMRSc7XHJcblxyXG4gICAgdGhpcy5zZXRDbGFzc05hbWUoKTtcclxuXHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuXHJcbiAgICB0aGlzLmNvbGxlY3Rpb25EYXRhLm5leHQodGhpcy5jb2xsZWN0aW9uUmVzb3VyY2Uuc2xpY2UoMCwgdGhpcy5pdGVtc1BlclBhZ2UpKTtcclxuICAgIHRoaXMuZGF0YVNvdXJjZSA9ICBuZXcgVGFibGVEYXRhU291cmNlKHRoaXMuY29sbGVjdGlvbkRhdGEpO1xyXG4gICAgdGhpcy50b3RhbEl0ZW1zID0gdGhpcy5jb2xsZWN0aW9uUmVzb3VyY2UubGVuZ3RoO1xyXG5cclxuICAgIGlmICh0aGlzLl9pc05hdGl2ZUh0bWxUYWJsZSkge1xyXG4gICAgICB0aGlzLl9hcHBseU5hdGl2ZVRhYmxlU2VjdGlvbnMoKTtcclxuICAgIH1cclxuXHJcblxyXG4gICAgLy8gU2V0IHVwIHRoZSB0cmFja0J5IGZ1bmN0aW9uIHNvIHRoYXQgaXQgdXNlcyB0aGUgYFJlbmRlclJvd2AgYXMgaXRzIGlkZW50aXR5IGJ5IGRlZmF1bHQuIElmXHJcbiAgICAvLyB0aGUgdXNlciBoYXMgcHJvdmlkZWQgYSBjdXN0b20gdHJhY2tCeSwgcmV0dXJuIHRoZSByZXN1bHQgb2YgdGhhdCBmdW5jdGlvbiBhcyBldmFsdWF0ZWRcclxuICAgIC8vIHdpdGggdGhlIHZhbHVlcyBvZiB0aGUgYFJlbmRlclJvd2AncyBkYXRhIGFuZCBpbmRleC5cclxuICAgIHRoaXMuX2RhdGFEaWZmZXIgPSB0aGlzLl9kaWZmZXJzLmZpbmQoW10pLmNyZWF0ZSgoX2k6IG51bWJlciwgZGF0YVJvdzogUmVuZGVyUm93PFQ+KSA9PiB7XHJcbiAgICAgIHJldHVybiB0aGlzLnRyYWNrQnkgPyB0aGlzLnRyYWNrQnkoZGF0YVJvdy5kYXRhSW5kZXgsIGRhdGFSb3cuZGF0YSkgOiBkYXRhUm93O1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyQ29udGVudENoZWNrZWQoKSB7XHJcbiAgICAvLyBDYWNoZSB0aGUgcm93IGFuZCBjb2x1bW4gZGVmaW5pdGlvbnMgZ2F0aGVyZWQgYnkgQ29udGVudENoaWxkcmVuIGFuZCBwcm9ncmFtbWF0aWMgaW5qZWN0aW9uLlxyXG4gICAgLy90aGlzLl9jYWNoZVJvd0RlZnMoKTtcclxuICAgIHRoaXMuX2NhY2hlQ29sdW1uRGVmcygpO1xyXG4gICAvLyBSZW5kZXIgdXBkYXRlcyBpZiB0aGUgbGlzdCBvZiBjb2x1bW5zIGhhdmUgYmVlbiBjaGFuZ2VkIGZvciB0aGUgaGVhZGVyLCByb3csIG9yIGZvb3RlciBkZWZzLlxyXG5cclxuICAgIC8vIElmIHRoZXJlIGlzIGEgZGF0YSBzb3VyY2UgYW5kIHJvdyBkZWZpbml0aW9ucywgY29ubmVjdCB0byB0aGUgZGF0YSBzb3VyY2UgdW5sZXNzIGFcclxuICAgIC8vIGNvbm5lY3Rpb24gaGFzIGFscmVhZHkgYmVlbiBtYWRlLlxyXG4gICAgaWYgKHRoaXMuZGF0YVNvdXJjZSAgJiYgIXRoaXMuX3JlbmRlckNoYW5nZVN1YnNjcmlwdGlvbikge1xyXG4gICAgICB0aGlzLl9vYnNlcnZlUmVuZGVyQ2hhbmdlcygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLl9oZWFkZXJPdXRsZXQudmlld0NvbnRhaW5lci5jbGVhcigpO1xyXG4gICAgdGhpcy5fcm93T3V0bGV0LnZpZXdDb250YWluZXIuY2xlYXIoKTtcclxuICAgIHRoaXMuX2NhY2hlZFJlbmRlclJvd3NNYXAuY2xlYXIoKTtcclxuICAgIHRoaXMuX29uRGVzdHJveS5uZXh0KCk7XHJcbiAgICB0aGlzLl9vbkRlc3Ryb3kuY29tcGxldGUoKTtcclxuXHJcbiAgICBpZiAoaXNEYXRhU291cmNlKHRoaXMuZGF0YVNvdXJjZSkpIHtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRpc2Nvbm5lY3QodGhpcyk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZW5kZXJIZWFkZXJzKCl7XHJcbiAgICB0aGlzLl9oZWFkZXJPdXRsZXQudmlld0NvbnRhaW5lci5jbGVhcigpO1xyXG4gICAgaWYgKHRoaXMuX2NvbHVtbkRlZnNCeU5hbWUgIT09IG51bGwgKXtcclxuICAgICAgdGhpcy5fY29sdW1uRGVmc0J5TmFtZS5mb3JFYWNoKCh2YWx1ZTogRHhjQ29sdW1uRGVmICwga2V5OiBzdHJpbmcpID0+IHtcclxuICAgICAgICBjb25zdCBmYWN0b3J5ID0gdGhpcy5yZXNvbHZlci5yZXNvbHZlQ29tcG9uZW50RmFjdG9yeShEeGNIZWFkZXJSb3dDb21wb25lbnQpO1xyXG4gICAgICAgIGNvbnN0IHZpZXdSZWYgPSB0aGlzLl9oZWFkZXJPdXRsZXQudmlld0NvbnRhaW5lci5jcmVhdGVDb21wb25lbnQoZmFjdG9yeSk7XHJcbiAgICAgICAgdmlld1JlZi5pbnN0YW5jZS5jb2x1bW5OYW1lID0ga2V5O1xyXG4gICAgICAgIHZpZXdSZWYuaW5zdGFuY2UuaXNTb3J0YWJsZSA9IHZhbHVlLl9pc1NvcnRhYmxlOyAvL1NhdmUgaWYgaGVhZGVyIGlzIHNvcnRhYmxlIGluIHRoZSBjcmVhdGVkIGNvbXBvbmVudFxyXG4gICAgICAgIHZpZXdSZWYuaW5zdGFuY2Uuc3RhdGUgPSB0aGlzLmdldE1hcFN0YXRlSGVhZGVycygpLmdldChrZXkpOyAvL0dldCBoZWFkZXIncyBjdXJyZW50IHN0YXRlIGZvciBzb3J0aW5nIGFuZCBzYXZlIGl0IGluIHRoZSBjcmVhdGVkIGNvbXBvbmVudFxyXG4gICAgICAgIHZpZXdSZWYuaW5zdGFuY2UucGFyZW50Q2xhc3NOYW1lID0gdGhpcy5jbGFzc05hbWU7IC8vIGp1c3QgaW4gY2FzZSB0aGVyZSBhciBtb3JlIHRhYmxlcyBpbiB0aGUgcGFnZVxyXG4gICAgICAgIGlmICghdGhpcy5kaXNwbGF5ZWRDb2x1bW5zLmluY2x1ZGVzKGtleSkpe1xyXG4gICAgICAgICAgdGhpcy5kaXNwbGF5ZWRDb2x1bW5zLnB1c2goIGtleSApO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBSZW5kZXJzIHJvd3MgYmFzZWQgb24gdGhlIHRhYmxlJ3MgbGF0ZXN0IHNldCBvZiBkYXRhLCB3aGljaCB3YXMgZWl0aGVyIHByb3ZpZGVkIGRpcmVjdGx5IGFzIGFuXHJcbiAgICogaW5wdXQgb3IgcmV0cmlldmVkIHRocm91Z2ggYW4gT2JzZXJ2YWJsZSBzdHJlYW0gKGRpcmVjdGx5IG9yIGZyb20gYSBEYXRhU291cmNlKS5cclxuICAgKiBDaGVja3MgZm9yIGRpZmZlcmVuY2VzIGluIHRoZSBkYXRhIHNpbmNlIHRoZSBsYXN0IGRpZmYgdG8gcGVyZm9ybSBvbmx5IHRoZSBuZWNlc3NhcnlcclxuICAgKiBjaGFuZ2VzIChhZGQvcmVtb3ZlL21vdmUgcm93cykuXHJcbiAgICpcclxuICAgKiBJZiB0aGUgdGFibGUncyBkYXRhIHNvdXJjZSBpcyBhIERhdGFTb3VyY2Ugb3IgT2JzZXJ2YWJsZSwgdGhpcyB3aWxsIGJlIGludm9rZWQgYXV0b21hdGljYWxseVxyXG4gICAqIGVhY2ggdGltZSB0aGUgcHJvdmlkZWQgT2JzZXJ2YWJsZSBzdHJlYW0gZW1pdHMgYSBuZXcgZGF0YSBhcnJheS4gT3RoZXJ3aXNlIGlmIHlvdXIgZGF0YSBpc1xyXG4gICAqIGFuIGFycmF5LCB0aGlzIGZ1bmN0aW9uIHdpbGwgbmVlZCB0byBiZSBjYWxsZWQgdG8gcmVuZGVyIGFueSBjaGFuZ2VzLlxyXG4gICAqL1xyXG4gIHJlbmRlclJvd3MoKSB7XHJcbiAgICB0aGlzLl9yZW5kZXJSb3dzID0gdGhpcy5fZ2V0QWxsUmVuZGVyUm93cygpO1xyXG4gICAgY29uc3QgY2hhbmdlcyA9IHRoaXMuX2RhdGFEaWZmZXIuZGlmZih0aGlzLl9yZW5kZXJSb3dzKTtcclxuICAgIGlmICghY2hhbmdlcykge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcbiAgICBjb25zdCB2aWV3Q29udGFpbmVyID0gdGhpcy5fcm93T3V0bGV0LnZpZXdDb250YWluZXI7XHJcbiAgICBjaGFuZ2VzLmZvckVhY2hPcGVyYXRpb24oXHJcbiAgICAgICAgKHJlY29yZDogSXRlcmFibGVDaGFuZ2VSZWNvcmQ8UmVuZGVyUm93PFQ+PiwgcHJldkluZGV4OiBudW1iZXJ8bnVsbCxcclxuICAgICAgICAgY3VycmVudEluZGV4OiBudW1iZXJ8bnVsbCkgPT4ge1xyXG4gICAgICAgICAgaWYgKHJlY29yZC5wcmV2aW91c0luZGV4ID09IG51bGwpIHtcclxuICAgICAgICAgICAgdGhpcy5faW5zZXJ0Um93KHJlY29yZC5pdGVtLCBjdXJyZW50SW5kZXghKTtcclxuICAgICAgICAgIH0gZWxzZSBpZiAoY3VycmVudEluZGV4ID09IG51bGwpIHtcclxuICAgICAgICAgICAgdmlld0NvbnRhaW5lci5yZW1vdmUocHJldkluZGV4ISk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBjb25zdCB2aWV3ID0gPFJvd1ZpZXdSZWY8VD4+dmlld0NvbnRhaW5lci5nZXQocHJldkluZGV4ISk7XHJcbiAgICAgICAgICAgIHZpZXdDb250YWluZXIubW92ZSh2aWV3ISwgY3VycmVudEluZGV4KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9KTtcclxuXHJcbiAgICAvLyBVcGRhdGUgdGhlIG1ldGEgY29udGV4dCBvZiBhIHJvdydzIGNvbnRleHQgZGF0YSAoaW5kZXgsIGNvdW50LCBmaXJzdCwgbGFzdCwgLi4uKVxyXG4gICAgdGhpcy5fdXBkYXRlUm93SW5kZXhDb250ZXh0KCk7XHJcblxyXG4gICAgLy8gVXBkYXRlIHJvd3MgdGhhdCBkaWQgbm90IGdldCBhZGRlZC9yZW1vdmVkL21vdmVkIGJ1dCBtYXkgaGF2ZSBoYWQgdGhlaXIgaWRlbnRpdHkgY2hhbmdlZCxcclxuICAgIC8vIGUuZy4gaWYgdHJhY2tCeSBtYXRjaGVkIGRhdGEgb24gc29tZSBwcm9wZXJ0eSBidXQgdGhlIGFjdHVhbCBkYXRhIHJlZmVyZW5jZSBjaGFuZ2VkLlxyXG4gICAgY2hhbmdlcy5mb3JFYWNoSWRlbnRpdHlDaGFuZ2UoKHJlY29yZDogSXRlcmFibGVDaGFuZ2VSZWNvcmQ8UmVuZGVyUm93PFQ+PikgPT4ge1xyXG4gICAgICBjb25zdCByb3dWaWV3ID0gPFJvd1ZpZXdSZWY8VD4+dmlld0NvbnRhaW5lci5nZXQocmVjb3JkLmN1cnJlbnRJbmRleCEpO1xyXG4gICAgICByb3dWaWV3LmNvbnRleHQuJGltcGxpY2l0ID0gcmVjb3JkLml0ZW0uZGF0YTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgLyoqXHJcbiAgICogR2V0IHRoZSBsaXN0IG9mIFJlbmRlclJvdyBvYmplY3RzIHRvIHJlbmRlciBhY2NvcmRpbmcgdG8gdGhlIGN1cnJlbnQgbGlzdCBvZiBkYXRhIGFuZCBkZWZpbmVkXHJcbiAgICogcm93IGRlZmluaXRpb25zLiBJZiB0aGUgcHJldmlvdXMgbGlzdCBhbHJlYWR5IGNvbnRhaW5lZCBhIHBhcnRpY3VsYXIgcGFpciwgaXQgc2hvdWxkIGJlIHJldXNlZFxyXG4gICAqIHNvIHRoYXQgdGhlIGRpZmZlciBlcXVhdGVzIHRoZWlyIHJlZmVyZW5jZXMuXHJcbiAgICovXHJcbiAgcHJpdmF0ZSBfZ2V0QWxsUmVuZGVyUm93cygpOiBSZW5kZXJSb3c8VD5bXSB7XHJcbiAgICBjb25zdCByZW5kZXJSb3dzOiBSZW5kZXJSb3c8VD5bXSA9IFtdO1xyXG5cclxuICAgIC8vIFN0b3JlIHRoZSBjYWNoZSBhbmQgY3JlYXRlIGEgbmV3IG9uZS4gQW55IHJlLXVzZWQgUmVuZGVyUm93IG9iamVjdHMgd2lsbCBiZSBtb3ZlZCBpbnRvIHRoZVxyXG4gICAgLy8gbmV3IGNhY2hlIHdoaWxlIHVudXNlZCBvbmVzIGNhbiBiZSBwaWNrZWQgdXAgYnkgZ2FyYmFnZSBjb2xsZWN0aW9uLlxyXG4gICAgY29uc3QgcHJldkNhY2hlZFJlbmRlclJvd3MgPSB0aGlzLl9jYWNoZWRSZW5kZXJSb3dzTWFwO1xyXG4gICAgdGhpcy5fY2FjaGVkUmVuZGVyUm93c01hcCA9IG5ldyBNYXAoKTtcclxuXHJcbiAgICAvLyBGb3IgZWFjaCBkYXRhIG9iamVjdCwgZ2V0IHRoZSBsaXN0IG9mIHJvd3MgdGhhdCBzaG91bGQgYmUgcmVuZGVyZWQsIHJlcHJlc2VudGVkIGJ5IHRoZVxyXG4gICAgLy8gcmVzcGVjdGl2ZSBgUmVuZGVyUm93YCBvYmplY3Qgd2hpY2ggaXMgdGhlIHBhaXIgb2YgYGRhdGFgIGFuZCBgQ2RrUm93RGVmYC5cclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5fZGF0YS5sZW5ndGg7IGkrKykge1xyXG4gICAgICBsZXQgZGF0YSA9IHRoaXMuX2RhdGFbaV07XHJcbiAgICAgIGNvbnN0IHJlbmRlclJvd3NGb3JEYXRhID0gdGhpcy5fZ2V0UmVuZGVyUm93c0ZvckRhdGEoZGF0YSwgaSwgcHJldkNhY2hlZFJlbmRlclJvd3MuZ2V0KGRhdGEpKTtcclxuXHJcbiAgICAgIGlmICghdGhpcy5fY2FjaGVkUmVuZGVyUm93c01hcC5oYXMoZGF0YSkpIHtcclxuICAgICAgICB0aGlzLl9jYWNoZWRSZW5kZXJSb3dzTWFwLnNldChkYXRhLCBuZXcgV2Vha01hcCgpKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgZm9yIChsZXQgaiA9IDA7IGogPCByZW5kZXJSb3dzRm9yRGF0YS5sZW5ndGg7IGorKykge1xyXG4gICAgICAgIGxldCByZW5kZXJSb3cgPSByZW5kZXJSb3dzRm9yRGF0YVtqXTtcclxuICAgICAgICBjb25zdCBjYWNoZSA9IHRoaXMuX2NhY2hlZFJlbmRlclJvd3NNYXAuZ2V0KHJlbmRlclJvdy5kYXRhKSE7XHJcbiAgICAgICAgaWYgKGNhY2hlLmhhcyhyZW5kZXJSb3cuZGF0YSkpIHtcclxuICAgICAgICAgIGNhY2hlLmdldChyZW5kZXJSb3cuZGF0YSkhLnB1c2gocmVuZGVyUm93KTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgY2FjaGUuc2V0KHJlbmRlclJvdy5kYXRhLCBbcmVuZGVyUm93XSk7XHJcbiAgICAgICAgICByZW5kZXJSb3dzLnB1c2gocmVuZGVyUm93KTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH1cclxuXHJcbiAgICByZXR1cm4gcmVuZGVyUm93cztcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIEdldHMgYSBsaXN0IG9mIGBSZW5kZXJSb3c8VD5gIGZvciB0aGUgcHJvdmlkZWQgZGF0YSBvYmplY3QgYW5kIGFueSBgRHhjUm93RGVmYCBvYmplY3RzIHRoYXRcclxuICAgKiBzaG91bGQgYmUgcmVuZGVyZWQgZm9yIHRoaXMgZGF0YS4gUmV1c2VzIHRoZSBjYWNoZWQgUmVuZGVyUm93IG9iamVjdHMgaWYgdGhleSBtYXRjaCB0aGUgc2FtZVxyXG4gICAqIGAoVCwgRHhjUm93RGVmKWAgcGFpci5cclxuICAgKi9cclxuICBwcml2YXRlIF9nZXRSZW5kZXJSb3dzRm9yRGF0YShcclxuICAgICAgZGF0YTogVCwgZGF0YUluZGV4OiBudW1iZXIsIGNhY2hlPzogV2Vha01hcDxPYmplY3QsIFJlbmRlclJvdzxUPltdPik6IFJlbmRlclJvdzxUPltdIHtcclxuXHJcbiAgICByZXR1cm4gdGhpcy5kaXNwbGF5ZWRDb2x1bW5zLm1hcChyb3dEZWYgPT4ge1xyXG4gICAgICBjb25zdCBjYWNoZWRSZW5kZXJSb3dzID0gKGNhY2hlICYmIGNhY2hlLmhhcyhyb3dEZWYpKSA/IGNhY2hlLmdldChyb3dEZWYpISA6IFtdO1xyXG4gICAgICBpZiAoY2FjaGVkUmVuZGVyUm93cy5sZW5ndGgpIHtcclxuICAgICAgICBjb25zdCBkYXRhUm93ID0gY2FjaGVkUmVuZGVyUm93cy5zaGlmdCgpITtcclxuICAgICAgICBkYXRhUm93LmRhdGFJbmRleCA9IGRhdGFJbmRleDtcclxuICAgICAgICByZXR1cm4gZGF0YVJvdztcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICByZXR1cm4ge2RhdGEsIHJvd0RlZiwgZGF0YUluZGV4fTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICAvKiogVXBkYXRlIHRoZSBtYXAgY29udGFpbmluZyB0aGUgY29udGVudCdzIGNvbHVtbiBkZWZpbml0aW9ucy4gKi9cclxuICBwcml2YXRlIF9jYWNoZUNvbHVtbkRlZnMoKSB7XHJcbiAgICB0aGlzLl9jb2x1bW5EZWZzQnlOYW1lLmNsZWFyKCk7XHJcbiAgICBjb25zdCBjb2x1bW5EZWZzID0gbWVyZ2VBcnJheUFuZFNldChcclxuICAgICAgICB0aGlzLl9nZXRPd25EZWZzKHRoaXMuX2NvbnRlbnRDb2x1bW5EZWZzKSwgdGhpcy5fY3VzdG9tQ29sdW1uRGVmcyk7XHJcbiAgICBjb2x1bW5EZWZzLmZvckVhY2goY29sdW1uRGVmID0+IHtcclxuICAgICAgLy8gaWYgKHRoaXMuX2NvbHVtbkRlZnNCeU5hbWUuaGFzKGNvbHVtbkRlZi5uYW1lKSkge1xyXG4gICAgICAvLyAgIHRocm93IGdldFRhYmxlRHVwbGljYXRlQ29sdW1uTmFtZUVycm9yKGNvbHVtbkRlZi5uYW1lKTtcclxuICAgICAgLy8gfVxyXG4gICAgICB0aGlzLl9jb2x1bW5EZWZzQnlOYW1lLnNldChjb2x1bW5EZWYubmFtZSwgY29sdW1uRGVmKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNldCB1cCBhIHN1YnNjcmlwdGlvbiBmb3IgdGhlIGRhdGEgcHJvdmlkZWQgYnkgdGhlIGRhdGEgc291cmNlLiAqL1xyXG4gIHByaXZhdGUgX29ic2VydmVSZW5kZXJDaGFuZ2VzKCkge1xyXG4gICAgLy8gSWYgbm8gZGF0YSBzb3VyY2UgaGFzIGJlZW4gc2V0LCB0aGVyZSBpcyBub3RoaW5nIHRvIG9ic2VydmUgZm9yIGNoYW5nZXMuXHJcbiAgICBpZiAoIXRoaXMuZGF0YVNvdXJjZSkge1xyXG4gICAgICByZXR1cm47XHJcbiAgICB9XHJcblxyXG4gICAgbGV0IGRhdGFTdHJlYW06IE9ic2VydmFibGU8VFtdfFJlYWRvbmx5QXJyYXk8VD4+fHVuZGVmaW5lZDtcclxuXHJcbiAgICBpZiAoaXNEYXRhU291cmNlKHRoaXMuZGF0YVNvdXJjZSkpIHtcclxuICAgICAgZGF0YVN0cmVhbSA9IHRoaXMuZGF0YVNvdXJjZS5jb25uZWN0KHRoaXMpO1xyXG4gICAgfSBlbHNlIGlmIChpc09ic2VydmFibGUodGhpcy5kYXRhU291cmNlKSkge1xyXG4gICAgICBkYXRhU3RyZWFtID0gdGhpcy5kYXRhU291cmNlO1xyXG4gICAgfSBlbHNlIGlmIChBcnJheS5pc0FycmF5KHRoaXMuZGF0YVNvdXJjZSkpIHtcclxuICAgICAgZGF0YVN0cmVhbSA9IG9ic2VydmFibGVPZih0aGlzLmRhdGFTb3VyY2UpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChkYXRhU3RyZWFtID09PSB1bmRlZmluZWQpIHtcclxuICAgICAgdGhyb3cgZ2V0VGFibGVVbmtub3duRGF0YVNvdXJjZUVycm9yKCk7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5fcmVuZGVyQ2hhbmdlU3Vic2NyaXB0aW9uID0gZGF0YVN0cmVhbS5waXBlKHRha2VVbnRpbCh0aGlzLl9vbkRlc3Ryb3kpKS5zdWJzY3JpYmUoZGF0YSA9PiB7XHJcbiAgICAgIHRoaXMuX2RhdGEgPSBkYXRhIHx8IFtdO1xyXG4gICAgICB0aGlzLnJlbmRlckhlYWRlcnMoKTtcclxuICAgICAgdGhpcy5yZW5kZXJSb3dzKCk7XHJcbiAgICB9KTtcclxuICBcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIENyZWF0ZSB0aGUgZW1iZWRkZWQgdmlldyBmb3IgdGhlIGRhdGEgcm93IHRlbXBsYXRlIGFuZCBwbGFjZSBpdCBpbiB0aGUgY29ycmVjdCBpbmRleCBsb2NhdGlvblxyXG4gICAqIHdpdGhpbiB0aGUgZGF0YSByb3cgdmlldyBjb250YWluZXIuXHJcbiAgICovXHJcbiAgcHJpdmF0ZSBfaW5zZXJ0Um93KHJlbmRlclJvdzogUmVuZGVyUm93PFQ+LCByZW5kZXJJbmRleDogbnVtYmVyKSB7XHJcbiAgICBjb25zdCBjb250ZXh0OiBSb3dDb250ZXh0PFQ+ID0geyRpbXBsaWNpdDogcmVuZGVyUm93LmRhdGF9O1xyXG4gICAgdGhpcy5fcmVuZGVyUm93KHRoaXMuX3Jvd091dGxldCxyZW5kZXJSb3csIHJlbmRlckluZGV4LCBjb250ZXh0KTtcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIENyZWF0ZXMgYSBuZXcgcm93IHRlbXBsYXRlIGluIHRoZSBvdXRsZXQgYW5kIGZpbGxzIGl0IHdpdGggdGhlIHNldCBvZiBjZWxsIHRlbXBsYXRlcy5cclxuICAgKiBPcHRpb25hbGx5IHRha2VzIGEgY29udGV4dCB0byBwcm92aWRlIHRvIHRoZSByb3cgYW5kIGNlbGxzLCBhcyB3ZWxsIGFzIGFuIG9wdGlvbmFsIGluZGV4XHJcbiAgICogb2Ygd2hlcmUgdG8gcGxhY2UgdGhlIG5ldyByb3cgdGVtcGxhdGUgaW4gdGhlIG91dGxldC5cclxuICAgKi9cclxuICBwcml2YXRlIF9yZW5kZXJSb3coXHJcbiAgICAgIG91dGxldDogUm93T3V0bGV0LHJlbmRlclJvdzogT2JqZWN0LCBpbmRleDogbnVtYmVyLCBjb250ZXh0OiBSb3dDb250ZXh0PFQ+ID0ge30pIHtcclxuICAgIC8vIFRPRE8oYW5kcmV3c2VndWluKTogZW5mb3JjZSB0aGF0IG9uZSBvdXRsZXQgd2FzIGluc3RhbnRpYXRlZCBmcm9tIGNyZWF0ZUVtYmVkZGVkVmlld1xyXG4gICAgY29uc3QgZmFjdG9yeSA9IHRoaXMucmVzb2x2ZXIucmVzb2x2ZUNvbXBvbmVudEZhY3RvcnkoRHhjUm93Q29tcG9uZW50KTtcclxuICAgIG91dGxldC52aWV3Q29udGFpbmVyLmNyZWF0ZUNvbXBvbmVudChmYWN0b3J5LCBpbmRleCk7XHJcbiAgICAvL291dGxldC52aWV3Q29udGFpbmVyLmNyZWF0ZUVtYmVkZGVkVmlldyh0aGlzLmNka1Jvdy50ZW1wbGF0ZSwgY29udGV4dCwgaW5kZXgpO1xyXG5cclxuICAgIGZvciAobGV0IGNlbGxUZW1wbGF0ZSBvZiB0aGlzLl9nZXRDZWxsVGVtcGxhdGVzKHJlbmRlclJvdykpIHtcclxuICAgICAgaWYgKER4Y0NlbGxPdXRsZXQubW9zdFJlY2VudENlbGxPdXRsZXQpIHtcclxuICAgICAgICBEeGNDZWxsT3V0bGV0Lm1vc3RSZWNlbnRDZWxsT3V0bGV0Ll92aWV3Q29udGFpbmVyLmNyZWF0ZUVtYmVkZGVkVmlldyhjZWxsVGVtcGxhdGUsIGNvbnRleHQpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5fY2hhbmdlRGV0ZWN0b3JSZWYubWFya0ZvckNoZWNrKCk7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBVcGRhdGVzIHRoZSBpbmRleC1yZWxhdGVkIGNvbnRleHQgZm9yIGVhY2ggcm93IHRvIHJlZmxlY3QgYW55IGNoYW5nZXMgaW4gdGhlIGluZGV4IG9mIHRoZSByb3dzLFxyXG4gICAqIGUuZy4gZmlyc3QvbGFzdC9ldmVuL29kZC5cclxuICAgKi9cclxuICBwcml2YXRlIF91cGRhdGVSb3dJbmRleENvbnRleHQoKSB7XHJcbiAgICBjb25zdCB2aWV3Q29udGFpbmVyID0gdGhpcy5fcm93T3V0bGV0LnZpZXdDb250YWluZXI7XHJcbiAgICBmb3IgKGxldCByZW5kZXJJbmRleCA9IDAsIGNvdW50ID0gdmlld0NvbnRhaW5lci5sZW5ndGg7IHJlbmRlckluZGV4IDwgY291bnQ7IHJlbmRlckluZGV4KyspIHtcclxuICAgICAgY29uc3Qgdmlld1JlZiA9IHZpZXdDb250YWluZXIuZ2V0KHJlbmRlckluZGV4KSBhcyBSb3dWaWV3UmVmPFQ+O1xyXG4gICAgICBjb25zdCBjb250ZXh0ID0gdmlld1JlZi5jb250ZXh0IGFzIFJvd0NvbnRleHQ8VD47XHJcbiAgICAgIGNvbnRleHQuY291bnQgPSBjb3VudDtcclxuICAgICAgY29udGV4dC5maXJzdCA9IHJlbmRlckluZGV4ID09PSAwO1xyXG4gICAgICBjb250ZXh0Lmxhc3QgPSByZW5kZXJJbmRleCA9PT0gY291bnQgLSAxO1xyXG4gICAgICBjb250ZXh0LmV2ZW4gPSByZW5kZXJJbmRleCAlIDIgPT09IDA7XHJcbiAgICAgIGNvbnRleHQub2RkID0gIWNvbnRleHQuZXZlbjtcclxuICAgICAgY29udGV4dC5pbmRleCA9IHRoaXMuX3JlbmRlclJvd3NbcmVuZGVySW5kZXhdLmRhdGFJbmRleDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8qKiBHZXRzIHRoZSBjb2x1bW4gZGVmaW5pdGlvbnMgZm9yIHRoZSBwcm92aWRlZCByb3cgZGVmLiAqL1xyXG4gIHByaXZhdGUgX2dldENlbGxUZW1wbGF0ZXMocm93RGVmOiBPYmplY3QpOiBUZW1wbGF0ZVJlZjxhbnk+W10ge1xyXG4gICAgaWYgKCFyb3dEZWYgfHwgIXRoaXMuZGlzcGxheWVkQ29sdW1ucykge1xyXG4gICAgICByZXR1cm4gW107XHJcbiAgICB9XHJcbiAgICByZXR1cm4gQXJyYXkuZnJvbSh0aGlzLmRpc3BsYXllZENvbHVtbnMsIGNvbHVtbklkID0+IHtcclxuICAgICAgY29uc3QgY29sdW1uID0gdGhpcy5fY29sdW1uRGVmc0J5TmFtZS5nZXQoY29sdW1uSWQpO1xyXG5cclxuICAgICAgcmV0dXJuIGNvbHVtbi5jZWxsLnRlbXBsYXRlO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICAvKiogQWRkcyBuYXRpdmUgdGFibGUgc2VjdGlvbnMgKGUuZy4gdGJvZHkpIGFuZCBtb3ZlcyB0aGUgcm93IG91dGxldHMgaW50byB0aGVtLiAqL1xyXG4gIHByaXZhdGUgX2FwcGx5TmF0aXZlVGFibGVTZWN0aW9ucygpIHtcclxuICAgIGNvbnN0IGRvY3VtZW50RnJhZ21lbnQgPSB0aGlzLl9kb2N1bWVudC5jcmVhdGVEb2N1bWVudEZyYWdtZW50KCk7XHJcbiAgICBjb25zdCBzZWN0aW9ucyA9IFtcclxuICAgICAgLy8ge3RhZzogJ3RoZWFkJywgb3V0bGV0OiB0aGlzLl9oZWFkZXJSb3dPdXRsZXR9LFxyXG4gICAgICB7dGFnOiAndGJvZHknLCBvdXRsZXQ6IHRoaXMuX3Jvd091dGxldH1cclxuICAgIF07XHJcblxyXG4gICAgZm9yIChjb25zdCBzZWN0aW9uIG9mIHNlY3Rpb25zKSB7XHJcbiAgICAgIGNvbnN0IGVsZW1lbnQgPSB0aGlzLl9kb2N1bWVudC5jcmVhdGVFbGVtZW50KHNlY3Rpb24udGFnKTtcclxuICAgICAgZWxlbWVudC5zZXRBdHRyaWJ1dGUoJ3JvbGUnLCAncm93Z3JvdXAnKTtcclxuICAgICAgZWxlbWVudC5hcHBlbmRDaGlsZChzZWN0aW9uLm91dGxldC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQpO1xyXG4gICAgICBkb2N1bWVudEZyYWdtZW50LmFwcGVuZENoaWxkKGVsZW1lbnQpO1xyXG4gICAgfVxyXG5cclxuICAgIC8vIFVzZSBhIERvY3VtZW50RnJhZ21lbnQgc28gd2UgZG9uJ3QgaGl0IHRoZSBET00gb24gZWFjaCBpdGVyYXRpb24uXHJcbiAgICB0aGlzLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuYXBwZW5kQ2hpbGQoZG9jdW1lbnRGcmFnbWVudCk7XHJcbiAgfVxyXG5cclxuICAvKiogRmlsdGVycyBkZWZpbml0aW9ucyB0aGF0IGJlbG9uZyB0byB0aGlzIHRhYmxlIGZyb20gYSBRdWVyeUxpc3QuICovXHJcbiAgcHJpdmF0ZSBfZ2V0T3duRGVmczxJIGV4dGVuZHMge190YWJsZT86IGFueX0+KGl0ZW1zOiBRdWVyeUxpc3Q8ST4pOiBJW10ge1xyXG4gICAgcmV0dXJuIGl0ZW1zLmZpbHRlcihpdGVtID0+ICFpdGVtLl90YWJsZSB8fCBpdGVtLl90YWJsZSA9PT0gdGhpcyk7XHJcbiAgfVxyXG5cclxuICAvKiogQ2FsY3VsYXRlIHBhZ2luYXRpb24gZm9yIHRoZSBkYXRhIGRpc3BsYXllZCBpbiB0aGUgdGFibGUgYWZ0ZXIgY2xpY2sgZXZlbnQgKi9cclxuICBuYXZpZ2F0ZShwYWdlOiBudW1iZXIsIG9wZXJhdGlvbjpzdHJpbmcpe1xyXG4gICAgdGhpcy5wYWdlPXBhZ2U7XHJcbiAgICB0aGlzLnBhZ2luYXRpb25TZXJ2aWNlLmNhbGN1bGF0ZVBhZ2luYXRpb24odGhpcy5wYWdlLCB0aGlzLml0ZW1zUGVyUGFnZSwgKHBhcmFtZXRlcnMpID0+IHsgICAgICAgICBcclxuICAgICAgdGhpcy5jb2xsZWN0aW9uRGF0YS5uZXh0KHRoaXMuY29sbGVjdGlvblJlc291cmNlLnNsaWNlKHBhcmFtZXRlcnMuc3RhcnQscGFyYW1ldGVycy5lbmQpKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNldCB0byBkZWZhdWx0IG90aGVycyBoZWFkZXIncyBzdGF0ZXMgaWYgdGhleSBhcmUgZGlmZmVyZW50IHRvIGRlZmF1bHQgc3RhdGUgKFwidXBcIiBvciBcImRvd25cIikuICovXHJcbiAgcmVtb3ZlT3RoZXJTb3J0cyhhY3R1YWxJZEhlYWRlcil7XHJcbiAgICB0aGlzLl9hbGxPcmRlcmluZ1JlZnMuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgbGV0IG5hdGl2ZUVsZW1lbnQgPSBlbGVtZW50LmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudDtcclxuICAgICAgaWYoYWN0dWFsSWRIZWFkZXIgIT0gbmF0aXZlRWxlbWVudC5pZCl7XHJcbiAgICAgICAgbGV0IHN0YXRlRWxlbWVudCA9IG5hdGl2ZUVsZW1lbnQuZ2V0QXR0cmlidXRlKFwic3RhdGVcIik7XHJcbiAgICAgICAgaWYoc3RhdGVFbGVtZW50ID09PSBcInVwXCIgfHwgc3RhdGVFbGVtZW50ID09PSBcImRvd25cIil7XHJcbiAgICAgICAgICB0aGlzLnNvcnRTZXJ2aWNlLnJlbW92ZU90aGVyU29ydGluZ3MobmF0aXZlRWxlbWVudC5pZCk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpOiB2b2lkIHtcclxuICAgIHRoaXMuc2V0RGVmYXVsdFN0YXRlSGVhZGVycygpO1xyXG4gIH1cclxuXHJcbiAgLyoqIFNldCB0byBkZWZhdWx0IGFsbCBoZWFkZXJzIHRoYXQgYXJlIHNvcnRhYmxlLiAqL1xyXG4gIHNldERlZmF1bHRTdGF0ZUhlYWRlcnMoKXtcclxuICAgIHRoaXMuX2FsbE9yZGVyaW5nUmVmcy5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICBsZXQgaWQgPSBlbGVtZW50LmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDtcclxuICAgICAgbGV0IGNvbHVtbk5hbWUgPSBpZC5zcGxpdChcIi1cIilbMV07XHJcbiAgICAgIHRoaXMuc29ydFNlcnZpY2UubWFwU3RhdGVzSGVhZGVycy5zZXQoY29sdW1uTmFtZSwgXCJkZWZhdWx0XCIpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICAvKiogUmVnaXN0ZXIgYWxsIG9yZGVyaW5nIGRpcmVjdGl2ZXMgcmVmZXJlbmNlcy4gKi9cclxuICByZWdpc3Rlck9yZGVyaW5nUmVmKHJlZjogT3JkZXJpbmcpIHtcclxuICAgIHRoaXMuX2FsbE9yZGVyaW5nUmVmcy5wdXNoKHJlZik7XHJcbiAgfVxyXG5cclxuICAvKiogU29ydCByb3cgZWxlbWVudHMgZnJvbSBnaXZlbiBjb2x1bW4gZGVwZW5kaW5nIG9uIGdpdmVuIHN0YXRlLiAqL1xyXG4gIHNvcnRDZWxscyhjb2x1bW5OYW1lLHN0YXRlKSB7XHJcbiAgICBsZXQgc3RhcnQgPSB0aGlzLnBhZ2luYXRpb25TZXJ2aWNlLmdldEN1cnJlbnRTdGFydCgpO1xyXG4gICAgbGV0IGVuZCA9IHRoaXMucGFnaW5hdGlvblNlcnZpY2UuZ2V0Q3VycmVudEVuZCgpO1xyXG4gICAgbGV0IGxpc3Q7XHJcbiAgICBpZihzdGF0ZSA9PT0gXCJ1cFwiKXtcclxuICAgICAgbGlzdCA9IHRoaXMuYXNjU29ydChjb2x1bW5OYW1lLCBzdGFydCwgZW5kKTtcclxuICAgIH1cclxuICAgIGVsc2UgaWYoc3RhdGUgPT09IFwiZG93blwiKXtcclxuICAgICAgbGlzdCA9IHRoaXMuZGVzY1NvcnQoY29sdW1uTmFtZSwgc3RhcnQsIGVuZCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNvbGxlY3Rpb25EYXRhLm5leHQobGlzdCk7XHJcbiAgfVxyXG5cclxuICAvKiogU29ydCByb3cgZWxlbWVudHMgYnkgYXNjZW5kYW50ICovXHJcbiAgYXNjU29ydChjb2x1bW5OYW1lLCBzdGFydCwgZW5kKXtcclxuICAgIHJldHVybiB0aGlzLnNvcnRTZXJ2aWNlLmdldFNvcnRlZExpc3QodGhpcy5jb2xsZWN0aW9uUmVzb3VyY2UsY29sdW1uTmFtZSwnYXNjJykuc2xpY2Uoc3RhcnQsIGVuZCk7XHJcbiAgfVxyXG5cclxuICAvKiogU29ydCByb3cgZWxlbWVudHMgYnkgZGVzY2VuZGFudCAqL1xyXG4gIGRlc2NTb3J0KGNvbHVtbk5hbWUsIHN0YXJ0LCBlbmQpe1xyXG4gICAgcmV0dXJuIHRoaXMuc29ydFNlcnZpY2UuZ2V0U29ydGVkTGlzdCh0aGlzLmNvbGxlY3Rpb25SZXNvdXJjZSxjb2x1bW5OYW1lLCdkZXNjJykuc2xpY2Uoc3RhcnQsIGVuZCk7XHJcbiAgfVxyXG5cclxuICAvKiogQ2hhbmdlIGljb24gdG8gdXAgaWNvbiAqL1xyXG4gIGNoYW5nZUFzY0ljb24oZWw6IE9yZGVyaW5nKXtcclxuICAgIHRoaXMuc29ydFNlcnZpY2Uuc2V0QXNjSWNvblNvcnQoZWwpO1xyXG4gIH1cclxuXHJcbiAgLyoqIENoYW5nZSBpY29uIHRvIGRvd24gaWNvbiAqL1xyXG4gIGNoYW5nZURlc2NJY29uKGVsOiBPcmRlcmluZyl7XHJcbiAgICB0aGlzLnNvcnRTZXJ2aWNlLnNldERlc2NJY29uU29ydChlbCk7XHJcbiAgfVxyXG5cclxuICAvKiogQ2hhbmdlIGljb24gdG8gZGVmYXVsdCBpY29uICovXHJcbiAgY2hhbmdlRGVmYXVsdEljb24oZWw6IE9yZGVyaW5nKXtcclxuICAgIHRoaXMuc29ydFNlcnZpY2Uuc2V0RGVmYXVsdEljb25Tb3J0KGVsKTtcclxuICB9XHJcblxyXG4gIC8qKiBSZXR1cm4gbWFwIHdpdGggaGVhZGVyJ3Mgc3RhdGVzICovXHJcbiAgZ2V0TWFwU3RhdGVIZWFkZXJzKCl7XHJcbiAgICByZXR1cm4gdGhpcy5zb3J0U2VydmljZS5tYXBTdGF0ZXNIZWFkZXJzO1xyXG4gIH1cclxuXHJcbiAgLy9JdCBpcyBuZWVkZWQgdG8gZ2l2ZSBhIHVuaXF1ZSBpZCB0byB0aGUgcmVzdWx0c2V0IHRhYmxlXHJcbiAgc2V0Q2xhc3NOYW1lKCl7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IE1hdGgucm91bmQoTWF0aC5yYW5kb20oKSAqIDEwMDAwMDAwMDAwMCk7XHJcbiAgICBsZXQgZWxlbWVudCA9IGRvY3VtZW50LmdldEVsZW1lbnRzQnlDbGFzc05hbWUodGhpcy5jbGFzc05hbWUpWzBdO1xyXG4gICAgd2hpbGUoZWxlbWVudCAhPSB1bmRlZmluZWQpe1xyXG4gICAgICB0aGlzLmNsYXNzTmFtZSA9IE1hdGgucm91bmQoTWF0aC5yYW5kb20oKSAqIDEwMDAwMDAwMDAwMCk7XHJcbiAgICAgIGVsZW1lbnQgPSBkb2N1bWVudC5nZXRFbGVtZW50c0J5Q2xhc3NOYW1lKHRoaXMuY2xhc3NOYW1lKVswXTtcclxuICAgIH1cclxuICB9XHJcblxyXG5cclxufVxyXG5cclxuLyoqIFV0aWxpdHkgZnVuY3Rpb24gdGhhdCBnZXRzIGEgbWVyZ2VkIGxpc3Qgb2YgdGhlIGVudHJpZXMgaW4gYW4gYXJyYXkgYW5kIHZhbHVlcyBvZiBhIFNldC4gKi9cclxuZnVuY3Rpb24gbWVyZ2VBcnJheUFuZFNldDxUPihhcnJheTogVFtdLCBzZXQ6IFNldDxUPik6IFRbXSB7XHJcbiAgcmV0dXJuIGFycmF5LmNvbmNhdChBcnJheS5mcm9tKHNldCkpO1xyXG59XHJcblxyXG5cclxuZXhwb3J0IGNsYXNzIFRhYmxlRGF0YVNvdXJjZSBleHRlbmRzIERhdGFTb3VyY2U8YW55PiB7XHJcbiAgLyoqIFN0cmVhbSBvZiBkYXRhIHRoYXQgaXMgcHJvdmlkZWQgdG8gdGhlIHRhYmxlLiAqL1xyXG5cclxuICBwdWJsaWMgZGF0YSA9IG5ldyBCZWhhdmlvclN1YmplY3Q8W10+KFtdKTtcclxuXHJcbiAgY29uc3RydWN0b3IoaXRlbXMpe1xyXG4gICAgc3VwZXIoKTtcclxuICAgIHRoaXMuZGF0YSA9IGl0ZW1zO1xyXG4gIH1cclxuXHJcblxyXG4gIGdldERhdGEoKXtcclxuICAgIHJldHVybiB0aGlzLmRhdGE7XHJcbiAgfVxyXG5cclxuICAvKiogQ29ubmVjdCBmdW5jdGlvbiBjYWxsZWQgYnkgdGhlIHRhYmxlIHRvIHJldHJpZXZlIG9uZSBzdHJlYW0gY29udGFpbmluZyB0aGUgZGF0YSB0byByZW5kZXIuICovXHJcbiAgY29ubmVjdCgpOiBPYnNlcnZhYmxlPFtdPiB7XHJcbiAgICByZXR1cm4gdGhpcy5kYXRhO1xyXG4gIH1cclxuXHJcbiAgZGlzY29ubmVjdCgpIHt9XHJcbn1cclxuIl19