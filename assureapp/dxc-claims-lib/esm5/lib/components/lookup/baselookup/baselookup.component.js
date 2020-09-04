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
        if (this.lookupCtrl !== null) {
            if (this.disabled) {
                this.lookupCtrl.disable();
            }
            else {
                this.lookupCtrl.enable();
            }
        }
        this.lookupEvent.emit(Action.ONLOAD);
    };
    /**
     * @return {?}
     */
    BaselookupComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () {
        if (this.lookupCtrl !== null) {
            if (this.disabled) {
                this.lookupCtrl.disable();
            }
            else {
                this.lookupCtrl.enable();
            }
        }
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
            request.params = (!request.params) ? new HttpParams().set("lookupstring", val) : request.params.append("lookupstring", val);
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
                    selector: 'dxc-claims-baselookup',
                    template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field class=\"example-chip-list\" #lookupformfield [class.disabled]=\"disabled\">\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <div id=\"multichips\">\r\n      <mat-chip-list id=\"multichips\" #chipList aria-label=\"\">\r\n        <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(item)\"\r\n          style=\"margin-bottom: 2%;\">\r\n          {{lookupDisplayFn(item)}}\r\n          <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n        </mat-chip>\r\n      </mat-chip-list>\r\n    </div>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n    <mat-chip-list #chipList aria-label=\"\">\r\n      <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\" [style.display]=\"'block'\"\r\n        [style.background-color]=\"'#fafafa'\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n        (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter() \" (mouseleave)=\"chipmouseLeave()\">\r\n        {{lookupDisplayFn(result)}}\r\n        <mat-icon matChipRemove class=\"\" *ngIf=\"removable\" [style.float]=\"'right'\">cancel</mat-icon>\r\n      </mat-chip>\r\n      <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n      </ng-container>\r\n    </mat-chip-list>\r\n  </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n  <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n  </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n  <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n    <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <input [name]=\"id\" [class.disabled]=\"disabled\" matInput *ngIf=\"displayValue ===''\" focus=\"true\"\r\n        placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" class=\"mat-input-element\"\r\n        #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" [disabled]=\"disabled\">\r\n      <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n      <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"open($event)\" style=\"width:4%; right: 0;float: right;\r\n      position: absolute;\">\r\n        <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n      </div>\r\n      <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n        (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n          {{resultLookupDisplayFn(code)}}\r\n        </mat-option>\r\n      </mat-autocomplete>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n  <input [name]=\"id\" matInput [class.disabled]=\"disabled\" *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search....\"\r\n    #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\"\r\n    class=\"mat-input-element\" [disabled]=\"disabled\" />\r\n  <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n  <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"openPanelList($event)\" style=\"right: 0; float: right;\r\n  position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{code['desc']}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n        <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search....\" #searchInput\r\n          [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\">\r\n\r\n        <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"open($event)\" style=\"right: 0;\r\n        width: 9%;\r\n        right: 0;\r\n        float: right;\r\n        position: absolute;\r\n        bottom: 5%;\">\r\n          <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n        </div>\r\n        <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n          (optionSelected)=\"selected($event)\">\r\n          <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{resultLookupDisplayFn(code)}}\r\n          </mat-option>\r\n        </mat-autocomplete>\r\n      </div>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n  <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n    <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search....\" #searchInput\r\n      [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\">\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"openPanelList($event)\" style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\">\r\n      <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n    </div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{resultLookupDisplayFn(code)}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n  <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\"\r\n    [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n    <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n      <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n    </div>\r\n  </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n  <div style=\"padding: 15px;\" class=\"base-lookup-grid_height\">\r\n    <div class=\"mb-2 mt-2 btnhieght\" *ngIf=\"defaulttoolbar\">\r\n      <dxc-claims-button iconname=\"done\" [matTooltip]=\"globalResource.tltokButton\" (onclick)=\"rowSelection()\">\r\n      </dxc-claims-button>\r\n    </div>\r\n    <ng-content *ngIf=\"customtoolbar\" select=\"[content='toolbar']\"></ng-content>\r\n    <dxc-claims-grid *ngIf=\"showGrid\" [gridid]=\"'grid'+id\" [paging]=\"true\" [width]=\"gridwidth\"\r\n      [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\"\r\n      [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\"\r\n      [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n      [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"true\"\r\n      [serversidesort]=\"true\">\r\n    </dxc-claims-grid>\r\n  </div>\r\n</ng-template>\r\n<dxc-claims-dialog #activationdialog *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\"\r\n  isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div class=\"modal-content\" style=\"position: inherit;\" class=\"base-lookup-dialog\">\r\n    <div class=\"modal-header\">\r\n      <dxc-claims-label [text]=\"label\"></dxc-claims-label>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body baselookup-modal-body\">\r\n    <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                    encapsulation: ViewEncapsulation.None,
                    styles: [".example-chip-list{width:100%}.btnhieght{height:38px}.mat-input-element{-webkit-animation:0s 1ms cdk-text-field-autofill-end;animation:0s 1ms cdk-text-field-autofill-end;-webkit-appearance:none;font:inherit;background:0 0;color:currentColor;border:none;outline:0;padding:0;margin:0;height:36px;width:100%;max-width:100%;vertical-align:bottom;text-align:inherit}[hidden]:not([broken]){display:none!important}.button{outline:0;background:rgba(38,50,56,.8);float:left;height:42px;width:42px;text-align:center;border:0;color:#fff;font:16px/1 FontAwesome;text-rendering:auto;text-shadow:0 1px 1px rgba(0,0,0,.2);-webkit-transition:background-color .4s;transition:background-color .4s;border-radius:0 4px 4px 0}.button:hover{background-color:rgba(0,150,136,.8)}mat-form-field::ng-deep .mat-form-field-flex{background-color:rgba(246,246,246,.04);padding:0}mat-form-field::ng-deep .mat-form-field-infix{padding:.15em 0 .3em}::-webkit-scrollbar-track{-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.3);border-radius:10px}::-webkit-scrollbar-thumb{border-radius:10px;-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.5)}#multichips .mat-chip-list-wrapper{display:block!important;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:0!important;width:100%;height:100px;overflow-y:scroll;background:#d2d6dc}#multichips .mat-chip-list-wrapper::-webkit-scrollbar{background:#54544136!important;width:10px}#multichips .mat-chip.mat-standard-chip{background-color:#fff;color:rgba(0,0,0,.87)}#multichips .mat-chip-list-wrapper:hover::-webkit-scrollbar{background:#ffffe0}.mat-chip-list-wrapper{display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:-10px!important}.matremove:hover{color:rgba(0,0,0,.87)!important}.matremove{color:#ffff!important}.mat-chip{font-size:12px!important;font-weight:400!important}.cdk-overlay-pane-grid{position:fixed;pointer-events:auto;box-sizing:border-box;z-index:1000;display:-webkit-box;display:flex;width:850px;max-height:100%}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}dxc-claims-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}dxc-claims-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper .mat-form-field-flex .mat-form-field-infix{border-top:.2rem}.mat-form-field-appearance-legacy .mat-form-field-infix{padding:0}.mat-select-arrow{width:0;height:0;border-left:7px solid transparent!important;border-right:7px solid transparent!important;border-top:7px solid!important;margin:0 4px}.disabled{cursor:not-allowed;pointer-events:none}.disabled .mat-form-field-suffix{opacity:.3}.disabled .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,.disabled ::ng-deep .mat-hint,.disabled ::ng-deep input{color:var(--darkGrey,#666)}.disabled ::ng-deep .mat-form-field-ripple,.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.dialog{position:fixed;z-index:3300;right:0;bottom:0;top:54px!important;left:0}.outermodalpadding{padding:15px}.base-lookup-grid_height .ag-height{height:calc(100vh - 370px)!important}.base-lookup-dialog{padding:10px 7px 3px;position:inherit}.base-lookup-dialog .modal-header,.baselookup-modal-body{padding:0!important}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFzZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9iYXNlbG9va3VwL2Jhc2Vsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQ0EsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sd0RBQXdELENBQUM7QUFDbkcsT0FBTyxFQUNMLFNBQVMsRUFBRSxVQUFVLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQ3ZELFlBQVksRUFBaUIsaUJBQWlCLEVBQUUsWUFBWSxFQUFFLFdBQVcsRUFDMUUsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBRSxLQUFLLEVBQUUsS0FBSyxFQUFLLE1BQU0sdUJBQXVCLENBQUM7QUFDeEQsT0FBTyxFQUFnQyxlQUFlLEVBQUUsc0JBQXNCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUV2SCxPQUFPLEVBQWMsRUFBRSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3RDLE9BQU8sRUFBRSxHQUFHLEVBQWEsWUFBWSxFQUFFLG9CQUFvQixFQUFFLFNBQVMsRUFBc0IsUUFBUSxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0gsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxTQUFTLEVBQUUsZ0JBQWdCLEVBQWtCLE1BQU0saUNBQWlDLENBQUM7QUFFOUYsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDNUUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxxQ0FBcUMsQ0FBQztBQUNsRSxPQUFPLEVBQUUsT0FBTyxJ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bUNBQW1COztJQUNuQixpREFBbUY7O0lBQ25GLDhDQUFtRTs7SUFDbkUsK0NBQXNEOztJQUN0RCxnREFBOEQ7O0lBQzlELGlEQUEwRDs7SUFHMUQsMkNBQzRFOztJQUU1RSwwQ0FBMkU7O0lBYzNFLDBDQUFZOztJQUNaLDBDQUE2Qjs7SUFFN0IsZ0RBQTBEOztJQUMxRCw2Q0FBMEM7O0lBQzFDLHNDQUFlOztJQUNmLHlDQUFrQjs7SUFDbEIsd0NBQWlCOztJQUNqQixpREFBOEM7O0lBQzlDLHlDQUErQjs7SUFDL0IsOENBQWlDOztJQUNqQywrQ0FBK0I7O0lBQy9CLCtDQUF3Qjs7SUFDeEIsd0NBQWdCOztJQUNoQiwyQ0FBa0I7O0lBQ2xCLDhDQUF3Qjs7SUFDeEIscURBQTBDOztJQUMxQyw2Q0FBMEI7O0lBQzFCLHdDQUFzQjs7SUFDdEIseUNBQXVCOztJQUN2Qix1Q0FBZ0I7O0lBTWhCLDBDQUM4Qjs7SUFzRDlCLGdEQVFDOztJQUVELDJDQWFDOztJQUVELG1DQU9DOztJQUVELDRDQUlDOztJQUVELHdDQUtDOztJQUVELDZDQUVDOztJQUVELDZDQUVDOztJQTJERCw4Q0FLQzs7SUFFRCxvREFJQzs7SUFJRCwyQ0FVQzs7SUFFRCw0Q0FZQzs7Ozs7SUFsTlcscUNBQXlDOzs7OztJQUFFLDRDQUFvQzs7Ozs7SUFBRSxpREFBa0M7Ozs7O0lBQUUsMENBQWdDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQnV0dG9uQ29tcG9uZW50IH0gZnJvbSAnLi8uLi8uLi9idXR0b24vYnV0dG9uLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQge1xyXG4gIENvbXBvbmVudCwgRWxlbWVudFJlZiwgVmlld0NoaWxkLCBPbkluaXQsIElucHV0LCBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLCBBZnRlclZpZXdJbml0LCBWaWV3RW5jYXBzdWxhdGlvbiwgQ29udGVudENoaWxkLCBUZW1wbGF0ZVJlZiwgT25EZXN0cm95LCBPbkNoYW5nZXNcclxufSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRm9ybUNvbnRyb2wgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENPTU1BLCBFTlRFUiwgVCB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9rZXljb2Rlcyc7XHJcbmltcG9ydCB7IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQsIE1hdEF1dG9jb21wbGV0ZSwgTWF0QXV0b2NvbXBsZXRlVHJpZ2dlciB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2F1dG9jb21wbGV0ZSc7XHJcbmltcG9ydCB7IE1hdENoaXBJbnB1dEV2ZW50IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvY2hpcHMnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlLCBvZiB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBtYXAsIHN0YXJ0V2l0aCwgZGVib3VuY2VUaW1lLCBkaXN0aW5jdFVudGlsQ2hhbmdlZCwgc3dpdGNoTWFwLCBmaWx0ZXIsIGNhdGNoRXJyb3IsIGZpbmFsaXplIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBMb29rdXBTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vLi4vc2VydmljZXMvbG9va3VwL2xvb2t1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRXZlbnRUeXBlLCBSb3dTZWxlY3Rpb25UeXBlLCBJRXZlbnRSZXNwb25zZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4uLy4uLy4uL2hlbHBlcnMvZ3JpZC9oZWxwZXInO1xyXG5pbXBvcnQgeyBHcmlkU2VydmljZSB9IGZyb20gJy4uLy4uLy4uL3NlcnZpY2VzL2dyaWQvZ3JpZC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRUFjdGlvbiBhcyBBY3Rpb24sIEVBY3Rpb24gfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgR3JpZENvbXBvbmVudCB9IGZyb20gJy4uLy4uL2dyaWQvZ3JpZC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBBY3Rpb24gYXMgR3JpZEFjdGlvbiB9IGZyb20gJy4uLy4uL2dyaWQvZ3JpZGFjdGlvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtYmFzZWxvb2t1cCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2Jhc2Vsb29rdXAuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2Jhc2Vsb29rdXAuY29tcG9uZW50LnNjc3MnXSxcclxuICBlbmNhcHN1bGF0aW9uOiBWaWV3RW5jYXBzdWxhdGlvbi5Ob25lXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBCYXNlbG9va3VwQ29tcG9uZW50PFQ+IGltcGxlbWVudHMgT25Jbml0LCBPbkNoYW5nZXMsIE9uRGVzdHJveSwgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQFZpZXdDaGlsZCgnc2VhcmNoSW5wdXQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoSW5wdXQ6IEVsZW1lbnRSZWY8SFRNTElucHV0RWxlbWVudD47XHJcbiAgQFZpZXdDaGlsZCgnc2VhcmNoSW5wdXQnLCB7IHJlYWQ6IE1hdEF1dG9jb21wbGV0ZVRyaWdnZXIsIHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoSW5wdXRBdXRvVHJpZ2dlcjtcclxuICBAVmlld0NoaWxkKCdpbnB1dCcsIHsgc3RhdGljOiBmYWxzZSB9KSBzZWFyY2hJbnB1dDI6IE1hdEF1dG9jb21wbGV0ZVRyaWdnZXI7XHJcbiAgQFZpZXdDaGlsZCgnYXV0bycsIHsgc3RhdGljOiBmYWxzZSB9KSBtYXRBdXRvY29tcGxldGU6IE1hdEF1dG9jb21wbGV0ZTtcclxuICBAVmlld0NoaWxkKCdsb29rdXBmb3JtZmllbGQnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgbG9va3VwZm9ybWZpZWxkOiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ2dyaWRUZW1wbGF0ZTEnLCB7IHJlYWQ6IEVsZW1lbnRSZWYsIHN0YXRpYzogZmFsc2UgfSkgZ3JpZFRlbXBsYXRlMTogRWxlbWVudFJlZjtcclxuICAvL0BWaWV3Q2hpbGQoJ2xvb2t1cEdyaWQnLCB7IHN0YXRpYzogZmFsc2UgfSkgbG9va3VwR3JpZDogR3JpZENvbXBvbmVudDtcclxuXHJcbiAgQElucHV0KCdpZCcpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCdsb29rdXB0eXBlJykgbG9va3VwVHlwZTogRUxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZS5TSU5HTEU7XHJcbiAgQElucHV0KCdtb2RlJykgbW9kZTogTW9kZSA9IE1vZGUuU0VMRUNUO1xyXG4gIEBJbnB1dCgnZ3JpZG1vZGUnKSBncmlkTW9kZTogR3JpZE1vZGUgPSBHcmlkTW9kZS5NT0RBbDtcclxuICBASW5wdXQoJ2xhYmVsJykgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgncmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ3NvdXJjZXJlcXVlc3QnKSBjb2RlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNvZGVHcmlkU3RhdGVSZXE6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGVmYXVsdHRvb2xiYXInKSBkZWZhdWx0dG9vbGJhcjogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCdjdXN0b210b29sYmFyJykgY3VzdG9tdG9vbGJhcjogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnY3VzdG9tcGFuZWwnKSBjdXN0b21QYW5lbCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnb3ZlcnJpZGVtb2RhbCcpIG92ZXJyaWRlTW9kYWwgPSBmYWxzZTtcclxuICBASW5wdXQoKSBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnZGlzcGxheWZuJykgZGlzcGxheUZuOiAoaW5wdXQ6IGFueSkgPT4gJyc7XHJcbiAgQElucHV0KCdyZXN1bHRmb3JtYXRmbicpIHJlc3VsdEZvcm1hdGZuOiAoaW5wdXQ6IGFueSkgPT4gVDtcclxuICBASW5wdXQoKSBub2RlID0gJyc7XHJcbiAgQElucHV0KCdzZXRTZWxlY3Rpb25SZXN1bHQnKSBzZXRTZWxlY3Rpb25SZXN1bHQ6IChpbnB1dDogYW55LCByZXN1bHQ6IGFueSkgPT4gW3t9XTtcclxuICBASW5wdXQoJ2xvb2t1cEdyaWRFdmVudCcpIGxvb2t1cEdyaWRFdmVudDogKGlucHV0OiBhbnkpID0+IGJvb2xlYW47XHJcbiAgQElucHV0KCdncmlkc3RhdGVyZXF1ZXN0JykgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdlbmFibGVxdWlja2xvb2t1cCcpIGVuYWJsZVF1aWNrTG9va3VwOiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoJ3F1aWNrbG9va3VwcmVxdWVzdCcpIHF1aWNrTG9va3VwUmVxdWVzdDogSVJlcXVlc3Q7XHJcblxyXG5cclxuICBAT3V0cHV0KClcclxuICByZXN1bHRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxUIHwgQXJyYXk8VD4+ID0gbmV3IEV2ZW50RW1pdHRlcjxUIHwgQXJyYXk8VD4+KCk7XHJcblxyXG4gIEBPdXRwdXQoKSBsb29rdXBFdmVudDogRXZlbnRFbWl0dGVyPEVBY3Rpb24+ID0gbmV3IEV2ZW50RW1pdHRlcjxFQWN0aW9uPigpO1xyXG5cclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgcmVzdWx0KCkge1xyXG4gICAgcmV0dXJuIHRoaXMucmVzdWx0VmFsdWU7XHJcbiAgfVxyXG5cclxuICBzZXQgcmVzdWx0KHZhbCkge1xyXG4gICAgdGhpcy5zZXRSZXN1bHQodmFsKTtcclxuICAgIHRoaXMucmVzdWx0Q2hhbmdlLmVtaXQodGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgcmVzdWx0VmFsdWU7XHJcbiAgQElucHV0KCkgaXNQYW5lbE9wZW4gPSBmYWxzZTtcclxuXHJcbiAgQE91dHB1dCgpIGlzUGFuZWxPcGVuQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxib29sZWFuPigpO1xyXG4gIGdsb2JhbFJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIHZpc2libGUgPSB0cnVlO1xyXG4gIHNlbGVjdGFibGUgPSB0cnVlO1xyXG4gIHJlbW92YWJsZSA9IHRydWU7XHJcbiAgc2VwYXJhdG9yS2V5c0NvZGVzOiBudW1iZXJbXSA9IFtFTlRFUiwgQ09NTUFdO1xyXG4gIGxvb2t1cEN0cmwgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBmaWx0ZXJlZE9wdGlvbnM6IE9ic2VydmFibGU8VFtdPjtcclxuICBsb29rdXBUeXBlVmFsdWVzID0gRUxvb2t1cFR5cGU7XHJcbiAgbG9va3VwTW9kZVZhbHVlcyA9IE1vZGU7XHJcbiAgY2hpcHdpZHRoID0gMzMyO1xyXG4gIGRpc3BsYXlWYWx1ZSA9ICcnO1xyXG4gIGhpZGVUZW1wbGF0ZUJveCA9IGZhbHNlO1xyXG4gIFJvd1NlbGVjdGlvblR5cGVWYWx1ZXMgPSBSb3dTZWxlY3Rpb25UeXBlO1xyXG4gIGdyaWRNb2RlVmFsdWVzID0gR3JpZE1vZGU7XHJcbiAgY2FsY1JpZ2h0ID0gdW5kZWZpbmVkO1xyXG4gIGNhbGNCb3R0b20gPSB1bmRlZmluZWQ7XHJcbiAgc2hvd0dyaWQgPSB0cnVlO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgcHJpdmF0ZSBsb29rdXBTZXJ2aWNlOiBMb29rdXBTZXJ2aWNlLCBwcml2YXRlIGNvbW1vblNlcnZpY2VFdmVudDogSGVscGVyLCBwcml2YXRlIGdyaWRTZXJ2aWNlOiBHcmlkU2VydmljZSkge1xyXG4gICAgY29uc29sZS5sb2coJ3RoaXMudHlwZScsIHRoaXMubG9va3VwVHlwZSk7XHJcbiAgfVxyXG5cclxuICBAQ29udGVudENoaWxkKFRlbXBsYXRlUmVmLCB7IHN0YXRpYzogdHJ1ZSB9KVxyXG4gIHRlbXBsYXRlUmVmOiBUZW1wbGF0ZVJlZjxhbnk+O1xyXG5cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmdsb2JhbFJlc291cmNlID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZTtcclxuICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IHRoaXMubG9va3VwVHlwZVZhbHVlcy5TSU5HTEUpIHtcclxuICAgICAgdGhpcy5yZW1vdmFibGUgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuY29uZmlndXJlRmlsdGVyZWRPcHRpb25zKCk7XHJcbiAgICBpZiAodGhpcy5sb29rdXBDdHJsICE9PSBudWxsKSB7XHJcbiAgICAgIGlmICh0aGlzLmRpc2FibGVkKSB7XHJcbiAgICAgICAgdGhpcy5sb29rdXBDdHJsLmRpc2FibGUoKTtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLmxvb2t1cEN0cmwuZW5hYmxlKCk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uT05MT0FEKTtcclxuICB9XHJcblxyXG4gIG5nT25DaGFuZ2VzKCkge1xyXG4gICAgaWYgKHRoaXMubG9va3VwQ3RybCAhPT0gbnVsbCkge1xyXG4gICAgICBpZiAodGhpcy5kaXNhYmxlZCkge1xyXG4gICAgICAgIHRoaXMubG9va3VwQ3RybC5kaXNhYmxlKCk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5sb29rdXBDdHJsLmVuYWJsZSgpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBuZ09uRGVzdHJveSgpIHtcclxuICAgIHRoaXMuY29kZVJlcXVlc3QgPSBudWxsO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gdGhpcy5sb29rdXBUeXBlVmFsdWVzLlNJTkdMRSkge1xyXG4gICAgICB0aGlzLmNhbGNXaWR0aCgpO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlcikge1xyXG4gICAgICB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIucGFuZWxDbG9zaW5nQWN0aW9ucy5zdWJzY3JpYmUoXHJcbiAgICAgICAgKHJlc3VsdCkgPT4ge1xyXG4gICAgICAgICAgbGV0IHNlbGVjdGVkT3B0aW9uID0gdW5kZWZpbmVkO1xyXG4gICAgICAgICAgaWYgKHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlci5hY3RpdmVPcHRpb24gJiYgdGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLmF1dG9jb21wbGV0ZSkge1xyXG4gICAgICAgICAgICBzZWxlY3RlZE9wdGlvbiA9IHt9O1xyXG4gICAgICAgICAgICBzZWxlY3RlZE9wdGlvbi5vcHRpb24gPSB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIuYWN0aXZlT3B0aW9uO1xyXG4gICAgICAgICAgICBzZWxlY3RlZE9wdGlvbi5zb3VyY2UgPSB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIuYXV0b2NvbXBsZXRlO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKHNlbGVjdGVkT3B0aW9uKSB7XHJcbiAgICAgICAgICAgIHRoaXMuc2VsZWN0ZWQoc2VsZWN0ZWRPcHRpb24pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRFdmVudFJlc3BvbnNlID0gKGV2KSA9PiB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBHcmlkRXZlbnQpIHtcclxuICAgICAgaWYgKHRoaXMubG9va3VwR3JpZEV2ZW50KGV2KSA9PSB0cnVlKSB7XHJcbiAgICAgICAgdGhpcy5ncmlkUmVzcG9uc2UoZXYpO1xyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmdyaWRSZXNwb25zZShldik7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBncmlkUmVzcG9uc2UgPSAoZXYpID0+IHtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG4gICAgICAgIC8vIHRoaXMuc2V0UmVzdWx0KGV2LmRhdGEpO1xyXG4gICAgICAgIHRoaXMucmVzdWx0ID0gZXYuZGF0YTtcclxuICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gICAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSAhdGhpcy5pc1BhbmVsT3BlbjtcclxuICAgICAgICBicmVhaztcclxuXHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcGVuID0gKGV2ZW50KSA9PiB7XHJcbiAgICB0aGlzLmhpZGVUZW1wbGF0ZUJveCA9IGZhbHNlO1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSAhdGhpcy5pc1BhbmVsT3BlbjtcclxuICAgICAgdGhpcy5jYWxjR3JpZFdpZHRoKCk7XHJcbiAgICB9LCAwKTtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uUEFORUxPUEVOKTtcclxuICB9XHJcblxyXG4gIG9wZW5QYW5lbExpc3QgPSAoZXZlbnQpID0+IHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLnNlYXJjaElucHV0Mi5vcGVuUGFuZWwoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgY2FsY1dpZHRoID0gKCkgPT4ge1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgaWYgKHRoaXMubG9va3VwZm9ybWZpZWxkICYmIHRoaXMubG9va3VwZm9ybWZpZWxkLm5hdGl2ZUVsZW1lbnQgJiYgdGhpcy5sb29rdXBmb3JtZmllbGQubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aCkge1xyXG4gICAgICB0aGlzLmNoaXB3aWR0aCA9ICh0aGlzLmxvb2t1cGZvcm1maWVsZC5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoIC0gNDIpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY2hpcG1vdXNlRW50ZXIgPSAoKSA9PiB7XHJcbiAgICB0aGlzLnJlbW92YWJsZSA9IHRydWU7XHJcbiAgfVxyXG5cclxuICBjaGlwbW91c2VMZWF2ZSA9ICgpID0+IHtcclxuICAgIHRoaXMucmVtb3ZhYmxlID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgdGhpcy5yZXN1bHQucHVzaCh2YWx1ZS50cmltKCkpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dCkge1xyXG4gICAgICBpbnB1dC52YWx1ZSA9ICcnO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlKGNvZGU6IGFueSk6IHZvaWQge1xyXG5cclxuICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgIGNhc2UgdGhpcy5sb29rdXBUeXBlVmFsdWVzLk1VTFRJOlxyXG4gICAgICAgIGNvbnN0IGluZGV4ID0gdGhpcy5yZXN1bHQuaW5kZXhPZihjb2RlKTtcclxuICAgICAgICBpZiAoaW5kZXggPj0gMCkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgdGhpcy5oaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICAgICAgICB0aGlzLnJlc3VsdCA9IHt9O1xyXG4gICAgICAgIHRoaXMubG9va3VwQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICAgICAgICB0aGlzLmRpc3BsYXlWYWx1ZSA9ICcnO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5SRU1PVkUpO1xyXG4gIH1cclxuXHJcbiAgc2VsZWN0ZWQoZXZlbnQ6IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQpOiB2b2lkIHtcclxuICAgIGxldCBzZWxlY3RlZE9wdGlvbjogQXJyYXk8VD4gfCBUID0gW107XHJcbiAgICB0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJID8gc2VsZWN0ZWRPcHRpb24ucHVzaChldmVudC5vcHRpb24udmFsdWUpIDogc2VsZWN0ZWRPcHRpb24gPSBldmVudC5vcHRpb24udmFsdWU7XHJcbiAgICBpZiAodGhpcy5yZXN1bHRGb3JtYXRmbikge1xyXG4gICAgICB0aGlzLnJlc3VsdCA9IHRoaXMucmVzdWx0Rm9ybWF0Zm4oc2VsZWN0ZWRPcHRpb24pO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5yZXN1bHQgPSAoc2VsZWN0ZWRPcHRpb24gYXMgVCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnNlYXJjaElucHV0Lm5hdGl2ZUVsZW1lbnQudmFsdWUgPSAnJztcclxuICAgIC8vIHRoaXMubG9va3VwQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICAgIHRoaXMuaGlkZVRlbXBsYXRlQm94ID0gdHJ1ZTtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICB9XHJcblxyXG4gIHBhbmVsT3BlbigpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5pc1BhbmVsT3BlbiA9IHRydWU7XHJcbiAgICB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBwYW5lbENsb3NlKCk6IHZvaWQge1xyXG4gICAgLy8vLyB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBsb29rdXBEaXNwbGF5Rm4gPSAoaXRlbTogVCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuZGlzcGxheUZuKSB7XHJcbiAgICAgIHRoaXMuZGlzcGxheVZhbHVlID0gdGhpcy5kaXNwbGF5Rm4oaXRlbSk7XHJcbiAgICAgIHJldHVybiB0aGlzLmRpc3BsYXlWYWx1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHJlc3VsdExvb2t1cERpc3BsYXlGbiA9IChpdGVtOiBUKSA9PiB7XHJcbiAgICBpZiAodGhpcy5kaXNwbGF5Rm4pIHtcclxuICAgICAgcmV0dXJuIHRoaXMuZGlzcGxheUZuKGl0ZW0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG5cclxuICByb3dTZWxlY3Rpb24gPSAoKSA9PiB7XHJcbiAgICBjb25zdCBzZWxlY3RlZFJvd3MgPSB0aGlzLmNvbW1vblNlcnZpY2VFdmVudC5ncmlkU2VsZWN0ZWRSb3dzLnRvSlMoKTtcclxuICAgIGlmIChzZWxlY3RlZFJvd3MgPT0gbnVsbCB8fCBzZWxlY3RlZFJvd3MubGVuZ3RoIDw9IDApIHtcclxuICAgICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5OT1NFTEVDVEVEUk9XKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMucmVzdWx0ID0gc2VsZWN0ZWRSb3dzO1xyXG4gICAgICB0aGlzLmlzUGFuZWxPcGVuID0gZmFsc2U7XHJcbiAgICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICAgICAgdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuY2xlYXJHcmlkU2VsZWN0ZWRSb3coKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGNHcmlkV2lkdGggPSAoKSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgaWYgKHRoaXMuZ3JpZFRlbXBsYXRlMSAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudCAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0KSB7XHJcbiAgICAgICAgdGhpcy5jYWxjUmlnaHQgPSAod2luZG93LmlubmVyV2lkdGggLSB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRMZWZ0KSA8IDg1MCA/XHJcbiAgICAgICAgICAwIDogdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0TGVmdDtcclxuICAgICAgfVxyXG4gICAgICBpZiAodGhpcy5ncmlkVGVtcGxhdGUxICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50ICYmIHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCkge1xyXG4gICAgICAgIHRoaXMuY2FsY0JvdHRvbSA9ICh3aW5kb3cuaW5uZXJIZWlnaHQpIC0gKHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCkgPCAyNTAgP1xyXG4gICAgICAgICAgJzE1MHB4JyA6IHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldFRvcCArICdweCc7XHJcbiAgICAgIH1cclxuXHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgX2ZpbHRlcih2YWw6IHN0cmluZyk6IE9ic2VydmFibGU8VFtdPiB7XHJcblxyXG4gICAgLy8gQWRkIFF1ZXJ5c3RyaW5nIHBhcm1zIGZvciBBdXRvLWNvbXBsZXRlXHJcbiAgICBpZiAoIXRoaXMuZW5hYmxlUXVpY2tMb29rdXApXHJcbiAgICAgIHJldHVybiBvZih1bmRlZmluZWQpXHJcbiAgICAgICAgLnBpcGUoZmluYWxpemUoKCkgPT4geyB9KSk7XHJcbiAgICBsZXQgcmVxdWVzdCA9IHVuZGVmaW5lZDtcclxuICAgIGlmICh0aGlzLnF1aWNrTG9va3VwUmVxdWVzdClcclxuICAgICAgcmVxdWVzdCA9IE9iamVjdC5hc3NpZ24oe30sIHRoaXMucXVpY2tMb29rdXBSZXF1ZXN0KTtcclxuICAgIGVsc2VcclxuICAgICAgcmVxdWVzdCA9IE9iamVjdC5hc3NpZ24oe30sIHRoaXMuY29kZVJlcXVlc3QpO1xyXG4gICAgaWYgKHZhbCkge1xyXG4gICAgICByZXF1ZXN0LnBhcmFtcyA9ICghcmVxdWVzdC5wYXJhbXMpID8gbmV3IEh0dHBQYXJhbXMoKS5zZXQoXCJsb29rdXBzdHJpbmdcIiwgdmFsKSA6IHJlcXVlc3QucGFyYW1zLmFwcGVuZChcImxvb2t1cHN0cmluZ1wiLCB2YWwpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEVBY3Rpb24uQVVUT0NPTVBMRVRFSU5JVCk7XHJcbiAgICByZXR1cm4gdGhpcy5sb29rdXBTZXJ2aWNlLmdldERhdGEocmVxdWVzdClcclxuICAgICAgLnBpcGUoXHJcbiAgICAgICAgbWFwKHJlc3BvbnNlID0+IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdLmZpbHRlcihvcHRpb24gPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIHRoaXMuZGlzcGxheUZuKG9wdGlvbik7XHJcbiAgICAgICAgfSkpXHJcbiAgICAgICk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldFJlc3VsdCh2YWwpIHtcclxuICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJKSB7XHJcbiAgICAgIGlmICghdGhpcy5yZXN1bHRWYWx1ZSkge1xyXG4gICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSBbXTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuc2V0U2VsZWN0aW9uUmVzdWx0KSB7XHJcbiAgICAgIGxldCB1cGRhdGVkRWxlbWVudDogQXJyYXk8YW55PiB8IHt9ID0gdGhpcy5zZXRTZWxlY3Rpb25SZXN1bHQodmFsLCB0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuTVVMVEkpIHtcclxuICAgICAgICBpZiAodXBkYXRlZEVsZW1lbnQgIT0gbnVsbCAmJiBBcnJheS5pc0FycmF5KHVwZGF0ZWRFbGVtZW50KSkge1xyXG4gICAgICAgICAgdXBkYXRlZEVsZW1lbnQuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZS5wdXNoKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbihlbGVtZW50KTtcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdXBkYXRlZEVsZW1lbnQ7XHJcbiAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgIGNhc2UgRUxvb2t1cFR5cGUuTVVMVEk6XHJcbiAgICAgICAgICBpZiAodmFsICYmIHZhbC5jb25zdHJ1Y3RvciA9PT0gQXJyYXkpIHtcclxuICAgICAgICAgICAgdmFsLmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICAgICAgY29uc3QgZmlsdGVyZWRWYWx1ZSA9IHRoaXMucmVzdWx0VmFsdWUuZmlsdGVyKCh4KSA9PiAoeC5pZCA9PT0gZWxlbWVudC5pZCkpO1xyXG4gICAgICAgICAgICAgIGlmICghZmlsdGVyZWRWYWx1ZSB8fCBmaWx0ZXJlZFZhbHVlLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZS5wdXNoKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4oZWxlbWVudCk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4geC5pZCA9PT0gdmFsLmlkKTtcclxuICAgICAgICAgICAgaWYgKCghZmlsdGVyZWRWYWx1ZSkgfHwgKGZpbHRlcmVkVmFsdWUgJiYgZmlsdGVyZWRWYWx1ZS5sZW5ndGggPD0gMCkpIHtcclxuICAgICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2godmFsKTtcclxuICAgICAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbih2YWwpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICBkZWZhdWx0OlxyXG4gICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHZhbDtcclxuICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHZhbCk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBjb25maWd1cmVGaWx0ZXJlZE9wdGlvbnMoKSB7XHJcblxyXG4gICAgaWYgKHRoaXMubW9kZSA9PT0gTW9kZS5TRUxFQ1QpIHtcclxuICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSB0aGlzLl9maWx0ZXIoJycpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSB0aGlzLmxvb2t1cEN0cmwudmFsdWVDaGFuZ2VzLnBpcGUoXHJcbiAgICAgICAgZGVib3VuY2VUaW1lKDQwMCksXHJcbiAgICAgICAgZGlzdGluY3RVbnRpbENoYW5nZWQoKSxcclxuICAgICAgICBzd2l0Y2hNYXAoKHZhbHVlKSA9PiB7XHJcbiAgICAgICAgICBpZiAodmFsdWUgIT09IG51bGwpIHtcclxuICAgICAgICAgICAgcmV0dXJuIHRoaXMuX2ZpbHRlcih2YWx1ZSB8fCAnJyk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSksXHJcbiAgICAgICAgZmluYWxpemUoKCkgPT4geyB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLk9OUkVBRFkpOyB9KVxyXG4gICAgICApO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbn1cclxuIl19