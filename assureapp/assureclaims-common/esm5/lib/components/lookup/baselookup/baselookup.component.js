/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/lookup/baselookup/baselookup.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../../../services/startup/configurationsetup.service';
import { Component, ElementRef, ViewChild, Input, Output, EventEmitter, ViewEncapsulation, ContentChild, TemplateRef } from '@angular/core';
import { FormControl } from '@angular/forms';
import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { MatAutocomplete, MatAutocompleteTrigger } from '@angular/material/autocomplete';
import { of } from 'rxjs';
import { map, debounceTime, distinctUntilChanged, switchMap, finalize } from 'rxjs/operators';
import { LookupService } from '../../../services/lookup/lookup.service';
import { EventType, RowSelectionType } from '../../../models/grid/grid.model';
import { ELookupType, Mode, GridMode } from '../../../models/lookup/lookup';
import { Helper } from '../../../helpers/grid/helper';
import { GridService } from '../../../services/grid/grid.service';
import { EAction as Action, EAction } from '../../../models/startup/configuration.model';
import { HttpParams } from '@angular/common/http';
/**
 * @template T
 */
var BaselookupComponent = /** @class */ (function () {
    function BaselookupComponent(config, lookupService, commonServiceEvent, gridService) {
        var _this = this;
        this.config = config;
        this.lookupService = lookupService;
        this.commonServiceEvent = commonServiceEvent;
        this.gridService = gridService;
        this.lookupType = ELookupType.SINGLE;
        this.mode = Mode.SELECT;
        this.gridMode = GridMode.MODAl;
        this.defaulttoolbar = true;
        this.customtoolbar = false;
        this.customPanel = false;
        this.overrideModal = false;
        this.disabled = false;
        this.node = '';
        this.enableQuickLookup = true;
        this.resultChange = new EventEmitter();
        this.lookupEvent = new EventEmitter();
        this.isPanelOpen = false;
        this.isPanelOpenChange = new EventEmitter();
        this.visible = true;
        this.selectable = true;
        this.removable = true;
        this.separatorKeysCodes = [ENTER, COMMA];
        this.lookupCtrl = new FormControl();
        this.lookupTypeValues = ELookupType;
        this.lookupModeValues = Mode;
        this.chipwidth = 332;
        this.displayValue = '';
        this.hideTemplateBox = false;
        this.RowSelectionTypeValues = RowSelectionType;
        this.gridModeValues = GridMode;
        this.calcRight = undefined;
        this.calcBottom = undefined;
        this.showGrid = true;
        this.gridEventResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        function (ev) {
            if (_this.lookupGridEvent) {
                if (_this.lookupGridEvent(ev) == true) {
                    _this.gridResponse(ev);
                }
            }
            else {
                _this.gridResponse(ev);
            }
        });
        this.gridResponse = (/**
         * @param {?} ev
         * @return {?}
         */
        function (ev) {
            switch (ev.eventtype) {
                case EventType.CLICK:
                    // this.setResult(ev.data);
                    _this.result = ev.data;
                    _this.lookupDisplayFn(_this.result);
                    _this.lookupEvent.emit(Action.ADD);
                    _this.isPanelOpen = !_this.isPanelOpen;
                    break;
                default:
                    break;
            }
        });
        this.open = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            _this.hideTemplateBox = false;
            setTimeout((/**
             * @return {?}
             */
            function () {
                _this.isPanelOpen = !_this.isPanelOpen;
                _this.calcGridWidth();
            }), 0);
            _this.lookupEvent.emit(Action.PANELOPEN);
        });
        this.openPanelList = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            setTimeout((/**
             * @return {?}
             */
            function () {
                _this.searchInput2.openPanel();
            }), 0);
        });
        this.calcWidth = (/**
         * @return {?}
         */
        function () {
            // tslint:disable-next-line: radix
            if (_this.lookupformfield && _this.lookupformfield.nativeElement && _this.lookupformfield.nativeElement.offsetWidth) {
                _this.chipwidth = (_this.lookupformfield.nativeElement.offsetWidth - 42);
            }
        });
        this.chipmouseEnter = (/**
         * @return {?}
         */
        function () {
            _this.removable = true;
        });
        this.chipmouseLeave = (/**
         * @return {?}
         */
        function () {
            _this.removable = false;
        });
        this.lookupDisplayFn = (/**
         * @param {?} item
         * @return {?}
         */
        function (item) {
            if (_this.displayFn) {
                _this.displayValue = _this.displayFn(item);
                return _this.displayValue;
            }
        });
        this.resultLookupDisplayFn = (/**
         * @param {?} item
         * @return {?}
         */
        function (item) {
            if (_this.displayFn) {
                return _this.displayFn(item);
            }
        });
        this.rowSelection = (/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var selectedRows = _this.commonServiceEvent.gridSelectedRows.toJS();
            if (selectedRows == null || selectedRows.length <= 0) {
                _this.lookupEvent.emit(Action.NOSELECTEDROW);
            }
            else {
                _this.result = selectedRows;
                _this.isPanelOpen = false;
                _this.lookupEvent.emit(Action.ADD);
                _this.commonServiceEvent.clearGridSelectedRow();
            }
        });
        this.calcGridWidth = (/**
         * @return {?}
         */
        function () {
            setTimeout((/**
             * @return {?}
             */
            function () {
                if (_this.gridTemplate1 && _this.gridTemplate1.nativeElement && _this.gridTemplate1.nativeElement.offsetLeft) {
                    _this.calcRight = (window.innerWidth - _this.gridTemplate1.nativeElement.offsetLeft) < 850 ?
                        0 : _this.gridTemplate1.nativeElement.offsetLeft;
                }
                if (_this.gridTemplate1 && _this.gridTemplate1.nativeElement && _this.gridTemplate1.nativeElement.offsetTop) {
                    _this.calcBottom = (window.innerHeight) - (_this.gridTemplate1.nativeElement.offsetTop) < 250 ?
                        '150px' : _this.gridTemplate1.nativeElement.offsetTop + 'px';
                }
            }), 0);
        });
        console.log('this.type', this.lookupType);
    }
    Object.defineProperty(BaselookupComponent.prototype, "result", {
        get: /**
         * @return {?}
         */
        function () {
            return this.resultValue;
        },
        set: /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.setResult(val);
            this.resultChange.emit(this.resultValue);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    BaselookupComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.globalResource = this.config.configservice.Resource;
        if (this.lookupType === this.lookupTypeValues.SINGLE) {
            this.removable = false;
        }
        this.configureFilteredOptions();
        this.lookupEvent.emit(Action.ONLOAD);
    };
    /**
     * @return {?}
     */
    BaselookupComponent.prototype.ngOnDestroy = /**
     * @return {?}
     */
    function () {
        this.codeRequest = null;
    };
    /**
     * @return {?}
     */
    BaselookupComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        var _this = this;
        if (this.lookupType === this.lookupTypeValues.SINGLE) {
            this.calcWidth();
        }
        if (this.searchInputAutoTrigger) {
            this.searchInputAutoTrigger.panelClosingActions.subscribe((/**
             * @param {?} result
             * @return {?}
             */
            function (result) {
                /** @type {?} */
                var selectedOption = undefined;
                if (_this.searchInputAutoTrigger.activeOption && _this.searchInputAutoTrigger.autocomplete) {
                    selectedOption = {};
                    selectedOption.option = _this.searchInputAutoTrigger.activeOption;
                    selectedOption.source = _this.searchInputAutoTrigger.autocomplete;
                }
                if (selectedOption) {
                    _this.selected(selectedOption);
                }
            }));
        }
    };
    /**
     * @param {?} event
     * @return {?}
     */
    BaselookupComponent.prototype.add = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        /** @type {?} */
        var input = event.input;
        /** @type {?} */
        var value = event.value;
        if ((value || '').trim()) {
            this.result.push(value.trim());
        }
        if (input) {
            input.value = '';
        }
        this.lookupCtrl.setValue(null);
        this.lookupEvent.emit(Action.ADD);
    };
    /**
     * @param {?} code
     * @return {?}
     */
    BaselookupComponent.prototype.remove = /**
     * @param {?} code
     * @return {?}
     */
    function (code) {
        switch (this.lookupType) {
            case this.lookupTypeValues.MULTI:
                /** @type {?} */
                var index = this.result.indexOf(code);
                if (index >= 0) {
                    this.result.splice(index, 1);
                }
                break;
            default:
                this.hideTemplateBox = false;
                this.result = {};
                this.lookupCtrl.setValue(null);
                this.displayValue = '';
                break;
        }
        this.lookupEvent.emit(Action.REMOVE);
    };
    /**
     * @param {?} event
     * @return {?}
     */
    BaselookupComponent.prototype.selected = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        /** @type {?} */
        var selectedOption = [];
        this.lookupType === ELookupType.MULTI ? selectedOption.push(event.option.value) : selectedOption = event.option.value;
        if (this.resultFormatfn) {
            this.result = this.resultFormatfn(selectedOption);
        }
        else {
            this.result = ((/** @type {?} */ (selectedOption)));
        }
        this.searchInput.nativeElement.value = '';
        // this.lookupCtrl.setValue(null);
        this.hideTemplateBox = true;
        this.lookupEvent.emit(Action.ADD);
    };
    /**
     * @return {?}
     */
    BaselookupComponent.prototype.panelOpen = /**
     * @return {?}
     */
    function () {
        //// this.isPanelOpen = true;
        this.isPanelOpen = false;
    };
    /**
     * @return {?}
     */
    BaselookupComponent.prototype.panelClose = /**
     * @return {?}
     */
    function () {
        //// this.isPanelOpen = false;
    };
    /**
     * @private
     * @param {?} val
     * @return {?}
     */
    BaselookupComponent.prototype._filter = /**
     * @private
     * @param {?} val
     * @return {?}
     */
    function (val) {
        var _this = this;
        // Add Querystring parms for Auto-complete
        if (!this.enableQuickLookup)
            return of(undefined)
                .pipe(finalize((/**
             * @return {?}
             */
            function () { })));
        /** @type {?} */
        var request = undefined;
        if (this.quickLookupRequest)
            request = Object.assign({}, this.quickLookupRequest);
        else
            request = Object.assign({}, this.codeRequest);
        if (val) {
            request.params = (!request.params) ? new HttpParams().set("LookupString", val) : request.params.append("LookupString", val);
        }
        this.lookupEvent.emit(EAction.AUTOCOMPLETEINIT);
        return this.lookupService.getData(request)
            .pipe(map((/**
         * @param {?} response
         * @return {?}
         */
        function (response) { return response._embedded[_this.node].filter((/**
         * @param {?} option
         * @return {?}
         */
        function (option) {
            return _this.displayFn(option);
        })); })));
    };
    /**
     * @private
     * @param {?} val
     * @return {?}
     */
    BaselookupComponent.prototype.setResult = /**
     * @private
     * @param {?} val
     * @return {?}
     */
    function (val) {
        var _this = this;
        if (this.lookupType === ELookupType.MULTI) {
            if (!this.resultValue) {
                this.resultValue = [];
            }
        }
        if (this.setSelectionResult) {
            /** @type {?} */
            var updatedElement = this.setSelectionResult(val, this.resultValue);
            if (this.lookupType === ELookupType.MULTI) {
                if (updatedElement != null && Array.isArray(updatedElement)) {
                    updatedElement.forEach((/**
                     * @param {?} element
                     * @return {?}
                     */
                    function (element) {
                        _this.resultValue.push(element);
                        _this.lookupDisplayFn(element);
                    }));
                }
            }
            else {
                this.resultValue = updatedElement;
                this.lookupDisplayFn(this.resultValue);
            }
        }
        else {
            switch (this.lookupType) {
                case ELookupType.MULTI:
                    if (val && val.constructor === Array) {
                        val.forEach((/**
                         * @param {?} element
                         * @return {?}
                         */
                        function (element) {
                            /** @type {?} */
                            var filteredValue = _this.resultValue.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            function (x) { return (x.id === element.id); }));
                            if (!filteredValue || filteredValue.length === 0) {
                                _this.resultValue.push(element);
                                _this.lookupDisplayFn(element);
                            }
                        }));
                    }
                    else {
                        /** @type {?} */
                        var filteredValue = this.resultValue.filter((/**
                         * @param {?} x
                         * @return {?}
                         */
                        function (x) { return x.id === val.id; }));
                        if ((!filteredValue) || (filteredValue && filteredValue.length <= 0)) {
                            this.resultValue.push(val);
                            this.lookupDisplayFn(val);
                        }
                    }
                    break;
                default:
                    this.resultValue = val;
                    this.lookupDisplayFn(val);
                    break;
            }
        }
    };
    /**
     * @private
     * @return {?}
     */
    BaselookupComponent.prototype.configureFilteredOptions = /**
     * @private
     * @return {?}
     */
    function () {
        var _this = this;
        if (this.mode === Mode.SELECT) {
            this.filteredOptions = this._filter('');
        }
        else {
            this.filteredOptions = this.lookupCtrl.valueChanges.pipe(debounceTime(400), distinctUntilChanged(), switchMap((/**
             * @param {?} value
             * @return {?}
             */
            function (value) {
                if (value !== null) {
                    return _this._filter(value || '');
                }
            })), finalize((/**
             * @return {?}
             */
            function () { _this.lookupEvent.emit(Action.ONREADY); })));
        }
    };
    BaselookupComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-baselookup',
                    template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field class=\"example-chip-list\" #lookupformfield [class.disabled]=\"disabled\">\r\n    <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n        <div id=\"multichips\">\r\n            <mat-chip-list id=\"multichips\" #chipList aria-label=\"\">\r\n                <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(item)\" style=\"margin-bottom: 2%;\">\r\n                    {{lookupDisplayFn(item)}}\r\n                    <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n                </mat-chip>\r\n            </mat-chip-list>\r\n        </div>\r\n    </ng-container>\r\n    <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n        <mat-chip-list #chipList aria-label=\"\">\r\n            <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\"\r\n            [style.display]=\"'block'\" [style.background-color]=\"'#fafafa'\"\r\n            [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter() \" (mouseleave)=\"chipmouseLeave()\">\r\n                {{lookupDisplayFn(result)}}\r\n                <mat-icon matChipRemove class=\"\" *ngIf=\"removable\" [style.float]=\"'right'\">cancel</mat-icon>\r\n            </mat-chip>\r\n            <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n            </ng-container>\r\n        </mat-chip-list>\r\n    </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n    </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n        <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n        </ng-container>\r\n    </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n    <ng-container [ngSwitch]=\"mode\">\r\n        <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n            <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n            </ng-container>\r\n        </ng-container>\r\n        <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n            <input [name]=\"id\" [class.disabled]=\"disabled\" matInput *ngIf=\"displayValue ===''\" focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" class=\"mat-input-element\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n            <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n            <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"open($event)\" style=\"width:4%; right: 0;float: right;\r\n      position: absolute;\">\r\n                <div class=\"mat-select-arrow\"></div>\r\n            </div>\r\n            <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\" (optionSelected)=\"selected($event)\">\r\n                <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n                    {{resultLookupDisplayFn(code)}}\r\n                </mat-option>\r\n            </mat-autocomplete>\r\n        </ng-container>\r\n    </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n    <input [name]=\"id\" matInput [class.disabled]=\"disabled\" *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\" />\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"openPanelList($event)\" style=\"right: 0; float: right;\r\n  position: absolute;\">\r\n        <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n        <div class=\"mat-select-arrow\"></div>\r\n    </div>\r\n    <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\" (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{code['desc']}}\r\n        </mat-option>\r\n    </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n    <ng-container [ngSwitch]=\"mode\">\r\n        <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n            <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n            </ng-container>\r\n        </ng-container>\r\n        <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n            <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n                <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n\r\n                <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"open($event)\" style=\"right: 0;\r\n        width: 9%;\r\n        right: 0;\r\n        float: right;\r\n        position: absolute;\r\n        bottom: 5%;\">\r\n                    <div class=\"mat-select-arrow\"></div>\r\n                </div>\r\n                <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\" (optionSelected)=\"selected($event)\">\r\n                    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n                        {{resultLookupDisplayFn(code)}}\r\n                    </mat-option>\r\n                </mat-autocomplete>\r\n            </div>\r\n        </ng-container>\r\n    </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n    <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n        <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n        <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n        <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"openPanelList($event)\" style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\">\r\n            <div class=\"mat-select-arrow\"></div>\r\n        </div>\r\n    </div>\r\n    <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\" (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{resultLookupDisplayFn(code)}}\r\n        </mat-option>\r\n    </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n    <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\" [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n        <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n            <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n        </div>\r\n    </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n    <div style=\"padding: 15px;\" class=\"base-lookup-grid_height\">\r\n        <div class=\"mb-2 mt-2 btnhieght\" *ngIf=\"defaulttoolbar\">\r\n            <assureclaims-common-button iconname=\"done\" [matTooltip]=\"globalResource.tltokButton\" (onclick)=\"rowSelection()\"></assureclaims-common-button>\r\n        </div>\r\n        <ng-content *ngIf=\"customtoolbar\" select=\"[content='toolbar']\"></ng-content>\r\n        <assureclaims-common-grid *ngIf=\"showGrid\" [gridid]=\"'grid'+id\" [paging]=\"true\" [width]=\"gridwidth\" [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\" [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\" [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n            [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"true\" [serversidesort]=\"true\">\r\n        </assureclaims-common-grid>\r\n    </div>\r\n</ng-template>\r\n<assureclaims-common-dialog #activationdialog *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\" isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n    <div class=\"modal-content\" style=\"position: inherit;\" class=\"base-lookup-dialog\">\r\n        <div class=\"modal-header\">\r\n            <assureclaims-common-label [text]=\"label\"></assureclaims-common-label>\r\n        </div>\r\n    </div>\r\n    <div class=\"modal-body baselookup-modal-body\">\r\n        <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n    </div>\r\n</assureclaims-common-dialog>\r\n",
                    encapsulation: ViewEncapsulation.None,
                    styles: [".example-chip-list{width:100%}.btnhieght{height:38px}.mat-input-element{-webkit-animation:0s 1ms cdk-text-field-autofill-end;animation:0s 1ms cdk-text-field-autofill-end;-webkit-appearance:none;font:inherit;background:0 0;color:currentColor;border:none;outline:0;padding:0;margin:0;height:36px;width:100%;max-width:100%;vertical-align:bottom;text-align:inherit}[hidden]:not([broken]){display:none!important}.button{outline:0;background:rgba(38,50,56,.8);float:left;height:42px;width:42px;text-align:center;border:0;color:#fff;font:16px/1 FontAwesome;text-rendering:auto;text-shadow:0 1px 1px rgba(0,0,0,.2);-webkit-transition:background-color .4s;transition:background-color .4s;border-radius:0 4px 4px 0}.button:hover{background-color:rgba(0,150,136,.8)}mat-form-field::ng-deep .mat-form-field-flex{background-color:rgba(246,246,246,.04);padding:0}mat-form-field::ng-deep .mat-form-field-infix{padding:.15em 0 .3em}::-webkit-scrollbar-track{-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.3);border-radius:10px}::-webkit-scrollbar-thumb{border-radius:10px;-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.5)}#multichips .mat-chip-list-wrapper{display:block!important;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:0!important;width:100%;height:100px;overflow-y:scroll;background:#d2d6dc}#multichips .mat-chip-list-wrapper::-webkit-scrollbar{background:#54544136!important;width:10px}#multichips .mat-chip.mat-standard-chip{background-color:#fff;color:rgba(0,0,0,.87)}#multichips .mat-chip-list-wrapper:hover::-webkit-scrollbar{background:#ffffe0}.mat-chip-list-wrapper{display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:-10px!important}.matremove:hover{color:rgba(0,0,0,.87)!important}.matremove{color:#ffff!important}.mat-chip{font-size:12px!important;font-weight:400!important}.cdk-overlay-pane-grid{position:fixed;pointer-events:auto;box-sizing:border-box;z-index:1000;display:-webkit-box;display:flex;width:850px;max-height:100%}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}assureclaims-common-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}.mat-form-field-appearance-legacy .mat-form-field-infix{padding:0}.mat-select-arrow{width:0;height:0;border-left:7px solid transparent!important;border-right:7px solid transparent!important;border-top:7px solid!important;margin:0 4px}.disabled{cursor:not-allowed;pointer-events:none}.disabled .mat-form-field-suffix{opacity:.3}.disabled .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,.disabled ::ng-deep .mat-hint,.disabled ::ng-deep input{color:var(--darkGrey,#666)}.disabled ::ng-deep .mat-form-field-ripple,.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.dialog{position:fixed;z-index:3300;right:0;bottom:0;top:54px!important;left:0}.outermodalpadding{padding:15px}.base-lookup-grid_height .ag-height{height:calc(100vh - 370px)!important}.base-lookup-dialog{padding:10px 7px 3px;position:inherit}.base-lookup-dialog .modal-header,.baselookup-modal-body{padding:0!important}"]
                }] }
    ];
    /** @nocollapse */
    BaselookupComponent.ctorParameters = function () { return [
        { type: ConfigurationsetupService },
        { type: LookupService },
        { type: Helper },
        { type: GridService }
    ]; };
    BaselookupComponent.propDecorators = {
        searchInput: [{ type: ViewChild, args: ['searchInput', { read: ElementRef, static: false },] }],
        searchInputAutoTrigger: [{ type: ViewChild, args: ['searchInput', { read: MatAutocompleteTrigger, static: false },] }],
        searchInput2: [{ type: ViewChild, args: ['input', { static: false },] }],
        matAutocomplete: [{ type: ViewChild, args: ['auto', { static: false },] }],
        lookupformfield: [{ type: ViewChild, args: ['lookupformfield', { read: ElementRef, static: false },] }],
        gridTemplate1: [{ type: ViewChild, args: ['gridTemplate1', { read: ElementRef, static: false },] }],
        id: [{ type: Input, args: ['id',] }],
        lookupType: [{ type: Input, args: ['lookuptype',] }],
        mode: [{ type: Input, args: ['mode',] }],
        gridMode: [{ type: Input, args: ['gridmode',] }],
        label: [{ type: Input, args: ['label',] }],
        key: [{ type: Input, args: ['key',] }],
        required: [{ type: Input, args: ['required',] }],
        codeRequest: [{ type: Input, args: ['sourcerequest',] }],
        resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
        codeGridStateReq: [{ type: Input }],
        defaulttoolbar: [{ type: Input, args: ['defaulttoolbar',] }],
        customtoolbar: [{ type: Input, args: ['customtoolbar',] }],
        customPanel: [{ type: Input, args: ['custompanel',] }],
        overrideModal: [{ type: Input, args: ['overridemodal',] }],
        disabled: [{ type: Input }],
        displayFn: [{ type: Input, args: ['displayfn',] }],
        resultFormatfn: [{ type: Input, args: ['resultformatfn',] }],
        node: [{ type: Input }],
        setSelectionResult: [{ type: Input, args: ['setSelectionResult',] }],
        lookupGridEvent: [{ type: Input, args: ['lookupGridEvent',] }],
        gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
        enableQuickLookup: [{ type: Input, args: ['enablequicklookup',] }],
        quickLookupRequest: [{ type: Input, args: ['quicklookuprequest',] }],
        resultChange: [{ type: Output }],
        lookupEvent: [{ type: Output }],
        result: [{ type: Input }],
        isPanelOpen: [{ type: Input }],
        isPanelOpenChange: [{ type: Output }],
        templateRef: [{ type: ContentChild, args: [TemplateRef, { static: true },] }]
    };
    return BaselookupComponent;
}());
export { BaselookupComponent };
if (false) {
    /** @type {?} */
    BaselookupComponent.prototype.searchInput;
    /** @type {?} */
    BaselookupComponent.prototype.searchInputAutoTrigger;
    /** @type {?} */
    BaselookupComponent.prototype.searchInput2;
    /** @type {?} */
    BaselookupComponent.prototype.matAutocomplete;
    /** @type {?} */
    BaselookupComponent.prototype.lookupformfield;
    /** @type {?} */
    BaselookupComponent.prototype.gridTemplate1;
    /** @type {?} */
    BaselookupComponent.prototype.id;
    /** @type {?} */
    BaselookupComponent.prototype.lookupType;
    /** @type {?} */
    BaselookupComponent.prototype.mode;
    /** @type {?} */
    BaselookupComponent.prototype.gridMode;
    /** @type {?} */
    BaselookupComponent.prototype.label;
    /** @type {?} */
    BaselookupComponent.prototype.key;
    /** @type {?} */
    BaselookupComponent.prototype.required;
    /** @type {?} */
    BaselookupComponent.prototype.codeRequest;
    /** @type {?} */
    BaselookupComponent.prototype.resourceRequest;
    /** @type {?} */
    BaselookupComponent.prototype.codeGridStateReq;
    /** @type {?} */
    BaselookupComponent.prototype.defaulttoolbar;
    /** @type {?} */
    BaselookupComponent.prototype.customtoolbar;
    /** @type {?} */
    BaselookupComponent.prototype.customPanel;
    /** @type {?} */
    BaselookupComponent.prototype.overrideModal;
    /** @type {?} */
    BaselookupComponent.prototype.disabled;
    /** @type {?} */
    BaselookupComponent.prototype.displayFn;
    /** @type {?} */
    BaselookupComponent.prototype.resultFormatfn;
    /** @type {?} */
    BaselookupComponent.prototype.node;
    /** @type {?} */
    BaselookupComponent.prototype.setSelectionResult;
    /** @type {?} */
    BaselookupComponent.prototype.lookupGridEvent;
    /** @type {?} */
    BaselookupComponent.prototype.gridStateRequest;
    /** @type {?} */
    BaselookupComponent.prototype.enableQuickLookup;
    /** @type {?} */
    BaselookupComponent.prototype.quickLookupRequest;
    /** @type {?} */
    BaselookupComponent.prototype.resultChange;
    /** @type {?} */
    BaselookupComponent.prototype.lookupEvent;
    /** @type {?} */
    BaselookupComponent.prototype.resultValue;
    /** @type {?} */
    BaselookupComponent.prototype.isPanelOpen;
    /** @type {?} */
    BaselookupComponent.prototype.isPanelOpenChange;
    /** @type {?} */
    BaselookupComponent.prototype.globalResource;
    /** @type {?} */
    BaselookupComponent.prototype.visible;
    /** @type {?} */
    BaselookupComponent.prototype.selectable;
    /** @type {?} */
    BaselookupComponent.prototype.removable;
    /** @type {?} */
    BaselookupComponent.prototype.separatorKeysCodes;
    /** @type {?} */
    BaselookupComponent.prototype.lookupCtrl;
    /** @type {?} */
    BaselookupComponent.prototype.filteredOptions;
    /** @type {?} */
    BaselookupComponent.prototype.lookupTypeValues;
    /** @type {?} */
    BaselookupComponent.prototype.lookupModeValues;
    /** @type {?} */
    BaselookupComponent.prototype.chipwidth;
    /** @type {?} */
    BaselookupComponent.prototype.displayValue;
    /** @type {?} */
    BaselookupComponent.prototype.hideTemplateBox;
    /** @type {?} */
    BaselookupComponent.prototype.RowSelectionTypeValues;
    /** @type {?} */
    BaselookupComponent.prototype.gridModeValues;
    /** @type {?} */
    BaselookupComponent.prototype.calcRight;
    /** @type {?} */
    BaselookupComponent.prototype.calcBottom;
    /** @type {?} */
    BaselookupComponent.prototype.showGrid;
    /** @type {?} */
    BaselookupComponent.prototype.templateRef;
    /** @type {?} */
    BaselookupComponent.prototype.gridEventResponse;
    /** @type {?} */
    BaselookupComponent.prototype.gridResponse;
    /** @type {?} */
    BaselookupComponent.prototype.open;
    /** @type {?} */
    BaselookupComponent.prototype.openPanelList;
    /** @type {?} */
    BaselookupComponent.prototype.calcWidth;
    /** @type {?} */
    BaselookupComponent.prototype.chipmouseEnter;
    /** @type {?} */
    BaselookupComponent.prototype.chipmouseLeave;
    /** @type {?} */
    BaselookupComponent.prototype.lookupDisplayFn;
    /** @type {?} */
    BaselookupComponent.prototype.resultLookupDisplayFn;
    /** @type {?} */
    BaselookupComponent.prototype.rowSelection;
    /** @type {?} */
    BaselookupComponent.prototype.calcGridWidth;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.config;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.lookupService;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.commonServiceEvent;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.gridService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFzZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvbG9va3VwL2Jhc2Vsb29rdXAvYmFzZWxvb2t1cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx3REFBd0QsQ0FBQztBQUNuRyxPQUFPLEVBQ0wsU0FBUyxFQUFFLFVBQVUsRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFDdkQsWUFBWSxFQUFpQixpQkFBaUIsRUFBRSxZQUFZLEVBQUUsV0FBVyxFQUMxRSxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0MsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUssTUFBTSx1QkFBdUIsQ0FBQztBQUN4RCxPQUFPLEVBQWdDLGVBQWUsRUFBRSxzQkFBc0IsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBRXZILE9BQU8sRUFBYyxFQUFFLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdEMsT0FBTyxFQUFFLEdBQUcsRUFBYSxZQUFZLEVBQUUsb0JBQW9CLEVBQUUsU0FBUyxFQUFzQixRQUFRLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUM3SCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0seUNBQXlDLENBQUM7QUFDeEUsT0FBTyxFQUFFLFNBQVMsRUFBRSxnQkFBZ0IsRUFBa0IsTUFBTSxpQ0FBaUMsQ0FBQztBQUU5RixPQUFPLEVBQUUsV0FBVyxFQUFFLElBQUksRUFBRSxRQUFRLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUM1RSxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sOEJBQThCLENBQUM7QUFDdEQsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLHFDQUFxQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSxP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OztJQU1oQiwwQ0FDOEI7O0lBcUM5QixnREFRQzs7SUFFRCwyQ0FhQzs7SUFFRCxtQ0FPQzs7SUFFRCw0Q0FJQzs7SUFFRCx3Q0FLQzs7SUFFRCw2Q0FFQzs7SUFFRCw2Q0FFQzs7SUEyREQsOENBS0M7O0lBRUQsb0RBSUM7O0lBSUQsMkNBVUM7O0lBRUQsNENBWUM7Ozs7O0lBak1XLHFDQUF5Qzs7Ozs7SUFBRSw0Q0FBb0M7Ozs7O0lBQUUsaURBQWtDOzs7OztJQUFFLDBDQUFnQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEJ1dHRvbkNvbXBvbmVudCB9IGZyb20gJy4vLi4vLi4vYnV0dG9uL2J1dHRvbi5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHtcclxuICBDb21wb25lbnQsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlciwgQWZ0ZXJWaWV3SW5pdCwgVmlld0VuY2Fwc3VsYXRpb24sIENvbnRlbnRDaGlsZCwgVGVtcGxhdGVSZWYsIE9uRGVzdHJveVxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBGb3JtQ29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ09NTUEsIEVOVEVSLCBUIH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2tleWNvZGVzJztcclxuaW1wb3J0IHsgTWF0QXV0b2NvbXBsZXRlU2VsZWN0ZWRFdmVudCwgTWF0QXV0b2NvbXBsZXRlLCBNYXRBdXRvY29tcGxldGVUcmlnZ2VyIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvYXV0b2NvbXBsZXRlJztcclxuaW1wb3J0IHsgTWF0Q2hpcElucHV0RXZlbnQgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9jaGlwcyc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUsIG9mIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgc3RhcnRXaXRoLCBkZWJvdW5jZVRpbWUsIGRpc3RpbmN0VW50aWxDaGFuZ2VkLCBzd2l0Y2hNYXAsIGZpbHRlciwgY2F0Y2hFcnJvciwgZmluYWxpemUgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IExvb2t1cFNlcnZpY2UgfSBmcm9tICcuLi8uLi8uLi9zZXJ2aWNlcy9sb29rdXAvbG9va3VwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBFdmVudFR5cGUsIFJvd1NlbGVjdGlvblR5cGUsIElFdmVudFJlc3BvbnNlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2dyaWQvZ3JpZC5tb2RlbCc7XHJcbmltcG9ydCB7IElSZXF1ZXN0LCBFTWV0aG9kIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi4vLi4vLi4vaGVscGVycy9ncmlkL2hlbHBlcic7XHJcbmltcG9ydCB7IEdyaWRTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vLi4vc2VydmljZXMvZ3JpZC9ncmlkLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBFQWN0aW9uIGFzIEFjdGlvbiwgRUFjdGlvbiB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBHcmlkQ29tcG9uZW50IH0gZnJvbSAnLi4vLi4vZ3JpZC9ncmlkLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEFjdGlvbiBhcyBHcmlkQWN0aW9uIH0gZnJvbSAnLi4vLi4vZ3JpZC9ncmlkYWN0aW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXNzdXJlY2xhaW1zLWNvbW1vbi1iYXNlbG9va3VwJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vYmFzZWxvb2t1cC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vYmFzZWxvb2t1cC5jb21wb25lbnQuc2NzcyddLFxyXG4gIGVuY2Fwc3VsYXRpb246IFZpZXdFbmNhcHN1bGF0aW9uLk5vbmVcclxufSlcclxuZXhwb3J0IGNsYXNzIEJhc2Vsb29rdXBDb21wb25lbnQ8VD4gaW1wbGVtZW50cyBPbkluaXQsIE9uRGVzdHJveSwgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQFZpZXdDaGlsZCgnc2VhcmNoSW5wdXQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoSW5wdXQ6IEVsZW1lbnRSZWY8SFRNTElucHV0RWxlbWVudD47XHJcbiAgQFZpZXdDaGlsZCgnc2VhcmNoSW5wdXQnLCB7IHJlYWQ6IE1hdEF1dG9jb21wbGV0ZVRyaWdnZXIsIHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoSW5wdXRBdXRvVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdpbnB1dCcsIHsgc3RhdGljOiBmYWxzZSB9KSBzZWFyY2hJbnB1dDI6IE1hdEF1dG9jb21wbGV0ZVRyaWdnZXI7XHJcbiAgQFZpZXdDaGlsZCgnYXV0bycsIHsgc3RhdGljOiBmYWxzZSB9KSBtYXRBdXRvY29tcGxldGU6IE1hdEF1dG9jb21wbGV0ZTtcclxuICBAVmlld0NoaWxkKCdsb29rdXBmb3JtZmllbGQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgbG9va3VwZm9ybWZpZWxkOiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ2dyaWRUZW1wbGF0ZTEnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZ3JpZFRlbXBsYXRlMTogRWxlbWVudFJlZjtcclxuICAvL0BWaWV3Q2hpbGQoJ2xvb2t1cEdyaWQnLCB7IHN0YXRpYzogZmFsc2UgfSkgbG9va3VwR3JpZDogR3JpZENvbXBvbmVudDtcclxuXHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCdtb2RlJykgbW9kZTogTW9kZSA9IE1vZGUuU0VMRUNUO1xyXG4gIEBJbnB1dCgnZ3JpZG1vZGUnKSBncmlkTW9kZTogR3JpZE1vZGUgPSBHcmlkTW9kZS5NT0RBbDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgncmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ3NvdXJjZXJlcXVlc3QnKSBjb2RlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNvZGVHcmlkU3RhdGVSZXE6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGVmYXVsdHRvb2xiYXInKSBkZWZhdWx0dG9vbGJhcjogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCdjdXN0b210b29sYmFyJykgY3VzdG9tdG9vbGJhcjogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnY3VzdG9tcGFuZWwnKSBjdXN0b21QYW5lbCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnb3ZlcnJpZGVtb2RhbCcpIG92ZXJyaWRlTW9kYWwgPSBmYWxzZTtcclxuICBASW5wdXQoKSBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnZGlzcGxheWZuJykgZGlzcGxheUZuOiAoaW5wdXQ6IGFueSkgPT4gJyc7XHJcbiAgQElucHV0KCdyZXN1bHRmb3JtYXRmbicpIHJlc3VsdEZvcm1hdGZuOiAoaW5wdXQ6IGFueSkgPT4gVDtcclxuICBASW5wdXQoKSBub2RlID0gJyc7XHJcbiAgQElucHV0KCdzZXRTZWxlY3Rpb25SZXN1bHQnKSBzZXRTZWxlY3Rpb25SZXN1bHQ6IChpbnB1dDogYW55LCByZXN1bHQ6IGFueSkgPT4gW3t9XTtcclxuICBASW5wdXQoJ2xvb2t1cEdyaWRFdmVudCcpIGxvb2t1cEdyaWRFdmVudDogKGlucHV0OiBhbnkpID0+IGJvb2xlYW47XHJcbiAgQElucHV0KCdncmlkc3RhdGVyZXF1ZXN0JykgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdlbmFibGVxdWlja2xvb2t1cCcpIGVuYWJsZVF1aWNrTG9va3VwOiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoJ3F1aWNrbG9va3VwcmVxdWVzdCcpIHF1aWNrTG9va3VwUmVxdWVzdDogSVJlcXVlc3Q7XHJcblxyXG5cclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxUIHwgQXJyYXk8VD4+ID0gbmV3IEV2ZW50RW1pdHRlcjxUIHwgQXJyYXk8VD4+KCk7XHJcblxyXG4gIEBPdXRwdXQoKSBsb29rdXBFdmVudDogRXZlbnRFbWl0dGVyPEVBY3Rpb24+ID0gbmV3IEV2ZW50RW1pdHRlcjxFQWN0aW9uPigpO1xyXG5cclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMucmVzdWx0VmFsdWU7XHJcbiAgfVxyXG5cclxuICBzZXQgcmVzdWx0KHZhbCkge1xyXG4gICAgdGhpcy5zZXRSZXN1bHQodmFsKTtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgcmVzdWx0VmFsdWU7XHJcbiAgQElucHV0KCkgaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuXHJcbiAgQE91dHB1dCgpIGlzUGFuZWxPcGVuQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxib29sZWFuPigpO1xyXG4gIGdsb2JhbFJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIHZpc2libGUgPSB0cnVlO1xyXG4gIHNlbGVjdGFibGUgPSB0cnVlO1xyXG4gIHJlbW92YWJsZSA9IHRydWU7XHJcbiAgc2VwYXJhdG9yS2V5c0NvZGVzOiBudW1iZXJbXSA9IFtFTlRFUiwgQ09NTUFdO1xyXG4gIGxvb2t1cEN0cmwgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBmaWx0ZXJlZE9wdGlvbnM6IE9ic2VydmFibGU8VFtdPjtcclxuICBsb29rdXBUeXBlVmFsdWVzID0gRUxvb2t1cFR5cGU7XHJcbiAgbG9va3VwTW9kZVZhbHVlcyA9IE1vZGU7XHJcbiAgY2hpcHdpZHRoID0gMzMyO1xyXG4gIGRpc3BsYXlWYWx1ZSA9ICcnO1xyXG4gIGhpZGVUZW1wbGF0ZUJveCA9IGZhbHNlO1xyXG4gIFJvd1NlbGVjdGlvblR5cGVWYWx1ZXMgPSBSb3dTZWxlY3Rpb25UeXBlO1xyXG4gIGdyaWRNb2RlVmFsdWVzID0gR3JpZE1vZGU7XHJcbiAgY2FsY1JpZ2h0ID0gdW5kZWZpbmVkO1xyXG4gIGNhbGNCb3R0b20gPSB1bmRlZmluZWQ7XHJcbiAgc2hvd0dyaWQgPSB0cnVlO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgcHJpdmF0ZSBsb29rdXBTZXJ2aWNlOiBMb29rdXBTZXJ2aWNlLCBwcml2YXRlIGNvbW1vblNlcnZpY2VFdmVudDogSGVscGVyLCBwcml2YXRlIGdyaWRTZXJ2aWNlOiBHcmlkU2VydmljZSkge1xyXG4gICAgY29uc29sZS5sb2coJ3RoaXMudHlwZScsIHRoaXMubG9va3VwVHlwZSk7XHJcbiAgfVxyXG5cclxuICBAQ29udGVudENoaWxkKFRlbXBsYXRlUmVmLCB7IHN0YXRpYzogdHJ1ZSB9KVxyXG4gIHRlbXBsYXRlUmVmOiBUZW1wbGF0ZVJlZjxhbnk+O1xyXG5cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmdsb2JhbFJlc291cmNlID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZTtcclxuICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IHRoaXMubG9va3VwVHlwZVZhbHVlcy5TSU5HTEUpIHtcclxuICAgICAgdGhpcy5yZW1vdmFibGUgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuY29uZmlndXJlRmlsdGVyZWRPcHRpb25zKCk7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLk9OTE9BRCk7XHJcbiAgfVxyXG5cclxuICBuZ09uRGVzdHJveSgpIHtcclxuICAgIHRoaXMuY29kZVJlcXVlc3QgPSBudWxsO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gdGhpcy5sb29rdXBUeXBlVmFsdWVzLlNJTkdMRSkge1xyXG4gICAgICB0aGlzLmNhbGNXaWR0aCgpO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlcikge1xyXG4gICAgICB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIucGFuZWxDbG9zaW5nQWN0aW9ucy5zdWJzY3JpYmUoXHJcbiAgICAgICAgKHJlc3VsdCkgPT4ge1xyXG4gICAgICAgICAgbGV0IHNlbGVjdGVkT3B0aW9uID0gdW5kZWZpbmVkO1xyXG4gICAgICAgICAgaWYgKHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlci5hY3RpdmVPcHRpb24gJiYgdGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLmF1dG9jb21wbGV0ZSkge1xyXG4gICAgICAgICAgICBzZWxlY3RlZE9wdGlvbiA9IHt9O1xyXG4gICAgICAgICAgICBzZWxlY3RlZE9wdGlvbi5vcHRpb24gPSB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIuYWN0aXZlT3B0aW9uO1xyXG4gICAgICAgICAgICBzZWxlY3RlZE9wdGlvbi5zb3VyY2UgPSB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIuYXV0b2NvbXBsZXRlO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKHNlbGVjdGVkT3B0aW9uKSB7XHJcbiAgICAgICAgICAgIHRoaXMuc2VsZWN0ZWQoc2VsZWN0ZWRPcHRpb24pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudFJlc3BvbnNlID0gKGV2KSA9PiB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBHcmlkRXZlbnQpIHtcclxuICAgICAgaWYgKHRoaXMubG9va3VwR3JpZEV2ZW50KGV2KSA9PSB0cnVlKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkUmVzcG9uc2UoZXYpO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmdyaWRSZXNwb25zZShldik7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBncmlkUmVzcG9uc2UgPSAoZXYpID0+IHtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG4gICAgICAgIC8vIHRoaXMuc2V0UmVzdWx0KGV2LmRhdGEpO1xyXG4gICAgICAgIHRoaXMucmVzdWx0ID0gZXYuZGF0YTtcclxuICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gICAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSAhdGhpcy5pc1BhbmVsT3BlbjtcclxuICAgICAgICBicmVhaztcclxuXHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcGVuID0gKGV2ZW50KSA9PiB7XHJcbiAgICB0aGlzLmhpZGVUZW1wbGF0ZUJveCA9IGZhbHNlO1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSAhdGhpcy5pc1BhbmVsT3BlbjtcclxuICAgICAgdGhpcy5jYWxjR3JpZFdpZHRoKCk7XHJcbiAgICB9LCAwKTtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uUEFORUxPUEVOKTtcclxuICB9XHJcblxyXG4gIG9wZW5QYW5lbExpc3QgPSAoZXZlbnQpID0+IHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLnNlYXJjaElucHV0Mi5vcGVuUGFuZWwoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgY2FsY1dpZHRoID0gKCkgPT4ge1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgaWYgKHRoaXMubG9va3VwZm9ybWZpZWxkICYmIHRoaXMubG9va3VwZm9ybWZpZWxkLm5hdGl2ZUVsZW1lbnQgJiYgdGhpcy5sb29rdXBmb3JtZmllbGQubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aCkge1xyXG4gICAgICB0aGlzLmNoaXB3aWR0aCA9ICh0aGlzLmxvb2t1cGZvcm1maWVsZC5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoIC0gNDIpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY2hpcG1vdXNlRW50ZXIgPSAoKSA9PiB7XHJcbiAgICB0aGlzLnJlbW92YWJsZSA9IHRydWU7XHJcbiAgfVxyXG5cclxuICBjaGlwbW91c2VMZWF2ZSA9ICgpID0+IHtcclxuICAgIHRoaXMucmVtb3ZhYmxlID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgdGhpcy5yZXN1bHQucHVzaCh2YWx1ZS50cmltKCkpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dCkge1xyXG4gICAgICBpbnB1dC52YWx1ZSA9ICcnO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlKGNvZGU6IGFueSk6IHZvaWQge1xyXG5cclxuICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgIGNhc2UgdGhpcy5sb29rdXBUeXBlVmFsdWVzLk1VTFRJOlxyXG4gICAgICAgIGNvbnN0IGluZGV4ID0gdGhpcy5yZXN1bHQuaW5kZXhPZihjb2RlKTtcclxuICAgICAgICBpZiAoaW5kZXggPj0gMCkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgdGhpcy5oaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICAgICAgICB0aGlzLnJlc3VsdCA9IHt9O1xyXG4gICAgICAgIHRoaXMubG9va3VwQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICAgICAgICB0aGlzLmRpc3BsYXlWYWx1ZSA9ICcnO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5SRU1PVkUpO1xyXG4gIH1cclxuXHJcbiAgc2VsZWN0ZWQoZXZlbnQ6IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQpOiB2b2lkIHtcclxuICAgIGxldCBzZWxlY3RlZE9wdGlvbjogQXJyYXk8VD4gfCBUID0gW107XHJcbiAgICB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gc2VsZWN0ZWRPcHRpb24ucHVzaChldmVudC5vcHRpb24udmFsdWUpIDogc2VsZWN0ZWRPcHRpb24gPSBldmVudC5vcHRpb24udmFsdWU7XHJcbiAgICBpZiAodGhpcy5yZXN1bHRGb3JtYXRmbikge1xyXG4gICAgICB0aGlzLnJlc3VsdCA9IHRoaXMucmVzdWx0Rm9ybWF0Zm4oc2VsZWN0ZWRPcHRpb24pO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5yZXN1bHQgPSAoc2VsZWN0ZWRPcHRpb24gYXMgVCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnNlYXJjaElucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSAnJztcclxuICAgIC8vIHRoaXMubG9va3VwQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICAgIHRoaXMuaGlkZVRlbXBsYXRlQm94ID0gdHJ1ZTtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICB9XHJcblxyXG4gIHBhbmVsT3BlbigpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5pc1BhbmVsT3BlbiA9IHRydWU7XHJcbiAgICB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBwYW5lbENsb3NlKCk6IHZvaWQge1xyXG4gICAgLy8vLyB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBsb29rdXBEaXNwbGF5Rm4gPSAoaXRlbTogVCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuZGlzcGxheUZuKSB7XHJcbiAgICAgIHRoaXMuZGlzcGxheVZhbHVlID0gdGhpcy5kaXNwbGF5Rm4oaXRlbSk7XHJcbiAgICAgIHJldHVybiB0aGlzLmRpc3BsYXlWYWx1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJlc3VsdExvb2t1cERpc3BsYXlGbiA9IChpdGVtOiBUKSA9PiB7XHJcbiAgICBpZiAodGhpcy5kaXNwbGF5Rm4pIHtcclxuICAgICAgcmV0dXJuIHRoaXMuZGlzcGxheUZuKGl0ZW0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG5cclxuICByb3dTZWxlY3Rpb24gPSAoKSA9PiB7XHJcbiAgICBjb25zdCBzZWxlY3RlZFJvd3MgPSB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3dzLnRvSlMoKTtcclxuICAgIGlmIChzZWxlY3RlZFJvd3MgPT0gbnVsbCB8fCBzZWxlY3RlZFJvd3MubGVuZ3RoIDw9IDApIHtcclxuICAgICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5OT1NFTEVDVEVEUk9XKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMucmVzdWx0ID0gc2VsZWN0ZWRSb3dzO1xyXG4gICAgICB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7XHJcbiAgICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICAgICAgdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuY2xlYXJHcmlkU2VsZWN0ZWRSb3coKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGNHcmlkV2lkdGggPSAoKSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgaWYgKHRoaXMuZ3JpZFRlbXBsYXRlMSAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudCAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0KSB7XHJcbiAgICAgICAgdGhpcy5jYWxjUmlnaHQgPSAod2luZG93LmlubmVyV2lkdGggLSB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0KSA8IDg1MCA/XHJcbiAgICAgICAgICAwIDogdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0TGVmdDtcclxuICAgICAgfVxyXG4gICAgICBpZiAodGhpcy5ncmlkVGVtcGxhdGUxICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50ICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCkge1xyXG4gICAgICAgIHRoaXMuY2FsY0JvdHRvbSA9ICh3aW5kb3cuaW5uZXJIZWlnaHQpIC0gKHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCkgPCAyNTAgP1xyXG4gICAgICAgICAgJzE1MHB4JyA6IHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCArICdweCc7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgX2ZpbHRlcih2YWw6IHN0cmluZyk6IE9ic2VydmFibGU8VFtdPiB7XHJcblxyXG4gICAgLy8gQWRkIFF1ZXJ5c3RyaW5nIHBhcm1zIGZvciBBdXRvLWNvbXBsZXRlXHJcbiAgICBpZiAoIXRoaXMuZW5hYmxlUXVpY2tMb29rdXApXHJcbiAgICAgIHJldHVybiBvZih1bmRlZmluZWQpXHJcbiAgICAgICAgLnBpcGUoZmluYWxpemUoKCkgPT4geyB9KSk7XHJcbiAgICBsZXQgcmVxdWVzdCA9IHVuZGVmaW5lZDtcclxuICAgIGlmICh0aGlzLnF1aWNrTG9va3VwUmVxdWVzdClcclxuICAgICAgcmVxdWVzdCA9IE9iamVjdC5hc3NpZ24oe30sIHRoaXMucXVpY2tMb29rdXBSZXF1ZXN0KTtcclxuICAgIGVsc2VcclxuICAgICAgcmVxdWVzdCA9IE9iamVjdC5hc3NpZ24oe30sIHRoaXMuY29kZVJlcXVlc3QpO1xyXG4gICAgaWYgKHZhbCkge1xyXG4gICAgICByZXF1ZXN0LnBhcmFtcyA9ICghcmVxdWVzdC5wYXJhbXMpID8gbmV3IEh0dHBQYXJhbXMoKS5zZXQoXCJMb29rdXBTdHJpbmdcIiwgdmFsKSA6IHJlcXVlc3QucGFyYW1zLmFwcGVuZChcIkxvb2t1cFN0cmluZ1wiLCB2YWwpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEVBY3Rpb24uQVVUT0NPTVBMRVRFSU5JVCk7XHJcbiAgICByZXR1cm4gdGhpcy5sb29rdXBTZXJ2aWNlLmdldERhdGEocmVxdWVzdClcclxuICAgICAgLnBpcGUoXHJcbiAgICAgICAgbWFwKHJlc3BvbnNlID0+IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdLmZpbHRlcihvcHRpb24gPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIHRoaXMuZGlzcGxheUZuKG9wdGlvbik7XHJcbiAgICAgICAgfSkpXHJcbiAgICAgICk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldFJlc3VsdCh2YWwpIHtcclxuICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJKSB7XHJcbiAgICAgIGlmICghdGhpcy5yZXN1bHRWYWx1ZSkge1xyXG4gICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSBbXTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuc2V0U2VsZWN0aW9uUmVzdWx0KSB7XHJcbiAgICAgIGxldCB1cGRhdGVkRWxlbWVudDogQXJyYXk8YW55PiB8IHt9ID0gdGhpcy5zZXRTZWxlY3Rpb25SZXN1bHQodmFsLCB0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuTVVMVEkpIHtcclxuICAgICAgICBpZiAodXBkYXRlZEVsZW1lbnQgIT0gbnVsbCAmJiBBcnJheS5pc0FycmF5KHVwZGF0ZWRFbGVtZW50KSkge1xyXG4gICAgICAgICAgdXBkYXRlZEVsZW1lbnQuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZS5wdXNoKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbihlbGVtZW50KTtcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdXBkYXRlZEVsZW1lbnQ7XHJcbiAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgIGNhc2UgRUxvb2t1cFR5cGUuTVVMVEk6XHJcbiAgICAgICAgICBpZiAodmFsICYmIHZhbC5jb25zdHJ1Y3RvciA9PT0gQXJyYXkpIHtcclxuICAgICAgICAgICAgdmFsLmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICAgICAgY29uc3QgZmlsdGVyZWRWYWx1ZSA9IHRoaXMucmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiAoeC5pZCA9PT0gZWxlbWVudC5pZCkpO1xyXG4gICAgICAgICAgICAgIGlmICghZmlsdGVyZWRWYWx1ZSB8fCBmaWx0ZXJlZFZhbHVlLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZS5wdXNoKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4oZWxlbWVudCk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4geC5pZCA9PT0gdmFsLmlkKTtcclxuICAgICAgICAgICAgaWYgKCghZmlsdGVyZWRWYWx1ZSkgfHwgKGZpbHRlcmVkVmFsdWUgJiYgZmlsdGVyZWRWYWx1ZS5sZW5ndGggPD0gMCkpIHtcclxuICAgICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2godmFsKTtcclxuICAgICAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbih2YWwpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHZhbCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBjb25maWd1cmVGaWx0ZXJlZE9wdGlvbnMoKSB7XHJcblxyXG4gICAgaWYgKHRoaXMubW9kZSA9PT0gTW9kZS5TRUxFQ1QpIHtcclxuICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSB0aGlzLl9maWx0ZXIoJycpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSB0aGlzLmxvb2t1cEN0cmwudmFsdWVDaGFuZ2VzLnBpcGUoXHJcbiAgICAgICAgZGVib3VuY2VUaW1lKDQwMCksXHJcbiAgICAgICAgZGlzdGluY3RVbnRpbENoYW5nZWQoKSxcclxuICAgICAgICBzd2l0Y2hNYXAoKHZhbHVlKSA9PiB7XHJcbiAgICAgICAgICBpZiAodmFsdWUgIT09IG51bGwpIHtcclxuICAgICAgICAgICAgcmV0dXJuIHRoaXMuX2ZpbHRlcih2YWx1ZSB8fCAnJyk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSksXHJcbiAgICAgICAgZmluYWxpemUoKCkgPT4geyB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLk9OUkVBRFkpOyB9KVxyXG4gICAgICApO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbn1cclxuIl19