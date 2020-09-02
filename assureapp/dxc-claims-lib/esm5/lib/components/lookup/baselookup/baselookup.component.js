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
                    template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field class=\"example-chip-list\" #lookupformfield [class.disabled]=\"disabled\">\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <div id=\"multichips\">\r\n      <mat-chip-list id=\"multichips\" #chipList aria-label=\"\">\r\n        <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(item)\"\r\n          style=\"margin-bottom: 2%;\">\r\n          {{lookupDisplayFn(item)}}\r\n          <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n        </mat-chip>\r\n      </mat-chip-list>\r\n    </div>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n    <mat-chip-list #chipList aria-label=\"\">\r\n      <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\" [style.display]=\"'block'\"\r\n        [style.background-color]=\"'#fafafa'\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n        (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter() \" (mouseleave)=\"chipmouseLeave()\">\r\n        {{lookupDisplayFn(result)}}\r\n        <mat-icon matChipRemove class=\"\" *ngIf=\"removable\" [style.float]=\"'right'\">cancel</mat-icon>\r\n      </mat-chip>\r\n      <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n      </ng-container>\r\n    </mat-chip-list>\r\n  </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n  <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n  </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n  <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n    <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <input [name]=\"id\" [class.disabled]=\"disabled\" matInput *ngIf=\"displayValue ===''\" focus=\"true\"\r\n        placeholder=\"Search....\" #searchInput [formControl]=\"lookupCtrl\" class=\"mat-input-element\"\r\n        #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n      <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n      <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"open($event)\" style=\"width:4%; right: 0;float: right;\r\n      position: absolute;\">\r\n        <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n      </div>\r\n      <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n        (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n          {{resultLookupDisplayFn(code)}}\r\n        </mat-option>\r\n      </mat-autocomplete>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n  <input [name]=\"id\" matInput [class.disabled]=\"disabled\" *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search....\"\r\n    #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\"\r\n    class=\"mat-input-element\" />\r\n  <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n  <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"openPanelList($event)\" style=\"right: 0; float: right;\r\n  position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{code['desc']}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n        <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search....\" #searchInput\r\n          [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n\r\n        <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"open($event)\" style=\"right: 0;\r\n        width: 9%;\r\n        right: 0;\r\n        float: right;\r\n        position: absolute;\r\n        bottom: 5%;\">\r\n          <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n        </div>\r\n        <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n          (optionSelected)=\"selected($event)\">\r\n          <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{resultLookupDisplayFn(code)}}\r\n          </mat-option>\r\n        </mat-autocomplete>\r\n      </div>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n  <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n    <input [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search....\" #searchInput\r\n      [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" class=\"mat-input-element\">\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" [class.disabled]=\"disabled\" (click)=\"openPanelList($event)\" style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\">\r\n      <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n    </div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{resultLookupDisplayFn(code)}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n  <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\"\r\n    [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n    <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n      <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n    </div>\r\n  </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n  <div style=\"padding: 15px;\" class=\"base-lookup-grid_height\">\r\n    <div class=\"mb-2 mt-2 btnhieght\" *ngIf=\"defaulttoolbar\">\r\n      <dxc-claims-button iconname=\"done\" [matTooltip]=\"globalResource.tltokButton\" (onclick)=\"rowSelection()\">\r\n      </dxc-claims-button>\r\n    </div>\r\n    <ng-content *ngIf=\"customtoolbar\" select=\"[content='toolbar']\"></ng-content>\r\n    <dxc-claims-grid *ngIf=\"showGrid\" [gridid]=\"'grid'+id\" [paging]=\"true\" [width]=\"gridwidth\"\r\n      [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\"\r\n      [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\"\r\n      [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n      [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"true\"\r\n      [serversidesort]=\"true\">\r\n    </dxc-claims-grid>\r\n  </div>\r\n</ng-template>\r\n<dxc-claims-dialog #activationdialog *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\"\r\n  isCloseVisible=\"true\" (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div class=\"modal-content\" style=\"position: inherit;\" class=\"base-lookup-dialog\">\r\n    <div class=\"modal-header\">\r\n      <dxc-claims-label [text]=\"label\"></dxc-claims-label>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body baselookup-modal-body\">\r\n    <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFzZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9iYXNlbG9va3VwL2Jhc2Vsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQ0EsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sd0RBQXdELENBQUM7QUFDbkcsT0FBTyxFQUNMLFNBQVMsRUFBRSxVQUFVLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQ3ZELFlBQVksRUFBaUIsaUJBQWlCLEVBQUUsWUFBWSxFQUFFLFdBQVcsRUFDMUUsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBRSxLQUFLLEVBQUUsS0FBSyxFQUFLLE1BQU0sdUJBQXVCLENBQUM7QUFDeEQsT0FBTyxFQUFnQyxlQUFlLEVBQUUsc0JBQXNCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUV2SCxPQUFPLEVBQWMsRUFBRSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3RDLE9BQU8sRUFBRSxHQUFHLEVBQWEsWUFBWSxFQUFFLG9CQUFvQixFQUFFLFNBQVMsRUFBc0IsUUFBUSxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDN0gsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3hFLE9BQU8sRUFBRSxTQUFTLEVBQUUsZ0JBQWdCLEVBQWtCLE1BQU0saUNBQWlDLENBQUM7QUFFOUYsT0FBTyxFQUFFLFdBQVcsRUFBRSxJQUFJLEVBQUUsUUFBUSxFQUFFLE1BQU0sK0JBQStCLENBQUM7QUFDNUUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQ3RELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSxxQ0FBcUMsQ0FBQztBQUNsRSxPQUFPLEVBQUUsT0FBTyxJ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aEIsMENBQzhCOztJQXFDOUIsZ0RBUUM7O0lBRUQsMkNBYUM7O0lBRUQsbUNBT0M7O0lBRUQsNENBSUM7O0lBRUQsd0NBS0M7O0lBRUQsNkNBRUM7O0lBRUQsNkNBRUM7O0lBMkRELDhDQUtDOztJQUVELG9EQUlDOztJQUlELDJDQVVDOztJQUVELDRDQVlDOzs7OztJQWpNVyxxQ0FBeUM7Ozs7O0lBQUUsNENBQW9DOzs7OztJQUFFLGlEQUFrQzs7Ozs7SUFBRSwwQ0FBZ0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBCdXR0b25Db21wb25lbnQgfSBmcm9tICcuLy4uLy4uL2J1dHRvbi9idXR0b24uY29tcG9uZW50JztcclxuaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vLi4vLi4vc2VydmljZXMvc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LCBFbGVtZW50UmVmLCBWaWV3Q2hpbGQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsIEFmdGVyVmlld0luaXQsIFZpZXdFbmNhcHN1bGF0aW9uLCBDb250ZW50Q2hpbGQsIFRlbXBsYXRlUmVmLCBPbkRlc3Ryb3lcclxufSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRm9ybUNvbnRyb2wgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENPTU1BLCBFTlRFUiwgVCB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9rZXljb2Rlcyc7XHJcbmltcG9ydCB7IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQsIE1hdEF1dG9jb21wbGV0ZSwgTWF0QXV0b2NvbXBsZXRlVHJpZ2dlciB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2F1dG9jb21wbGV0ZSc7XHJcbmltcG9ydCB7IE1hdENoaXBJbnB1dEV2ZW50IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvY2hpcHMnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlLCBvZiB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBtYXAsIHN0YXJ0V2l0aCwgZGVib3VuY2VUaW1lLCBkaXN0aW5jdFVudGlsQ2hhbmdlZCwgc3dpdGNoTWFwLCBmaWx0ZXIsIGNhdGNoRXJyb3IsIGZpbmFsaXplIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBMb29rdXBTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vLi4vc2VydmljZXMvbG9va3VwL2xvb2t1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRXZlbnRUeXBlLCBSb3dTZWxlY3Rpb25UeXBlLCBJRXZlbnRSZXNwb25zZSB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9ncmlkL2dyaWQubW9kZWwnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRU1ldGhvZCB9IGZyb20gJy4uLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4uLy4uLy4uL2hlbHBlcnMvZ3JpZC9oZWxwZXInO1xyXG5pbXBvcnQgeyBHcmlkU2VydmljZSB9IGZyb20gJy4uLy4uLy4uL3NlcnZpY2VzL2dyaWQvZ3JpZC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRUFjdGlvbiBhcyBBY3Rpb24sIEVBY3Rpb24gfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgR3JpZENvbXBvbmVudCB9IGZyb20gJy4uLy4uL2dyaWQvZ3JpZC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBBY3Rpb24gYXMgR3JpZEFjdGlvbiB9IGZyb20gJy4uLy4uL2dyaWQvZ3JpZGFjdGlvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtYmFzZWxvb2t1cCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2Jhc2Vsb29rdXAuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2Jhc2Vsb29rdXAuY29tcG9uZW50LnNjc3MnXSxcclxuICBlbmNhcHN1bGF0aW9uOiBWaWV3RW5jYXBzdWxhdGlvbi5Ob25lXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBCYXNlbG9va3VwQ29tcG9uZW50PFQ+IGltcGxlbWVudHMgT25Jbml0LCBPbkRlc3Ryb3ksIEFmdGVyVmlld0luaXQge1xyXG4gIEBWaWV3Q2hpbGQoJ3NlYXJjaElucHV0JywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaElucHV0OiBFbGVtZW50UmVmPEhUTUxJbnB1dEVsZW1lbnQ+O1xyXG4gIEBWaWV3Q2hpbGQoJ3NlYXJjaElucHV0JywgeyByZWFkOiBNYXRBdXRvY29tcGxldGVUcmlnZ2VyLCBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaElucHV0QXV0b1RyaWdnZXI7XHJcbiAgQFZpZXdDaGlsZCgnaW5wdXQnLCB7IHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoSW5wdXQyOiBNYXRBdXRvY29tcGxldGVUcmlnZ2VyO1xyXG4gIEBWaWV3Q2hpbGQoJ2F1dG8nLCB7IHN0YXRpYzogZmFsc2UgfSkgbWF0QXV0b2NvbXBsZXRlOiBNYXRBdXRvY29tcGxldGU7XHJcbiAgQFZpZXdDaGlsZCgnbG9va3VwZm9ybWZpZWxkJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGxvb2t1cGZvcm1maWVsZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdncmlkVGVtcGxhdGUxJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGdyaWRUZW1wbGF0ZTE6IEVsZW1lbnRSZWY7XHJcbiAgLy9AVmlld0NoaWxkKCdsb29rdXBHcmlkJywgeyBzdGF0aWM6IGZhbHNlIH0pIGxvb2t1cEdyaWQ6IEdyaWRDb21wb25lbnQ7XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLlNFTEVDVDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdrZXknKSBrZXk6IHN0cmluZztcclxuICBASW5wdXQoJ3JlcXVpcmVkJykgcmVxdWlyZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCdzb3VyY2VyZXF1ZXN0JykgY29kZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgncmVzb3VyY2VyZXF1ZXN0JykgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBjb2RlR3JpZFN0YXRlUmVxOiBJUmVxdWVzdDtcclxuICBASW5wdXQoJ2RlZmF1bHR0b29sYmFyJykgZGVmYXVsdHRvb2xiYXI6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBJbnB1dCgnY3VzdG9tdG9vbGJhcicpIGN1c3RvbXRvb2xiYXI6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoJ2N1c3RvbXBhbmVsJykgY3VzdG9tUGFuZWwgPSBmYWxzZTtcclxuICBASW5wdXQoJ292ZXJyaWRlbW9kYWwnKSBvdmVycmlkZU1vZGFsID0gZmFsc2U7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoJ2Rpc3BsYXlmbicpIGRpc3BsYXlGbjogKGlucHV0OiBhbnkpID0+ICcnO1xyXG4gIEBJbnB1dCgncmVzdWx0Zm9ybWF0Zm4nKSByZXN1bHRGb3JtYXRmbjogKGlucHV0OiBhbnkpID0+IFQ7XHJcbiAgQElucHV0KCkgbm9kZSA9ICcnO1xyXG4gIEBJbnB1dCgnc2V0U2VsZWN0aW9uUmVzdWx0Jykgc2V0U2VsZWN0aW9uUmVzdWx0OiAoaW5wdXQ6IGFueSwgcmVzdWx0OiBhbnkpID0+IFt7fV07XHJcbiAgQElucHV0KCdsb29rdXBHcmlkRXZlbnQnKSBsb29rdXBHcmlkRXZlbnQ6IChpbnB1dDogYW55KSA9PiBib29sZWFuO1xyXG4gIEBJbnB1dCgnZ3JpZHN0YXRlcmVxdWVzdCcpIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZW5hYmxlcXVpY2tsb29rdXAnKSBlbmFibGVRdWlja0xvb2t1cDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCdxdWlja2xvb2t1cHJlcXVlc3QnKSBxdWlja0xvb2t1cFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG5cclxuXHJcbiAgQE91dHB1dCgpXHJcbiAgcmVzdWx0Q2hhbmdlOiBFdmVudEVtaXR0ZXI8VCB8IEFycmF5PFQ+PiA9IG5ldyBFdmVudEVtaXR0ZXI8VCB8IEFycmF5PFQ+PigpO1xyXG5cclxuICBAT3V0cHV0KCkgbG9va3VwRXZlbnQ6IEV2ZW50RW1pdHRlcjxFQWN0aW9uPiA9IG5ldyBFdmVudEVtaXR0ZXI8RUFjdGlvbj4oKTtcclxuXHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHJlc3VsdCgpIHtcclxuICAgIHJldHVybiB0aGlzLnJlc3VsdFZhbHVlO1xyXG4gIH1cclxuXHJcbiAgc2V0IHJlc3VsdCh2YWwpIHtcclxuICAgIHRoaXMuc2V0UmVzdWx0KHZhbCk7XHJcbiAgICB0aGlzLnJlc3VsdENoYW5nZS5lbWl0KHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIHJlc3VsdFZhbHVlO1xyXG4gIEBJbnB1dCgpIGlzUGFuZWxPcGVuID0gZmFsc2U7XHJcblxyXG4gIEBPdXRwdXQoKSBpc1BhbmVsT3BlbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Ym9vbGVhbj4oKTtcclxuICBnbG9iYWxSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICB2aXNpYmxlID0gdHJ1ZTtcclxuICBzZWxlY3RhYmxlID0gdHJ1ZTtcclxuICByZW1vdmFibGUgPSB0cnVlO1xyXG4gIHNlcGFyYXRvcktleXNDb2RlczogbnVtYmVyW10gPSBbRU5URVIsIENPTU1BXTtcclxuICBsb29rdXBDdHJsID0gbmV3IEZvcm1Db250cm9sKCk7XHJcbiAgZmlsdGVyZWRPcHRpb25zOiBPYnNlcnZhYmxlPFRbXT47XHJcbiAgbG9va3VwVHlwZVZhbHVlcyA9IEVMb29rdXBUeXBlO1xyXG4gIGxvb2t1cE1vZGVWYWx1ZXMgPSBNb2RlO1xyXG4gIGNoaXB3aWR0aCA9IDMzMjtcclxuICBkaXNwbGF5VmFsdWUgPSAnJztcclxuICBoaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICBSb3dTZWxlY3Rpb25UeXBlVmFsdWVzID0gUm93U2VsZWN0aW9uVHlwZTtcclxuICBncmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGNhbGNSaWdodCA9IHVuZGVmaW5lZDtcclxuICBjYWxjQm90dG9tID0gdW5kZWZpbmVkO1xyXG4gIHNob3dHcmlkID0gdHJ1ZTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIHByaXZhdGUgbG9va3VwU2VydmljZTogTG9va3VwU2VydmljZSwgcHJpdmF0ZSBjb21tb25TZXJ2aWNlRXZlbnQ6IEhlbHBlciwgcHJpdmF0ZSBncmlkU2VydmljZTogR3JpZFNlcnZpY2UpIHtcclxuICAgIGNvbnNvbGUubG9nKCd0aGlzLnR5cGUnLCB0aGlzLmxvb2t1cFR5cGUpO1xyXG4gIH1cclxuXHJcbiAgQENvbnRlbnRDaGlsZChUZW1wbGF0ZVJlZiwgeyBzdGF0aWM6IHRydWUgfSlcclxuICB0ZW1wbGF0ZVJlZjogVGVtcGxhdGVSZWY8YW55PjtcclxuXHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5nbG9iYWxSZXNvdXJjZSA9IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2U7XHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSB0aGlzLmxvb2t1cFR5cGVWYWx1ZXMuU0lOR0xFKSB7XHJcbiAgICAgIHRoaXMucmVtb3ZhYmxlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmNvbmZpZ3VyZUZpbHRlcmVkT3B0aW9ucygpO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5PTkxPQUQpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLmNvZGVSZXF1ZXN0ID0gbnVsbDtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IHRoaXMubG9va3VwVHlwZVZhbHVlcy5TSU5HTEUpIHtcclxuICAgICAgdGhpcy5jYWxjV2lkdGgoKTtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIpIHtcclxuICAgICAgdGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLnBhbmVsQ2xvc2luZ0FjdGlvbnMuc3Vic2NyaWJlKFxyXG4gICAgICAgIChyZXN1bHQpID0+IHtcclxuICAgICAgICAgIGxldCBzZWxlY3RlZE9wdGlvbiA9IHVuZGVmaW5lZDtcclxuICAgICAgICAgIGlmICh0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIuYWN0aXZlT3B0aW9uICYmIHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlci5hdXRvY29tcGxldGUpIHtcclxuICAgICAgICAgICAgc2VsZWN0ZWRPcHRpb24gPSB7fTtcclxuICAgICAgICAgICAgc2VsZWN0ZWRPcHRpb24ub3B0aW9uID0gdGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLmFjdGl2ZU9wdGlvbjtcclxuICAgICAgICAgICAgc2VsZWN0ZWRPcHRpb24uc291cmNlID0gdGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLmF1dG9jb21wbGV0ZTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChzZWxlY3RlZE9wdGlvbikge1xyXG4gICAgICAgICAgICB0aGlzLnNlbGVjdGVkKHNlbGVjdGVkT3B0aW9uKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBncmlkRXZlbnRSZXNwb25zZSA9IChldikgPT4ge1xyXG4gICAgaWYgKHRoaXMubG9va3VwR3JpZEV2ZW50KSB7XHJcbiAgICAgIGlmICh0aGlzLmxvb2t1cEdyaWRFdmVudChldikgPT0gdHJ1ZSkge1xyXG4gICAgICAgIHRoaXMuZ3JpZFJlc3BvbnNlKGV2KTtcclxuICAgICAgfVxyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5ncmlkUmVzcG9uc2UoZXYpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZFJlc3BvbnNlID0gKGV2KSA9PiB7XHJcbiAgICBzd2l0Y2ggKGV2LmV2ZW50dHlwZSkge1xyXG4gICAgICBjYXNlIEV2ZW50VHlwZS5DTElDSzpcclxuICAgICAgICAvLyB0aGlzLnNldFJlc3VsdChldi5kYXRhKTtcclxuICAgICAgICB0aGlzLnJlc3VsdCA9IGV2LmRhdGE7XHJcbiAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odGhpcy5yZXN1bHQpO1xyXG4gICAgICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICAgICAgICB0aGlzLmlzUGFuZWxPcGVuID0gIXRoaXMuaXNQYW5lbE9wZW47XHJcbiAgICAgICAgYnJlYWs7XHJcblxyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb3BlbiA9IChldmVudCkgPT4ge1xyXG4gICAgdGhpcy5oaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLmlzUGFuZWxPcGVuID0gIXRoaXMuaXNQYW5lbE9wZW47XHJcbiAgICAgIHRoaXMuY2FsY0dyaWRXaWR0aCgpO1xyXG4gICAgfSwgMCk7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLlBBTkVMT1BFTik7XHJcbiAgfVxyXG5cclxuICBvcGVuUGFuZWxMaXN0ID0gKGV2ZW50KSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5zZWFyY2hJbnB1dDIub3BlblBhbmVsKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIGNhbGNXaWR0aCA9ICgpID0+IHtcclxuICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogcmFkaXhcclxuICAgIGlmICh0aGlzLmxvb2t1cGZvcm1maWVsZCAmJiB0aGlzLmxvb2t1cGZvcm1maWVsZC5uYXRpdmVFbGVtZW50ICYmIHRoaXMubG9va3VwZm9ybWZpZWxkLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGgpIHtcclxuICAgICAgdGhpcy5jaGlwd2lkdGggPSAodGhpcy5sb29rdXBmb3JtZmllbGQubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aCAtIDQyKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNoaXBtb3VzZUVudGVyID0gKCkgPT4ge1xyXG4gICAgdGhpcy5yZW1vdmFibGUgPSB0cnVlO1xyXG4gIH1cclxuXHJcbiAgY2hpcG1vdXNlTGVhdmUgPSAoKSA9PiB7XHJcbiAgICB0aGlzLnJlbW92YWJsZSA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgYWRkKGV2ZW50OiBNYXRDaGlwSW5wdXRFdmVudCk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXQgPSBldmVudC5pbnB1dDtcclxuICAgIGNvbnN0IHZhbHVlID0gZXZlbnQudmFsdWU7XHJcblxyXG4gICAgaWYgKCh2YWx1ZSB8fCAnJykudHJpbSgpKSB7XHJcbiAgICAgIHRoaXMucmVzdWx0LnB1c2godmFsdWUudHJpbSgpKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAoaW5wdXQpIHtcclxuICAgICAgaW5wdXQudmFsdWUgPSAnJztcclxuICAgIH1cclxuICAgIHRoaXMubG9va3VwQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uQUREKTtcclxuICB9XHJcblxyXG4gIHJlbW92ZShjb2RlOiBhbnkpOiB2b2lkIHtcclxuXHJcbiAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICBjYXNlIHRoaXMubG9va3VwVHlwZVZhbHVlcy5NVUxUSTpcclxuICAgICAgICBjb25zdCBpbmRleCA9IHRoaXMucmVzdWx0LmluZGV4T2YoY29kZSk7XHJcbiAgICAgICAgaWYgKGluZGV4ID49IDApIHtcclxuICAgICAgICAgIHRoaXMucmVzdWx0LnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHRoaXMuaGlkZVRlbXBsYXRlQm94ID0gZmFsc2U7XHJcbiAgICAgICAgdGhpcy5yZXN1bHQgPSB7fTtcclxuICAgICAgICB0aGlzLmxvb2t1cEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgICAgICAgdGhpcy5kaXNwbGF5VmFsdWUgPSAnJztcclxuICAgICAgICBicmVhaztcclxuICAgIH1cclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uUkVNT1ZFKTtcclxuICB9XHJcblxyXG4gIHNlbGVjdGVkKGV2ZW50OiBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50KTogdm9pZCB7XHJcbiAgICBsZXQgc2VsZWN0ZWRPcHRpb246IEFycmF5PFQ+IHwgVCA9IFtdO1xyXG4gICAgdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSA/IHNlbGVjdGVkT3B0aW9uLnB1c2goZXZlbnQub3B0aW9uLnZhbHVlKSA6IHNlbGVjdGVkT3B0aW9uID0gZXZlbnQub3B0aW9uLnZhbHVlO1xyXG4gICAgaWYgKHRoaXMucmVzdWx0Rm9ybWF0Zm4pIHtcclxuICAgICAgdGhpcy5yZXN1bHQgPSB0aGlzLnJlc3VsdEZvcm1hdGZuKHNlbGVjdGVkT3B0aW9uKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMucmVzdWx0ID0gKHNlbGVjdGVkT3B0aW9uIGFzIFQpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5zZWFyY2hJbnB1dC5uYXRpdmVFbGVtZW50LnZhbHVlID0gJyc7XHJcbiAgICAvLyB0aGlzLmxvb2t1cEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgICB0aGlzLmhpZGVUZW1wbGF0ZUJveCA9IHRydWU7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLkFERCk7XHJcbiAgfVxyXG5cclxuICBwYW5lbE9wZW4oKTogdm9pZCB7XHJcbiAgICAvLy8vIHRoaXMuaXNQYW5lbE9wZW4gPSB0cnVlO1xyXG4gICAgdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgcGFuZWxDbG9zZSgpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgbG9va3VwRGlzcGxheUZuID0gKGl0ZW06IFQpID0+IHtcclxuICAgIGlmICh0aGlzLmRpc3BsYXlGbikge1xyXG4gICAgICB0aGlzLmRpc3BsYXlWYWx1ZSA9IHRoaXMuZGlzcGxheUZuKGl0ZW0pO1xyXG4gICAgICByZXR1cm4gdGhpcy5kaXNwbGF5VmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZXN1bHRMb29rdXBEaXNwbGF5Rm4gPSAoaXRlbTogVCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuZGlzcGxheUZuKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLmRpc3BsYXlGbihpdGVtKTtcclxuICAgIH1cclxuICB9XHJcblxyXG5cclxuXHJcbiAgcm93U2VsZWN0aW9uID0gKCkgPT4ge1xyXG4gICAgY29uc3Qgc2VsZWN0ZWRSb3dzID0gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZFNlbGVjdGVkUm93cy50b0pTKCk7XHJcbiAgICBpZiAoc2VsZWN0ZWRSb3dzID09IG51bGwgfHwgc2VsZWN0ZWRSb3dzLmxlbmd0aCA8PSAwKSB7XHJcbiAgICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uTk9TRUxFQ1RFRFJPVyk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnJlc3VsdCA9IHNlbGVjdGVkUm93cztcclxuICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLkFERCk7XHJcbiAgICAgIHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmNsZWFyR3JpZFNlbGVjdGVkUm93KCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjR3JpZFdpZHRoID0gKCkgPT4ge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIGlmICh0aGlzLmdyaWRUZW1wbGF0ZTEgJiYgdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQgJiYgdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0TGVmdCkge1xyXG4gICAgICAgIHRoaXMuY2FsY1JpZ2h0ID0gKHdpbmRvdy5pbm5lcldpZHRoIC0gdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0TGVmdCkgPCA4NTAgP1xyXG4gICAgICAgICAgMCA6IHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldExlZnQ7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHRoaXMuZ3JpZFRlbXBsYXRlMSAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudCAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRUb3ApIHtcclxuICAgICAgICB0aGlzLmNhbGNCb3R0b20gPSAod2luZG93LmlubmVySGVpZ2h0KSAtICh0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRUb3ApIDwgMjUwID9cclxuICAgICAgICAgICcxNTBweCcgOiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRUb3AgKyAncHgnO1xyXG4gICAgICB9XHJcblxyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIF9maWx0ZXIodmFsOiBzdHJpbmcpOiBPYnNlcnZhYmxlPFRbXT4ge1xyXG5cclxuICAgIC8vIEFkZCBRdWVyeXN0cmluZyBwYXJtcyBmb3IgQXV0by1jb21wbGV0ZVxyXG4gICAgaWYgKCF0aGlzLmVuYWJsZVF1aWNrTG9va3VwKVxyXG4gICAgICByZXR1cm4gb2YodW5kZWZpbmVkKVxyXG4gICAgICAgIC5waXBlKGZpbmFsaXplKCgpID0+IHsgfSkpO1xyXG4gICAgbGV0IHJlcXVlc3QgPSB1bmRlZmluZWQ7XHJcbiAgICBpZiAodGhpcy5xdWlja0xvb2t1cFJlcXVlc3QpXHJcbiAgICAgIHJlcXVlc3QgPSBPYmplY3QuYXNzaWduKHt9LCB0aGlzLnF1aWNrTG9va3VwUmVxdWVzdCk7XHJcbiAgICBlbHNlXHJcbiAgICAgIHJlcXVlc3QgPSBPYmplY3QuYXNzaWduKHt9LCB0aGlzLmNvZGVSZXF1ZXN0KTtcclxuICAgIGlmICh2YWwpIHtcclxuICAgICAgcmVxdWVzdC5wYXJhbXMgPSAoIXJlcXVlc3QucGFyYW1zKSA/IG5ldyBIdHRwUGFyYW1zKCkuc2V0KFwibG9va3Vwc3RyaW5nXCIsIHZhbCkgOiByZXF1ZXN0LnBhcmFtcy5hcHBlbmQoXCJsb29rdXBzdHJpbmdcIiwgdmFsKTtcclxuICAgIH1cclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChFQWN0aW9uLkFVVE9DT01QTEVURUlOSVQpO1xyXG4gICAgcmV0dXJuIHRoaXMubG9va3VwU2VydmljZS5nZXREYXRhKHJlcXVlc3QpXHJcbiAgICAgIC5waXBlKFxyXG4gICAgICAgIG1hcChyZXNwb25zZSA9PiByZXNwb25zZS5fZW1iZWRkZWRbdGhpcy5ub2RlXS5maWx0ZXIob3B0aW9uID0+IHtcclxuICAgICAgICAgIHJldHVybiB0aGlzLmRpc3BsYXlGbihvcHRpb24pO1xyXG4gICAgICAgIH0pKVxyXG4gICAgICApO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBzZXRSZXN1bHQodmFsKSB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSkge1xyXG4gICAgICBpZiAoIXRoaXMucmVzdWx0VmFsdWUpIHtcclxuICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gW107XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIGlmICh0aGlzLnNldFNlbGVjdGlvblJlc3VsdCkge1xyXG4gICAgICBsZXQgdXBkYXRlZEVsZW1lbnQ6IEFycmF5PGFueT4gfCB7fSA9IHRoaXMuc2V0U2VsZWN0aW9uUmVzdWx0KHZhbCwgdGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJKSB7XHJcbiAgICAgICAgaWYgKHVwZGF0ZWRFbGVtZW50ICE9IG51bGwgJiYgQXJyYXkuaXNBcnJheSh1cGRhdGVkRWxlbWVudCkpIHtcclxuICAgICAgICAgIHVwZGF0ZWRFbGVtZW50LmZvckVhY2goZWxlbWVudCA9PiB7XHJcbiAgICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUucHVzaChlbGVtZW50KTtcclxuICAgICAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4oZWxlbWVudCk7XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHVwZGF0ZWRFbGVtZW50O1xyXG4gICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHRoaXMucmVzdWx0VmFsdWUpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgICBjYXNlIEVMb29rdXBUeXBlLk1VTFRJOlxyXG4gICAgICAgICAgaWYgKHZhbCAmJiB2YWwuY29uc3RydWN0b3IgPT09IEFycmF5KSB7XHJcbiAgICAgICAgICAgIHZhbC5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG4gICAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IGVsZW1lbnQuaWQpKTtcclxuICAgICAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgfHwgZmlsdGVyZWRWYWx1ZS5sZW5ndGggPT09IDApIHtcclxuICAgICAgICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUucHVzaChlbGVtZW50KTtcclxuICAgICAgICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gdGhpcy5yZXN1bHRWYWx1ZS5maWx0ZXIoKHgpID0+IHguaWQgPT09IHZhbC5pZCk7XHJcbiAgICAgICAgICAgIGlmICgoIWZpbHRlcmVkVmFsdWUpIHx8IChmaWx0ZXJlZFZhbHVlICYmIGZpbHRlcmVkVmFsdWUubGVuZ3RoIDw9IDApKSB7XHJcbiAgICAgICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZS5wdXNoKHZhbCk7XHJcbiAgICAgICAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odmFsKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSB2YWw7XHJcbiAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbih2YWwpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgY29uZmlndXJlRmlsdGVyZWRPcHRpb25zKCkge1xyXG5cclxuICAgIGlmICh0aGlzLm1vZGUgPT09IE1vZGUuU0VMRUNUKSB7XHJcbiAgICAgIHRoaXMuZmlsdGVyZWRPcHRpb25zID0gdGhpcy5fZmlsdGVyKCcnKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZmlsdGVyZWRPcHRpb25zID0gdGhpcy5sb29rdXBDdHJsLnZhbHVlQ2hhbmdlcy5waXBlKFxyXG4gICAgICAgIGRlYm91bmNlVGltZSg0MDApLFxyXG4gICAgICAgIGRpc3RpbmN0VW50aWxDaGFuZ2VkKCksXHJcbiAgICAgICAgc3dpdGNoTWFwKCh2YWx1ZSkgPT4ge1xyXG4gICAgICAgICAgaWYgKHZhbHVlICE9PSBudWxsKSB7XHJcbiAgICAgICAgICAgIHJldHVybiB0aGlzLl9maWx0ZXIodmFsdWUgfHwgJycpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0pLFxyXG4gICAgICAgIGZpbmFsaXplKCgpID0+IHsgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5PTlJFQURZKTsgfSlcclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbiJdfQ==