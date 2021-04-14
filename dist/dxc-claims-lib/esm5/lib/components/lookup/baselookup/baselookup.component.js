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
import { Observable, of } from 'rxjs';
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
        this.addrequired = false;
        this.autosearchrequired = true;
        this.defaulttoolbar = true;
        this.customtoolbar = false;
        this.customPanel = false;
        this.overrideModal = false;
        this.disabled = false;
        this.node = '';
        this.enableQuickLookup = true;
        this.typeAheadLength = 0;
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
            _this.calcWidth();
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
        this.addColumn = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            if (!_this.result.includes(_this.lookupCtrl.value) && _this.lookupCtrl.value != '' && _this.lookupCtrl.value != null) {
                _this.result.push(_this.lookupCtrl.value);
            }
            _this.lookupCtrl.setValue(null);
            _this.lookupEvent.emit(Action.ADD);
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
        this.clearLookup = (/**
         * @return {?}
         */
        function () {
            switch (_this.lookupType) {
                case ELookupType.SINGLE:
                    _this.resultValue = (/** @type {?} */ ({}));
                    break;
                case ELookupType.MULTI:
                    _this.resultValue = [];
                    break;
            }
            _this.lookupEvent.emit(EAction.CLEAR);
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
        this.filterFn = this.lookupCtrl.valueChanges.pipe(debounceTime(400), distinctUntilChanged(), switchMap((/**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            if (value !== null && value !== '') {
                if (value.length >= _this.typeAheadLength) {
                    return _this._filter(value);
                }
                else {
                    _this.filteredOptions = new Observable();
                    setTimeout((/**
                     * @return {?}
                     */
                    function () {
                        _this.filteredOptions = _this.filterFn;
                    }));
                    return new Observable();
                }
            }
            else {
                _this.filteredOptions = new Observable();
                setTimeout((/**
                 * @return {?}
                 */
                function () {
                    _this.filteredOptions = _this.filterFn;
                }));
                return new Observable();
            }
        })), finalize((/**
         * @return {?}
         */
        function () { _this.lookupEvent.emit(Action.ONREADY); })));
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
        this.calcWidth();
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
     * @return {?}
     */
    BaselookupComponent.prototype._clearFilter = /**
     * @private
     * @return {?}
     */
    function () {
        var _this = this;
        /** @type {?} */
        var list = [];
        return list.filter((/**
         * @param {?} option
         * @return {?}
         */
        function (option) {
            return _this.displayFn(option);
        }));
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
        if (!this.enableQuickLookup) {
            return of(undefined)
                .pipe(finalize((/**
             * @return {?}
             */
            function () { })));
        }
        /** @type {?} */
        var request;
        this.lookupEvent.emit(EAction.AUTOCOMPLETEINIT);
        if (this.quickLookupRequest) {
            request = Object.assign({}, this.quickLookupRequest);
        }
        else {
            request = Object.assign({}, this.codeRequest);
        }
        if (val) {
            request.params = (!request.params) ? new HttpParams().set("lookupstring", val) : request.params.append("lookupstring", val);
        }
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
                            if (_this.addrequired != undefined && !_this.addrequired) {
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
                            }
                            else {
                                if (val.name != '' && val.name != undefined) {
                                    if (!_this.resultValue.includes(val.name)) {
                                        _this.resultValue.push(val.name);
                                    }
                                }
                            }
                        }));
                        if (val.length === 0) {
                            this.resultValue = [];
                        }
                    }
                    else {
                        if (this.addrequired != undefined && !this.addrequired) {
                            /** @type {?} */
                            var filteredValue = this.resultValue.filter((/**
                             * @param {?} x
                             * @return {?}
                             */
                            function (x) { return x.id === val.id; }));
                            if ((!filteredValue) || (filteredValue && filteredValue.length <= 0)) {
                                if (val.id != undefined && val.id > 0) {
                                    this.resultValue.push(val);
                                    this.lookupDisplayFn(val);
                                }
                            }
                        }
                        else {
                            if (val.name != '' && val.name != undefined) {
                                if (!this.resultValue.includes(val.name)) {
                                    this.resultValue.push(val.name);
                                }
                            }
                        }
                    }
                    break;
                default:
                    this.resultValue = val;
                    this.lookupCtrl.setValue(null);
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
        if (this.mode === Mode.SELECT) {
            this.filteredOptions = this._filter('');
        }
        else {
            this.filteredOptions = this.filterFn;
        }
    };
    BaselookupComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-baselookup',
                    template: "<!-- <button mat-raised-button color=\"primary\" (click)=\"open()\">Primary</button> -->\r\n<mat-form-field [attr.tabindex]=\"disabled ? -1 : 0\" class=\"example-chip-list\" [attr.aria-label]=\"label\" #lookupformfield\r\n  [class.disabled]=\"disabled\">\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n    <div id=\"multichips\">\r\n      <mat-chip-list disabled=\"{{disabled ? true : false}}\" id=\"multichips\" #chipList [attr.aria-label]=\"label\">\r\n        <mat-chip *ngFor=\"let item of result\" [selectable]=\"selectable\" [removable]=\"removable\" (removed)=\"remove(item)\"\r\n          >\r\n          <span [attr.tabindex]=\"disabled ? -1 : 0\" role=\"\"\r\n            [attr.aria-label]=\"removeiconarialabel + ', ' + lookupDisplayFn(item)\">\r\n            {{lookupDisplayFn(item)}}</span>\r\n          <mat-icon matChipRemove *ngIf=\"removable\">cancel</mat-icon>\r\n        </mat-chip>\r\n      </mat-chip-list>\r\n    </div>\r\n  </ng-container>\r\n  <ng-container *ngIf=\"lookupType === lookupTypeValues.SINGLE\">\r\n    <mat-chip-list disabled=\"{{disabled ? true : false}}\" #chipList [attr.aria-label]=\"label\">\r\n      <mat-chip *ngIf=\"displayValue !==''\" [style.width.px]=\"chipwidth\" [style.display]=\"'block'\"\r\n        [style.background-color]=\"'#fafafa'\" [selectable]=\"selectable\" [removable]=\"removable\"\r\n        (removed)=\"remove(result)\" (mouseenter)=\"chipmouseEnter()\" (focus)=\"chipmouseEnter()\"\r\n        (mouseleave)=\"chipmouseLeave()\">\r\n        <span [attr.tabindex]=\"disabled ? -1 : 0\"\r\n          [attr.aria-label]=\"removeiconarialabel + ', ' + lookupDisplayFn(result)\" class=\"w-75 float-left\">\r\n          <label class=\"text-truncate\">\r\n            {{lookupDisplayFn(result)}}\r\n          </label>\r\n        </span>\r\n        <span *ngIf=\"removable\">\r\n          <mat-icon matChipRemove class=\"close-chip-icon\" [style.float]=\"'right'\">cancel</mat-icon>\r\n        </span>\r\n      </mat-chip>\r\n      <ng-container *ngTemplateOutlet=\"modeSingleTemplate\">\r\n      </ng-container>\r\n    </mat-chip-list>\r\n  </ng-container>\r\n</mat-form-field>\r\n\r\n<ng-container *ngIf=\"lookupType === lookupTypeValues.MULTI\">\r\n  <ng-container *ngTemplateOutlet=\"modeMultiTemplate\">\r\n  </ng-container>\r\n</ng-container>\r\n<ng-container [ngSwitch]=\"mode\">\r\n  <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n    <ng-container *ngTemplateOutlet=\"gridoverlaytemplate;\">\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-container>\r\n\r\n\r\n<ng-template #modeSingleTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" [class.disabled]=\"disabled\" matInput *ngIf=\"displayValue ===''\" focus=\"true\"\r\n        placeholder=\"Search\" [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" class=\"mat-input-element\"\r\n        #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\" [disabled]=\"disabled\">\r\n      <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"open($event)\" style=\"right: 0;\r\n        float: right;\r\n        position: absolute;\">\r\n        <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n          expand_more\r\n        </span>\r\n      </span> -->\r\n      <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"\r\n        role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"open($event)\" (click)=\"open($event)\"\r\n        style=\"width:4%; right: 0;float: right;\r\n      position: absolute;\" [attr.disabled]=\"disabled\">\r\n        <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n      </div>\r\n      <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n        (optionSelected)=\"selected($event)\">\r\n        <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n          {{resultLookupDisplayFn(code)}}\r\n        </mat-option>\r\n      </mat-autocomplete>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateTemplate>\r\n  <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" matInput [class.disabled]=\"disabled\" *ngIf=\"!hideTemplateBox\" focus=\"true\" placeholder=\"Search\"\r\n    [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\"\r\n    [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\" />\r\n  <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\r\n      float: right;\r\n      position: absolute;\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n      expand_more\r\n    </span>\r\n  </span> -->\r\n  <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\" role=\"button\"\r\n    aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"openPanelList($event)\" (click)=\"openPanelList($event)\"\r\n    style=\"right: 0; float: right;\r\n  position: absolute;\" [attr.disabled]=\"disabled\">\r\n    <input type=\"hidden\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\">\r\n    <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{code['desc']}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n\r\n<ng-template #modeMultiTemplate>\r\n  <ng-container [ngSwitch]=\"mode\">\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.SELECT\">\r\n      <ng-container *ngTemplateOutlet=\"estimateMultiTemplate;\">\r\n      </ng-container>\r\n    </ng-container>\r\n    <ng-container *ngSwitchCase=\"lookupModeValues.GRID\">\r\n      <div class=\"lookup-mode-container px-1\">\r\n        <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search\"\r\n          [attr.aria-label]=\"label\" #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\"\r\n          [matAutocomplete]=\"auto\" class=\"mat-input-element\" [disabled]=\"disabled\">\r\n        <div class=\"addcolumn-icon\" *ngIf=\"addrequired\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"\r\n          role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\" (keyup.enter)=\"addColumn($event)\"\r\n          (click)=\"addColumn($event)\" [attr.disabled]=\"disabled\">\r\n          <mat-icon>add</mat-icon>\r\n        </div>\r\n        <div class=\"mat-select-arrow-wrapper multi-arrow\" *ngIf=\"autosearchrequired\" [attr.tabindex]=\"disabled ? -1 : 0\"\r\n          [class.disabled]=\"disabled\" role=\"button\" aria-haspopup=\"true\" [attr.aria-label]=\"label\"\r\n          (keyup.enter)=\"open($event)\" (click)=\"open($event)\" [attr.disabled]=\"disabled\">\r\n          <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n        </div>\r\n        <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n          (optionSelected)=\"selected($event)\">\r\n          <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n            {{resultLookupDisplayFn(code)}}\r\n          </mat-option>\r\n        </mat-autocomplete>\r\n      </div>\r\n    </ng-container>\r\n  </ng-container>\r\n</ng-template>\r\n\r\n<ng-template #estimateMultiTemplate>\r\n  <div style=\"display: flex; margin-top: -20px; border-bottom: .001em solid;\">\r\n    <input [attr.id]=\"'lookupinput_'+id\" [name]=\"id\" matInput focus=\"true\" [class.disabled]=\"disabled\" placeholder=\"Search\" [attr.aria-label]=\"label\"\r\n      #searchInput [formControl]=\"lookupCtrl\" #input=\"matAutocompleteTrigger\" [matAutocomplete]=\"auto\"\r\n      class=\"mat-input-element\" [disabled]=\"disabled\">\r\n    <!-- <span title=\"Search\" value=\"?\" type=\"submit\" class=\"button\" (click)=\"openPanelList($event)\" style=\"right: 0;\">\r\n      <span class=\"material-icons\" style=\"line-height: 1.5\">\r\n        expand_more\r\n      </span>\r\n    </span> -->\r\n    <div class=\"mat-select-arrow-wrapper\" [attr.tabindex]=\"disabled ? -1 : 0\" [class.disabled]=\"disabled\"\r\n      (click)=\"openPanelList($event)\" (keyup.enter)=\"openPanelList($event)\" role=\"button\" aria-haspopup=\"true\" style=\"width:4%; right: 0;float: right;\r\n    position: absolute; bottom: 10%;\" [attr.disabled]=\"disabled\">\r\n      <div class=\"mat-select-arrow mat-select-padding\"></div>\r\n    </div>\r\n  </div>\r\n  <mat-autocomplete #auto=\"matAutocomplete\" (closed)=\"panelClose()\" (opened)=\"panelOpen()\"\r\n    (optionSelected)=\"selected($event)\">\r\n    <mat-option *ngFor=\"let code of filteredOptions | async\" [value]=\"code\">\r\n      {{resultLookupDisplayFn(code)}}\r\n    </mat-option>\r\n  </mat-autocomplete>\r\n</ng-template>\r\n\r\n<ng-template #gridoverlaytemplate>\r\n  <div id=\"{{id}}_gridtemplate\" #gridTemplate1 class=\"cdk-overlay-pane-grid\" [style.right]=\"calcRight\"\r\n    [style.bottom]=\"calcBottom\" *ngIf=\"isPanelOpen && gridMode === gridModeValues.SELECT\">\r\n    <div class=\"mat-autocomplete-panel mat-autocomplete-visible\">\r\n      <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: true}\"></ng-container>\r\n    </div>\r\n  </div>\r\n</ng-template>\r\n\r\n<ng-template #gridTemplate let-gridwidth=\"width\" let-gridclose=\"close\">\r\n  <div class=\"base-lookup-grid_height p-1\">\r\n    <div class=\"mb-2 mt-2 btnhieght text-right mr-3\" *ngIf=\"defaulttoolbar\">\r\n      <dxc-claims-button id=\"rowdone\" iconname=\"done\" [title]=\"globalResource.tltokButton\" (onclick)=\"rowSelection()\">\r\n      </dxc-claims-button>\r\n    </div>\r\n    <ng-content *ngIf=\"customtoolbar\" select=\"[content='toolbar']\"></ng-content>\r\n    <dxc-claims-grid *ngIf=\"showGrid\" [gridid]=\"'grid'+id\" [paging]=\"true\" [width]=\"gridwidth\"\r\n      [resource]=\"resourceRequest\" (gridEvent)=\"gridEventResponse($event)\"\r\n      [allowrowselection]=\"lookupType === lookupTypeValues.MULTI ? true: false\"\r\n      [rowselection]=\"lookupType === lookupTypeValues.MULTI ? RowSelectionTypeValues.MULTI : RowSelectionTypeValues.SINGLE\"\r\n      [gridrequest]=\"codeRequest\" [gridstaterequest]=\"gridStateRequest\" [node]=\"node\" [serversidefilter]=\"allowServerFilter\"\r\n\t  [clientsidefilter] = \"!allowServerFilter\"\r\n      [serversidesort]=\"true\">\r\n    </dxc-claims-grid>\r\n  </div>\r\n</ng-template>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblBaseLookupDialogHeader\"\r\n  *ngIf=\"!overrideModal && isPanelOpen && gridMode === gridModeValues.MODAl\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"isPanelOpen = !isPanelOpen\">\r\n  <div class=\"p-0\">\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n      <h6 class=\"modal-title ml-2\">\r\n        <dxc-claims-label id=\"lblBaseLookupDialogHeader\" [text]=\"label\"></dxc-claims-label>\r\n      </h6>\r\n    </div>\r\n  </div>\r\n  <div class=\"modal-body baselookup-modal-body\">\r\n    <ng-container *ngTemplateOutlet=\"gridTemplate; context:{width: 800, close: false}\"></ng-container>\r\n  </div>\r\n</dxc-claims-dialog>\r\n",
                    encapsulation: ViewEncapsulation.None,
                    styles: [".example-chip-list{width:100%}.btnhieght{height:38px}.mat-input-element{-webkit-animation:0s 1ms cdk-text-field-autofill-end;animation:0s 1ms cdk-text-field-autofill-end;-webkit-appearance:none;font:inherit;background:0 0;color:currentColor;border:none;outline:0;padding:0;margin:0;height:36px;width:100%;max-width:100%;vertical-align:bottom;text-align:inherit}[hidden]:not([broken]){display:none!important}.button{outline:0;background:rgba(38,50,56,.8);float:left;height:42px;width:42px;text-align:center;border:0;color:#fff;font:16px/1 FontAwesome;text-rendering:auto;text-shadow:0 1px 1px rgba(0,0,0,.2);-webkit-transition:background-color .4s;transition:background-color .4s;border-radius:0 4px 4px 0}.button:hover{background-color:rgba(0,150,136,.8)}mat-form-field::ng-deep .mat-form-field-flex{background-color:rgba(246,246,246,.04);padding:0}mat-form-field::ng-deep .mat-form-field-infix{padding:.15em 0 .3em}::-webkit-scrollbar-track{-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.3);border-radius:10px}::-webkit-scrollbar-thumb{border-radius:10px;-webkit-box-shadow:inset 0 0 6px rgba(0,0,0,.5)}#multichips .mat-chip-list-wrapper{display:block!important;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:0!important;width:100%;height:100px;overflow-y:scroll;background:#fff;border:1px solid #d7d7d7}#multichips .mat-chip-list-wrapper::-webkit-scrollbar{background:#54544136!important;width:10px}#multichips .mat-chip.mat-standard-chip{border:1px solid #d7d7d7;background-color:#fff;color:rgba(0,0,0,.87)}#multichips .mat-chip-list-wrapper:hover::-webkit-scrollbar{background:#ffffe0}.mat-chip-list-wrapper{display:-webkit-box;display:flex;-webkit-box-orient:horizontal;-webkit-box-direction:normal;flex-direction:row;flex-wrap:wrap;-webkit-box-align:center;align-items:center;margin:-4px -10px -10px!important}.matremove:hover{color:rgba(0,0,0,.87)!important}.matremove{color:#ffff!important}.mat-chip{font-size:12px!important;font-weight:400!important}.cdk-overlay-pane-grid{position:fixed;pointer-events:auto;box-sizing:border-box;z-index:1000;display:-webkit-box;display:flex;width:850px;max-height:100%}.search__container{padding-top:64px}.search__input{width:10%;padding:12px 24px;-webkit-transition:250ms ease-in-out;transition:transform 250ms ease-in-out;transition:250ms ease-in-out,_ 250ms ease-in-out;font-size:14px;line-height:18px;color:#575756;background-color:transparent;background-image:url(\"data:image/svg+xml;charset=utf8,%3Csvg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'%3E%3Cpath d='M15.5 14h-.79l-.28-.27C15.41 12.59 16 11.11 16 9.5 16 5.91 13.09 3 9.5 3S3 5.91 3 9.5 5.91 16 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z'/%3E%3Cpath d='M0 0h24v24H0z' fill='none'/%3E%3C/svg%3E\");background-repeat:no-repeat;background-size:18px 18px;background-position:95% center;border:1px solid transparent;border-bottom:1px solid #575756;border-radius:0;-webkit-backface-visibility:hidden;backface-visibility:hidden;-webkit-transform-style:preserve-3d;transform-style:preserve-3d}.search__input:focus,.search__input:hover{width:90%;padding:12px 10px;border-radius:50px;border:1px solid #575756;border-bottom:1px solid #575756;background-position:100% center}dxc-claims-baselookup .mat-form-field-appearance-legacy .mat-form-field-wrapper{padding-bottom:1.05em!important}dxc-claims-baselookup .mat-form-field-type-mat-chip-list .mat-form-field-wrapper .mat-form-field-flex .mat-form-field-infix{border-top:.2rem;padding:0!important}.mat-form-field-appearance-legacy .mat-form-field-infix{padding:0}.mat-select-arrow{width:0;height:0;border-left:7px solid transparent!important;border-right:7px solid transparent!important;border-top:7px solid!important;margin:0 4px}.disabled{cursor:not-allowed;pointer-events:none}.disabled .mat-form-field-suffix{opacity:.3}.disabled .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.disabled ::ng-deep .mat-form-field-label-wrapper label mat-label,.disabled ::ng-deep .mat-hint,.disabled ::ng-deep input{color:var(--darkGrey,#666)}.disabled ::ng-deep .mat-form-field-ripple,.disabled ::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}.dialog{position:fixed;z-index:3300;right:0;bottom:0;top:54px!important;left:0}.outermodalpadding{padding:15px}.base-lookup-grid_height .ag-height{height:calc(100vh - 370px)!important}.base-lookup-dialog{padding:10px 7px 3px;position:inherit}.base-lookup-dialog .modal-header,.baselookup-modal-body{padding:0!important}.lookup-mode-container{display:-webkit-box;display:flex;border:1px solid #d7d7d7;border-top-right-radius:25px;border-bottom-right-radius:25px}.multi-arrow{width:9%;right:22px;float:right;position:absolute;bottom:9%}dxc-claims-baselookup[ng-reflect-lookup-type=\"1\"] .mat-form-field-type-mat-chip-list .mat-form-field-wrapper{padding-bottom:0!important}dxc-claims-baselookup[ng-reflect-lookup-type=\"1\"] .mat-form-field-type-mat-chip-list .mat-form-field-wrapper .mat-form-field-underline{display:none}.addcolumn-icon{margin-top:6px;font-weight:900}"]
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
        removeiconarialabel: [{ type: Input, args: ['removeiconarialabel',] }],
        addrequired: [{ type: Input, args: ['addrequired',] }],
        autosearchrequired: [{ type: Input, args: ['autosearchrequired',] }],
        key: [{ type: Input, args: ['key',] }],
        required: [{ type: Input, args: ['required',] }],
        codeRequest: [{ type: Input, args: ['sourcerequest',] }],
        resourceRequest: [{ type: Input, args: ['resourcerequest',] }],
        codeGridStateReq: [{ type: Input }],
        defaulttoolbar: [{ type: Input, args: ['defaulttoolbar',] }],
        customtoolbar: [{ type: Input, args: ['customtoolbar',] }],
        customPanel: [{ type: Input, args: ['custompanel',] }],
        overrideModal: [{ type: Input, args: ['overridemodal',] }],
        allowServerFilter: [{ type: Input, args: ['allowServerFilter',] }],
        disabled: [{ type: Input }],
        displayFn: [{ type: Input, args: ['displayfn',] }],
        resultFormatfn: [{ type: Input, args: ['resultformatfn',] }],
        node: [{ type: Input }],
        setSelectionResult: [{ type: Input, args: ['setSelectionResult',] }],
        lookupGridEvent: [{ type: Input, args: ['lookupGridEvent',] }],
        gridStateRequest: [{ type: Input, args: ['gridstaterequest',] }],
        enableQuickLookup: [{ type: Input, args: ['enablequicklookup',] }],
        quickLookupRequest: [{ type: Input, args: ['quicklookuprequest',] }],
        typeAheadLength: [{ type: Input, args: ['typeaheadlength',] }],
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
    BaselookupComponent.prototype.removeiconarialabel;
    /** @type {?} */
    BaselookupComponent.prototype.addrequired;
    /** @type {?} */
    BaselookupComponent.prototype.autosearchrequired;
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
    BaselookupComponent.prototype.allowServerFilter;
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
    BaselookupComponent.prototype.typeAheadLength;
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
    BaselookupComponent.prototype.addColumn;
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
    BaselookupComponent.prototype.clearLookup;
    /** @type {?} */
    BaselookupComponent.prototype.rowSelection;
    /** @type {?} */
    BaselookupComponent.prototype.calcGridWidth;
    /**
     * @type {?}
     * @private
     */
    BaselookupComponent.prototype.filterFn;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFzZWxvb2t1cC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2xvb2t1cC9iYXNlbG9va3VwL2Jhc2Vsb29rdXAuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQ0EsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sd0RBQXdELENBQUM7QUFDbkcsT0FBTyxFQUNMLFNBQVMsRUFBRSxVQUFVLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQ3ZELFlBQVksRUFBaUIsaUJBQWlCLEVBQUUsWUFBWSxFQUFFLFdBQVcsRUFDMUUsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBRSxLQUFLLEVBQUUsS0FBSyxFQUFLLE1BQU0sdUJBQXVCLENBQUM7QUFDeEQsT0FBTyxFQUFnQyxlQUFlLEVBQUUsc0JBQXNCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUV2SCxPQUFPLEVBQUUsVUFBVSxFQUFFLEVBQUUsRUFBYyxNQUFNLE1BQU0sQ0FBQztBQUNsRCxPQUFPLEVBQUUsR0FBRyxFQUFhLFlBQVksRUFBRSxvQkFBb0IsRUFBRSxTQUFTLEVBQXNCLFFBQVEsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdILE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUN4RSxPQUFPLEVBQUUsU0FBUyxFQUFFLGdCQUFnQixFQUFrQixNQUFNLGlDQUFpQyxDQUFDO0FBRTlGLE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQzVFLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSw4QkFBOEIsQ0FBQztBQUN0RCxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0scUNBQXFDLENBQUM7QUFDbEUsT0FBTyxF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Qzs7SUFDOUMseUNBQStCOztJQUMvQiw4Q0FBaUM7O0lBQ2pDLCtDQUErQjs7SUFDL0IsK0NBQXdCOztJQUN4Qix3Q0FBZ0I7O0lBQ2hCLDJDQUFrQjs7SUFDbEIsOENBQXdCOztJQUN4QixxREFBMEM7O0lBQzFDLDZDQUEwQjs7SUFDMUIsd0NBQXNCOztJQUN0Qix5Q0FBdUI7O0lBQ3ZCLHVDQUFnQjs7SUFNaEIsMENBQzhCOztJQXNEOUIsZ0RBUUM7O0lBRUQsMkNBY0M7O0lBRUQsbUNBT0M7O0lBRUQsd0NBU0M7O0lBRUQsNENBSUM7O0lBRUQsd0NBS0M7O0lBRUQsNkNBRUM7O0lBRUQsNkNBRUM7O0lBNERELDhDQUtDOztJQUVELG9EQUlDOztJQUVELDBDQVVDOztJQUVELDJDQVVDOztJQUVELDRDQVlDOzs7OztJQTJIRCx1Q0F3QkU7Ozs7O0lBNVhVLHFDQUF5Qzs7Ozs7SUFBRSw0Q0FBb0M7Ozs7O0lBQUUsaURBQWtDOzs7OztJQUFFLDBDQUFnQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEJ1dHRvbkNvbXBvbmVudCB9IGZyb20gJy4vLi4vLi4vYnV0dG9uL2J1dHRvbi5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHtcclxuICBDb21wb25lbnQsIEVsZW1lbnRSZWYsIFZpZXdDaGlsZCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlciwgQWZ0ZXJWaWV3SW5pdCwgVmlld0VuY2Fwc3VsYXRpb24sIENvbnRlbnRDaGlsZCwgVGVtcGxhdGVSZWYsIE9uRGVzdHJveSwgT25DaGFuZ2VzXHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDT01NQSwgRU5URVIsIFQgfSBmcm9tICdAYW5ndWxhci9jZGsva2V5Y29kZXMnO1xyXG5pbXBvcnQgeyBNYXRBdXRvY29tcGxldGVTZWxlY3RlZEV2ZW50LCBNYXRBdXRvY29tcGxldGUsIE1hdEF1dG9jb21wbGV0ZVRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9hdXRvY29tcGxldGUnO1xyXG5pbXBvcnQgeyBNYXRDaGlwSW5wdXRFdmVudCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL2NoaXBzJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSwgb2YsIG9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBzdGFydFdpdGgsIGRlYm91bmNlVGltZSwgZGlzdGluY3RVbnRpbENoYW5nZWQsIHN3aXRjaE1hcCwgZmlsdGVyLCBjYXRjaEVycm9yLCBmaW5hbGl6ZSB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgTG9va3VwU2VydmljZSB9IGZyb20gJy4uLy4uLy4uL3NlcnZpY2VzL2xvb2t1cC9sb29rdXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEV2ZW50VHlwZSwgUm93U2VsZWN0aW9uVHlwZSwgSUV2ZW50UmVzcG9uc2UgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvZ3JpZC9ncmlkLm1vZGVsJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVNZXRob2QgfSBmcm9tICcuLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgRUxvb2t1cFR5cGUsIE1vZGUsIEdyaWRNb2RlIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLi8uLi8uLi9oZWxwZXJzL2dyaWQvaGVscGVyJztcclxuaW1wb3J0IHsgR3JpZFNlcnZpY2UgfSBmcm9tICcuLi8uLi8uLi9zZXJ2aWNlcy9ncmlkL2dyaWQuc2VydmljZSc7XHJcbmltcG9ydCB7IEVBY3Rpb24gYXMgQWN0aW9uLCBFQWN0aW9uIH0gZnJvbSAnLi4vLi4vLi4vbW9kZWxzL3N0YXJ0dXAvY29uZmlndXJhdGlvbi5tb2RlbCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEdyaWRDb21wb25lbnQgfSBmcm9tICcuLi8uLi9ncmlkL2dyaWQuY29tcG9uZW50JztcclxuaW1wb3J0IHsgQWN0aW9uIGFzIEdyaWRBY3Rpb24gfSBmcm9tICcuLi8uLi9ncmlkL2dyaWRhY3Rpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWJhc2Vsb29rdXAnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9iYXNlbG9va3VwLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9iYXNlbG9va3VwLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgZW5jYXBzdWxhdGlvbjogVmlld0VuY2Fwc3VsYXRpb24uTm9uZVxyXG59KVxyXG5leHBvcnQgY2xhc3MgQmFzZWxvb2t1cENvbXBvbmVudDxUPiBpbXBsZW1lbnRzIE9uSW5pdCwgT25DaGFuZ2VzLCBPbkRlc3Ryb3ksIEFmdGVyVmlld0luaXQge1xyXG4gIEBWaWV3Q2hpbGQoJ3NlYXJjaElucHV0JywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaElucHV0OiBFbGVtZW50UmVmPEhUTUxJbnB1dEVsZW1lbnQ+O1xyXG4gIEBWaWV3Q2hpbGQoJ3NlYXJjaElucHV0JywgeyByZWFkOiBNYXRBdXRvY29tcGxldGVUcmlnZ2VyLCBzdGF0aWM6IGZhbHNlIH0pIHNlYXJjaElucHV0QXV0b1RyaWdnZXI7XHJcbiAgQFZpZXdDaGlsZCgnaW5wdXQnLCB7IHN0YXRpYzogZmFsc2UgfSkgc2VhcmNoSW5wdXQyOiBNYXRBdXRvY29tcGxldGVUcmlnZ2VyO1xyXG4gIEBWaWV3Q2hpbGQoJ2F1dG8nLCB7IHN0YXRpYzogZmFsc2UgfSkgbWF0QXV0b2NvbXBsZXRlOiBNYXRBdXRvY29tcGxldGU7XHJcbiAgQFZpZXdDaGlsZCgnbG9va3VwZm9ybWZpZWxkJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGxvb2t1cGZvcm1maWVsZDogRWxlbWVudFJlZjtcclxuICBAVmlld0NoaWxkKCdncmlkVGVtcGxhdGUxJywgeyByZWFkOiBFbGVtZW50UmVmLCBzdGF0aWM6IGZhbHNlIH0pIGdyaWRUZW1wbGF0ZTE6IEVsZW1lbnRSZWY7XHJcbiAgLy9AVmlld0NoaWxkKCdsb29rdXBHcmlkJywgeyBzdGF0aWM6IGZhbHNlIH0pIGxvb2t1cEdyaWQ6IEdyaWRDb21wb25lbnQ7XHJcblxyXG4gIEBJbnB1dCgnaWQnKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnbG9va3VwdHlwZScpIGxvb2t1cFR5cGU6IEVMb29rdXBUeXBlID0gRUxvb2t1cFR5cGUuU0lOR0xFO1xyXG4gIEBJbnB1dCgnbW9kZScpIG1vZGU6IE1vZGUgPSBNb2RlLlNFTEVDVDtcclxuICBASW5wdXQoJ2dyaWRtb2RlJykgZ3JpZE1vZGU6IEdyaWRNb2RlID0gR3JpZE1vZGUuTU9EQWw7XHJcbiAgQElucHV0KCdsYWJlbCcpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCdyZW1vdmVpY29uYXJpYWxhYmVsJykgcmVtb3ZlaWNvbmFyaWFsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgnYWRkcmVxdWlyZWQnKSBhZGRyZXF1aXJlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnYXV0b3NlYXJjaHJlcXVpcmVkJykgYXV0b3NlYXJjaHJlcXVpcmVkOiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoJ2tleScpIGtleTogc3RyaW5nO1xyXG4gIEBJbnB1dCgncmVxdWlyZWQnKSByZXF1aXJlZDogYm9vbGVhbjtcclxuICBASW5wdXQoJ3NvdXJjZXJlcXVlc3QnKSBjb2RlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCdyZXNvdXJjZXJlcXVlc3QnKSByZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNvZGVHcmlkU3RhdGVSZXE6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZGVmYXVsdHRvb2xiYXInKSBkZWZhdWx0dG9vbGJhcjogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCdjdXN0b210b29sYmFyJykgY3VzdG9tdG9vbGJhcjogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnY3VzdG9tcGFuZWwnKSBjdXN0b21QYW5lbCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgnb3ZlcnJpZGVtb2RhbCcpIG92ZXJyaWRlTW9kYWwgPSBmYWxzZTtcclxuICBASW5wdXQoJ2FsbG93U2VydmVyRmlsdGVyJykgYWxsb3dTZXJ2ZXJGaWx0ZXI6IHRydWU7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoJ2Rpc3BsYXlmbicpIGRpc3BsYXlGbjogKGlucHV0OiBhbnkpID0+ICcnO1xyXG4gIEBJbnB1dCgncmVzdWx0Zm9ybWF0Zm4nKSByZXN1bHRGb3JtYXRmbjogKGlucHV0OiBhbnkpID0+IFQ7XHJcbiAgQElucHV0KCkgbm9kZSA9ICcnO1xyXG4gIEBJbnB1dCgnc2V0U2VsZWN0aW9uUmVzdWx0Jykgc2V0U2VsZWN0aW9uUmVzdWx0OiAoaW5wdXQ6IGFueSwgcmVzdWx0OiBhbnkpID0+IFt7fV07XHJcbiAgQElucHV0KCdsb29rdXBHcmlkRXZlbnQnKSBsb29rdXBHcmlkRXZlbnQ6IChpbnB1dDogYW55KSA9PiBib29sZWFuO1xyXG4gIEBJbnB1dCgnZ3JpZHN0YXRlcmVxdWVzdCcpIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgnZW5hYmxlcXVpY2tsb29rdXAnKSBlbmFibGVRdWlja0xvb2t1cDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCdxdWlja2xvb2t1cHJlcXVlc3QnKSBxdWlja0xvb2t1cFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgndHlwZWFoZWFkbGVuZ3RoJykgdHlwZUFoZWFkTGVuZ3RoID0gMDtcclxuXHJcblxyXG4gIEBPdXRwdXQoKVxyXG4gIHJlc3VsdENoYW5nZTogRXZlbnRFbWl0dGVyPFQgfCBBcnJheTxUPj4gPSBuZXcgRXZlbnRFbWl0dGVyPFQgfCBBcnJheTxUPj4oKTtcclxuXHJcbiAgQE91dHB1dCgpIGxvb2t1cEV2ZW50OiBFdmVudEVtaXR0ZXI8RUFjdGlvbj4gPSBuZXcgRXZlbnRFbWl0dGVyPEVBY3Rpb24+KCk7XHJcblxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCByZXN1bHQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5yZXN1bHRWYWx1ZTtcclxuICB9XHJcblxyXG4gIHNldCByZXN1bHQodmFsKSB7XHJcbiAgICB0aGlzLnNldFJlc3VsdCh2YWwpO1xyXG4gICAgdGhpcy5yZXN1bHRDaGFuZ2UuZW1pdCh0aGlzLnJlc3VsdFZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICByZXN1bHRWYWx1ZTtcclxuICBASW5wdXQoKSBpc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG5cclxuICBAT3V0cHV0KCkgaXNQYW5lbE9wZW5DaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPGJvb2xlYW4+KCk7XHJcbiAgZ2xvYmFsUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgdmlzaWJsZSA9IHRydWU7XHJcbiAgc2VsZWN0YWJsZSA9IHRydWU7XHJcbiAgcmVtb3ZhYmxlID0gdHJ1ZTtcclxuICBzZXBhcmF0b3JLZXlzQ29kZXM6IG51bWJlcltdID0gW0VOVEVSLCBDT01NQV07XHJcbiAgbG9va3VwQ3RybCA9IG5ldyBGb3JtQ29udHJvbCgpO1xyXG4gIGZpbHRlcmVkT3B0aW9uczogT2JzZXJ2YWJsZTxUW10+O1xyXG4gIGxvb2t1cFR5cGVWYWx1ZXMgPSBFTG9va3VwVHlwZTtcclxuICBsb29rdXBNb2RlVmFsdWVzID0gTW9kZTtcclxuICBjaGlwd2lkdGggPSAzMzI7XHJcbiAgZGlzcGxheVZhbHVlID0gJyc7XHJcbiAgaGlkZVRlbXBsYXRlQm94ID0gZmFsc2U7XHJcbiAgUm93U2VsZWN0aW9uVHlwZVZhbHVlcyA9IFJvd1NlbGVjdGlvblR5cGU7XHJcbiAgZ3JpZE1vZGVWYWx1ZXMgPSBHcmlkTW9kZTtcclxuICBjYWxjUmlnaHQgPSB1bmRlZmluZWQ7XHJcbiAgY2FsY0JvdHRvbSA9IHVuZGVmaW5lZDtcclxuICBzaG93R3JpZCA9IHRydWU7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLCBwcml2YXRlIGxvb2t1cFNlcnZpY2U6IExvb2t1cFNlcnZpY2UsIHByaXZhdGUgY29tbW9uU2VydmljZUV2ZW50OiBIZWxwZXIsIHByaXZhdGUgZ3JpZFNlcnZpY2U6IEdyaWRTZXJ2aWNlKSB7XHJcbiAgICBjb25zb2xlLmxvZygndGhpcy50eXBlJywgdGhpcy5sb29rdXBUeXBlKTtcclxuICB9XHJcblxyXG4gIEBDb250ZW50Q2hpbGQoVGVtcGxhdGVSZWYsIHsgc3RhdGljOiB0cnVlIH0pXHJcbiAgdGVtcGxhdGVSZWY6IFRlbXBsYXRlUmVmPGFueT47XHJcblxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gdGhpcy5sb29rdXBUeXBlVmFsdWVzLlNJTkdMRSkge1xyXG4gICAgICB0aGlzLnJlbW92YWJsZSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5jb25maWd1cmVGaWx0ZXJlZE9wdGlvbnMoKTtcclxuICAgIGlmICh0aGlzLmxvb2t1cEN0cmwgIT09IG51bGwpIHtcclxuICAgICAgaWYgKHRoaXMuZGlzYWJsZWQpIHtcclxuICAgICAgICB0aGlzLmxvb2t1cEN0cmwuZGlzYWJsZSgpO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMubG9va3VwQ3RybC5lbmFibGUoKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5PTkxPQUQpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoKSB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBDdHJsICE9PSBudWxsKSB7XHJcbiAgICAgIGlmICh0aGlzLmRpc2FibGVkKSB7XHJcbiAgICAgICAgdGhpcy5sb29rdXBDdHJsLmRpc2FibGUoKTtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLmxvb2t1cEN0cmwuZW5hYmxlKCk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIG5nT25EZXN0cm95KCkge1xyXG4gICAgdGhpcy5jb2RlUmVxdWVzdCA9IG51bGw7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5sb29rdXBUeXBlID09PSB0aGlzLmxvb2t1cFR5cGVWYWx1ZXMuU0lOR0xFKSB7XHJcbiAgICAgIHRoaXMuY2FsY1dpZHRoKCk7XHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyKSB7XHJcbiAgICAgIHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlci5wYW5lbENsb3NpbmdBY3Rpb25zLnN1YnNjcmliZShcclxuICAgICAgICAocmVzdWx0KSA9PiB7XHJcbiAgICAgICAgICBsZXQgc2VsZWN0ZWRPcHRpb24gPSB1bmRlZmluZWQ7XHJcbiAgICAgICAgICBpZiAodGhpcy5zZWFyY2hJbnB1dEF1dG9UcmlnZ2VyLmFjdGl2ZU9wdGlvbiAmJiB0aGlzLnNlYXJjaElucHV0QXV0b1RyaWdnZXIuYXV0b2NvbXBsZXRlKSB7XHJcbiAgICAgICAgICAgIHNlbGVjdGVkT3B0aW9uID0ge307XHJcbiAgICAgICAgICAgIHNlbGVjdGVkT3B0aW9uLm9wdGlvbiA9IHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlci5hY3RpdmVPcHRpb247XHJcbiAgICAgICAgICAgIHNlbGVjdGVkT3B0aW9uLnNvdXJjZSA9IHRoaXMuc2VhcmNoSW5wdXRBdXRvVHJpZ2dlci5hdXRvY29tcGxldGU7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoc2VsZWN0ZWRPcHRpb24pIHtcclxuICAgICAgICAgICAgdGhpcy5zZWxlY3RlZChzZWxlY3RlZE9wdGlvbik7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICApO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ3JpZEV2ZW50UmVzcG9uc2UgPSAoZXYpID0+IHtcclxuICAgIGlmICh0aGlzLmxvb2t1cEdyaWRFdmVudCkge1xyXG4gICAgICBpZiAodGhpcy5sb29rdXBHcmlkRXZlbnQoZXYpID09IHRydWUpIHtcclxuICAgICAgICB0aGlzLmdyaWRSZXNwb25zZShldik7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZ3JpZFJlc3BvbnNlKGV2KTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdyaWRSZXNwb25zZSA9IChldikgPT4ge1xyXG4gICAgdGhpcy5jYWxjV2lkdGgoKTtcclxuICAgIHN3aXRjaCAoZXYuZXZlbnR0eXBlKSB7XHJcbiAgICAgIGNhc2UgRXZlbnRUeXBlLkNMSUNLOlxyXG4gICAgICAgIC8vIHRoaXMuc2V0UmVzdWx0KGV2LmRhdGEpO1xyXG4gICAgICAgIHRoaXMucmVzdWx0ID0gZXYuZGF0YTtcclxuICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbih0aGlzLnJlc3VsdCk7XHJcbiAgICAgICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gICAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSAhdGhpcy5pc1BhbmVsT3BlbjtcclxuICAgICAgICBicmVhaztcclxuXHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvcGVuID0gKGV2ZW50KSA9PiB7XHJcbiAgICB0aGlzLmhpZGVUZW1wbGF0ZUJveCA9IGZhbHNlO1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuaXNQYW5lbE9wZW4gPSAhdGhpcy5pc1BhbmVsT3BlbjtcclxuICAgICAgdGhpcy5jYWxjR3JpZFdpZHRoKCk7XHJcbiAgICB9LCAwKTtcclxuICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uUEFORUxPUEVOKTtcclxuICB9XHJcblxyXG4gIGFkZENvbHVtbiA9IChldmVudCkgPT4ge1xyXG5cclxuICAgIGlmICghdGhpcy5yZXN1bHQuaW5jbHVkZXModGhpcy5sb29rdXBDdHJsLnZhbHVlKSAmJiB0aGlzLmxvb2t1cEN0cmwudmFsdWUgIT0gJycgJiYgdGhpcy5sb29rdXBDdHJsLnZhbHVlICE9IG51bGwpIHtcclxuICAgICAgdGhpcy5yZXN1bHQucHVzaCh0aGlzLmxvb2t1cEN0cmwudmFsdWUpO1xyXG5cclxuICAgIH1cclxuXHR0aGlzLmxvb2t1cEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgICAgICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG5cclxuICB9XHJcblxyXG4gIG9wZW5QYW5lbExpc3QgPSAoZXZlbnQpID0+IHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICB0aGlzLnNlYXJjaElucHV0Mi5vcGVuUGFuZWwoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbiAgY2FsY1dpZHRoID0gKCkgPT4ge1xyXG4gICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiByYWRpeFxyXG4gICAgaWYgKHRoaXMubG9va3VwZm9ybWZpZWxkICYmIHRoaXMubG9va3VwZm9ybWZpZWxkLm5hdGl2ZUVsZW1lbnQgJiYgdGhpcy5sb29rdXBmb3JtZmllbGQubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aCkge1xyXG4gICAgICB0aGlzLmNoaXB3aWR0aCA9ICh0aGlzLmxvb2t1cGZvcm1maWVsZC5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoIC0gNDIpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY2hpcG1vdXNlRW50ZXIgPSAoKSA9PiB7XHJcbiAgICB0aGlzLnJlbW92YWJsZSA9IHRydWU7XHJcbiAgfVxyXG5cclxuICBjaGlwbW91c2VMZWF2ZSA9ICgpID0+IHtcclxuICAgIHRoaXMucmVtb3ZhYmxlID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICBhZGQoZXZlbnQ6IE1hdENoaXBJbnB1dEV2ZW50KTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dCA9IGV2ZW50LmlucHV0O1xyXG4gICAgY29uc3QgdmFsdWUgPSBldmVudC52YWx1ZTtcclxuXHJcbiAgICBpZiAoKHZhbHVlIHx8ICcnKS50cmltKCkpIHtcclxuICAgICAgdGhpcy5yZXN1bHQucHVzaCh2YWx1ZS50cmltKCkpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChpbnB1dCkge1xyXG4gICAgICBpbnB1dC52YWx1ZSA9ICcnO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5BREQpO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlKGNvZGU6IGFueSk6IHZvaWQge1xyXG5cclxuICAgIHN3aXRjaCAodGhpcy5sb29rdXBUeXBlKSB7XHJcbiAgICAgIGNhc2UgdGhpcy5sb29rdXBUeXBlVmFsdWVzLk1VTFRJOlxyXG4gICAgICAgIGNvbnN0IGluZGV4ID0gdGhpcy5yZXN1bHQuaW5kZXhPZihjb2RlKTtcclxuICAgICAgICBpZiAoaW5kZXggPj0gMCkge1xyXG4gICAgICAgICAgdGhpcy5yZXN1bHQuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgdGhpcy5oaWRlVGVtcGxhdGVCb3ggPSBmYWxzZTtcclxuICAgICAgICB0aGlzLnJlc3VsdCA9IHt9O1xyXG4gICAgICAgIHRoaXMubG9va3VwQ3RybC5zZXRWYWx1ZShudWxsKTtcclxuICAgICAgICB0aGlzLmRpc3BsYXlWYWx1ZSA9ICcnO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEFjdGlvbi5SRU1PVkUpO1xyXG4gIH1cclxuXHJcbiAgc2VsZWN0ZWQoZXZlbnQ6IE1hdEF1dG9jb21wbGV0ZVNlbGVjdGVkRXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMuY2FsY1dpZHRoKCk7XHJcbiAgICBsZXQgc2VsZWN0ZWRPcHRpb246IEFycmF5PFQ+IHwgVCA9IFtdO1xyXG4gICAgdGhpcy5sb29rdXBUeXBlID09PSBFTG9va3VwVHlwZS5NVUxUSSA/IHNlbGVjdGVkT3B0aW9uLnB1c2goZXZlbnQub3B0aW9uLnZhbHVlKSA6IHNlbGVjdGVkT3B0aW9uID0gZXZlbnQub3B0aW9uLnZhbHVlO1xyXG4gICAgaWYgKHRoaXMucmVzdWx0Rm9ybWF0Zm4pIHtcclxuICAgICAgdGhpcy5yZXN1bHQgPSB0aGlzLnJlc3VsdEZvcm1hdGZuKHNlbGVjdGVkT3B0aW9uKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMucmVzdWx0ID0gKHNlbGVjdGVkT3B0aW9uIGFzIFQpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5zZWFyY2hJbnB1dC5uYXRpdmVFbGVtZW50LnZhbHVlID0gJyc7XHJcbiAgICAvLyB0aGlzLmxvb2t1cEN0cmwuc2V0VmFsdWUobnVsbCk7XHJcbiAgICB0aGlzLmhpZGVUZW1wbGF0ZUJveCA9IHRydWU7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLkFERCk7XHJcbiAgfVxyXG5cclxuICBwYW5lbE9wZW4oKTogdm9pZCB7XHJcbiAgICAvLy8vIHRoaXMuaXNQYW5lbE9wZW4gPSB0cnVlO1xyXG4gICAgdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgcGFuZWxDbG9zZSgpOiB2b2lkIHtcclxuICAgIC8vLy8gdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgbG9va3VwRGlzcGxheUZuID0gKGl0ZW06IFQpID0+IHtcclxuICAgIGlmICh0aGlzLmRpc3BsYXlGbikge1xyXG4gICAgICB0aGlzLmRpc3BsYXlWYWx1ZSA9IHRoaXMuZGlzcGxheUZuKGl0ZW0pO1xyXG4gICAgICByZXR1cm4gdGhpcy5kaXNwbGF5VmFsdWU7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICByZXN1bHRMb29rdXBEaXNwbGF5Rm4gPSAoaXRlbTogVCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuZGlzcGxheUZuKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLmRpc3BsYXlGbihpdGVtKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNsZWFyTG9va3VwID0gKCkgPT4ge1xyXG4gICAgc3dpdGNoICh0aGlzLmxvb2t1cFR5cGUpIHtcclxuICAgICAgY2FzZSBFTG9va3VwVHlwZS5TSU5HTEU6XHJcbiAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IHt9IGFzIFQ7XHJcbiAgICAgICAgYnJlYWs7XHJcbiAgICAgIGNhc2UgRUxvb2t1cFR5cGUuTVVMVEk6XHJcbiAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZSA9IFtdO1xyXG4gICAgICAgIGJyZWFrO1xyXG4gICAgfVxyXG4gICAgdGhpcy5sb29rdXBFdmVudC5lbWl0KEVBY3Rpb24uQ0xFQVIpO1xyXG4gIH1cclxuXHJcbiAgcm93U2VsZWN0aW9uID0gKCkgPT4ge1xyXG4gICAgY29uc3Qgc2VsZWN0ZWRSb3dzID0gdGhpcy5jb21tb25TZXJ2aWNlRXZlbnQuZ3JpZFNlbGVjdGVkUm93cy50b0pTKCk7XHJcbiAgICBpZiAoc2VsZWN0ZWRSb3dzID09IG51bGwgfHwgc2VsZWN0ZWRSb3dzLmxlbmd0aCA8PSAwKSB7XHJcbiAgICAgIHRoaXMubG9va3VwRXZlbnQuZW1pdChBY3Rpb24uTk9TRUxFQ1RFRFJPVyk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnJlc3VsdCA9IHNlbGVjdGVkUm93cztcclxuICAgICAgdGhpcy5pc1BhbmVsT3BlbiA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLkFERCk7XHJcbiAgICAgIHRoaXMuY29tbW9uU2VydmljZUV2ZW50LmNsZWFyR3JpZFNlbGVjdGVkUm93KCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjR3JpZFdpZHRoID0gKCkgPT4ge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIGlmICh0aGlzLmdyaWRUZW1wbGF0ZTEgJiYgdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQgJiYgdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0TGVmdCkge1xyXG4gICAgICAgIHRoaXMuY2FsY1JpZ2h0ID0gKHdpbmRvdy5pbm5lcldpZHRoIC0gdGhpcy5ncmlkVGVtcGxhdGUxLm5hdGl2ZUVsZW1lbnQub2Zmc2V0TGVmdCkgPCA4NTAgP1xyXG4gICAgICAgICAgMCA6IHRoaXMuZ3JpZFRlbXBsYXRlMS5uYXRpdmVFbGVtZW50Lm9mZnNldExlZnQ7XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHRoaXMuZ3JpZFRlbXBsYXRlMSAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudCAmJiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRUb3ApIHtcclxuICAgICAgICB0aGlzLmNhbGNCb3R0b20gPSAod2luZG93LmlubmVySGVpZ2h0KSAtICh0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRUb3ApIDwgMjUwID9cclxuICAgICAgICAgICcxNTBweCcgOiB0aGlzLmdyaWRUZW1wbGF0ZTEubmF0aXZlRWxlbWVudC5vZmZzZXRUb3AgKyAncHgnO1xyXG4gICAgICB9XHJcblxyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIF9jbGVhckZpbHRlcigpOiBPYnNlcnZhYmxlPFRbXT4ge1xyXG4gICAgbGV0IGxpc3Q6IGFueSA9IFtdO1xyXG4gICAgcmV0dXJuIGxpc3QuZmlsdGVyKG9wdGlvbiA9PiB7XHJcbiAgICAgIHJldHVybiB0aGlzLmRpc3BsYXlGbihvcHRpb24pO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIF9maWx0ZXIodmFsOiBzdHJpbmcpOiBPYnNlcnZhYmxlPFRbXT4ge1xyXG5cclxuICAgIC8vIEFkZCBRdWVyeXN0cmluZyBwYXJtcyBmb3IgQXV0by1jb21wbGV0ZVxyXG4gICAgaWYgKCF0aGlzLmVuYWJsZVF1aWNrTG9va3VwKSB7XHJcbiAgICAgIHJldHVybiBvZih1bmRlZmluZWQpXHJcbiAgICAgICAgLnBpcGUoZmluYWxpemUoKCkgPT4geyB9KSk7XHJcbiAgICB9XHJcblxyXG4gICAgbGV0IHJlcXVlc3Q7XHJcbiAgICB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoRUFjdGlvbi5BVVRPQ09NUExFVEVJTklUKTtcclxuICAgIGlmICh0aGlzLnF1aWNrTG9va3VwUmVxdWVzdCkge1xyXG4gICAgICByZXF1ZXN0ID0gT2JqZWN0LmFzc2lnbih7fSwgdGhpcy5xdWlja0xvb2t1cFJlcXVlc3QpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmVxdWVzdCA9IE9iamVjdC5hc3NpZ24oe30sIHRoaXMuY29kZVJlcXVlc3QpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh2YWwpIHtcclxuICAgICAgcmVxdWVzdC5wYXJhbXMgPSAoIXJlcXVlc3QucGFyYW1zKSA/IG5ldyBIdHRwUGFyYW1zKCkuc2V0KFwibG9va3Vwc3RyaW5nXCIsIHZhbCkgOiByZXF1ZXN0LnBhcmFtcy5hcHBlbmQoXCJsb29rdXBzdHJpbmdcIiwgdmFsKTtcclxuICAgIH1cclxuXHJcbiAgICByZXR1cm4gdGhpcy5sb29rdXBTZXJ2aWNlLmdldERhdGEocmVxdWVzdClcclxuICAgICAgLnBpcGUoXHJcbiAgICAgICAgbWFwKHJlc3BvbnNlID0+IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLm5vZGVdLmZpbHRlcihvcHRpb24gPT4ge1xyXG4gICAgICAgICAgcmV0dXJuIHRoaXMuZGlzcGxheUZuKG9wdGlvbik7XHJcbiAgICAgICAgfSkpXHJcbiAgICAgICk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHNldFJlc3VsdCh2YWwpIHtcclxuICAgIGlmICh0aGlzLmxvb2t1cFR5cGUgPT09IEVMb29rdXBUeXBlLk1VTFRJKSB7XHJcbiAgICAgIGlmICghdGhpcy5yZXN1bHRWYWx1ZSkge1xyXG4gICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSBbXTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuc2V0U2VsZWN0aW9uUmVzdWx0KSB7XHJcbiAgICAgIGxldCB1cGRhdGVkRWxlbWVudDogQXJyYXk8YW55PiB8IHt9ID0gdGhpcy5zZXRTZWxlY3Rpb25SZXN1bHQodmFsLCB0aGlzLnJlc3VsdFZhbHVlKTtcclxuICAgICAgaWYgKHRoaXMubG9va3VwVHlwZSA9PT0gRUxvb2t1cFR5cGUuTVVMVEkpIHtcclxuICAgICAgICBpZiAodXBkYXRlZEVsZW1lbnQgIT0gbnVsbCAmJiBBcnJheS5pc0FycmF5KHVwZGF0ZWRFbGVtZW50KSkge1xyXG4gICAgICAgICAgdXBkYXRlZEVsZW1lbnQuZm9yRWFjaChlbGVtZW50ID0+IHtcclxuICAgICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZS5wdXNoKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICB0aGlzLmxvb2t1cERpc3BsYXlGbihlbGVtZW50KTtcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdXBkYXRlZEVsZW1lbnQ7XHJcbiAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odGhpcy5yZXN1bHRWYWx1ZSk7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICBzd2l0Y2ggKHRoaXMubG9va3VwVHlwZSkge1xyXG4gICAgICAgIGNhc2UgRUxvb2t1cFR5cGUuTVVMVEk6XHJcbiAgICAgICAgICBpZiAodmFsICYmIHZhbC5jb25zdHJ1Y3RvciA9PT0gQXJyYXkpIHtcclxuICAgICAgICAgICAgdmFsLmZvckVhY2goZWxlbWVudCA9PiB7XHJcblxyXG4gICAgICAgICAgICAgIGlmICh0aGlzLmFkZHJlcXVpcmVkICE9IHVuZGVmaW5lZCAmJiAhdGhpcy5hZGRyZXF1aXJlZCkge1xyXG5cclxuICAgICAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4gKHguaWQgPT09IGVsZW1lbnQuaWQpKTtcclxuICAgICAgICAgICAgICAgIGlmICghZmlsdGVyZWRWYWx1ZSB8fCBmaWx0ZXJlZFZhbHVlLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2goZWxlbWVudCk7XHJcbiAgICAgICAgICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKGVsZW1lbnQpO1xyXG4gICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICAgICAgICBpZiAodmFsLm5hbWUgIT0gJycgJiYgdmFsLm5hbWUgIT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgICAgICAgICAgICAgIGlmICghdGhpcy5yZXN1bHRWYWx1ZS5pbmNsdWRlcyh2YWwubmFtZSkpIHtcclxuICAgICAgICAgICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2godmFsLm5hbWUpO1xyXG5cclxuICAgICAgICAgICAgICAgICAgfVxyXG5cclxuXHJcbiAgICAgICAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIH0pO1xyXG5cdCAgICBpZiAodmFsLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAgICAgICAgIHRoaXMucmVzdWx0VmFsdWUgPSBbXTtcclxuICAgICAgICAgICAgfVxyXG5cclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGlmICh0aGlzLmFkZHJlcXVpcmVkICE9IHVuZGVmaW5lZCAmJiAhdGhpcy5hZGRyZXF1aXJlZCkge1xyXG4gICAgICAgICAgICAgIGNvbnN0IGZpbHRlcmVkVmFsdWUgPSB0aGlzLnJlc3VsdFZhbHVlLmZpbHRlcigoeCkgPT4geC5pZCA9PT0gdmFsLmlkKTtcclxuICAgICAgICAgICAgICBpZiAoKCFmaWx0ZXJlZFZhbHVlKSB8fCAoZmlsdGVyZWRWYWx1ZSAmJiBmaWx0ZXJlZFZhbHVlLmxlbmd0aCA8PSAwKSkge1xyXG5cdFx0XHRcdCAgXHJcblx0ICAgICAgIGlmICh2YWwuaWQgIT0gdW5kZWZpbmVkICYmIHZhbC5pZCA+IDApIFxyXG5cdCAgICAgICB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlLnB1c2godmFsKTtcclxuICAgICAgICAgICAgICAgIHRoaXMubG9va3VwRGlzcGxheUZuKHZhbCk7XHJcblx0ICAgICAgIH1cclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgICAgIGlmICh2YWwubmFtZSAhPSAnJyAmJiB2YWwubmFtZSAhPSB1bmRlZmluZWQpIHtcclxuICAgICAgICAgICAgICAgIGlmICghdGhpcy5yZXN1bHRWYWx1ZS5pbmNsdWRlcyh2YWwubmFtZSkpIHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5yZXN1bHRWYWx1ZS5wdXNoKHZhbC5uYW1lKTtcclxuXHJcbiAgICAgICAgICAgICAgICB9XHJcblxyXG5cclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgICB0aGlzLnJlc3VsdFZhbHVlID0gdmFsO1xyXG4gICAgICAgICAgdGhpcy5sb29rdXBDdHJsLnNldFZhbHVlKG51bGwpO1xyXG4gICAgICAgICAgdGhpcy5sb29rdXBEaXNwbGF5Rm4odmFsKTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGZpbHRlckZuID0gdGhpcy5sb29rdXBDdHJsLnZhbHVlQ2hhbmdlcy5waXBlKFxyXG4gICAgZGVib3VuY2VUaW1lKDQwMCksXHJcbiAgICBkaXN0aW5jdFVudGlsQ2hhbmdlZCgpLFxyXG4gICAgc3dpdGNoTWFwKCh2YWx1ZSkgPT4ge1xyXG4gICAgICBpZiAodmFsdWUgIT09IG51bGwgJiYgdmFsdWUgIT09ICcnKSB7XHJcbiAgICAgICAgaWYgKHZhbHVlLmxlbmd0aCA+PSB0aGlzLnR5cGVBaGVhZExlbmd0aCkge1xyXG4gICAgICAgICAgcmV0dXJuIHRoaXMuX2ZpbHRlcih2YWx1ZSk7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuXHJcbiAgICAgICAgICB0aGlzLmZpbHRlcmVkT3B0aW9ucyA9IG5ldyBPYnNlcnZhYmxlPFRbXT4oKTtcclxuICAgICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgICAgICB0aGlzLmZpbHRlcmVkT3B0aW9ucyA9IHRoaXMuZmlsdGVyRm47XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICAgIHJldHVybiBuZXcgT2JzZXJ2YWJsZTxUW10+KCk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMuZmlsdGVyZWRPcHRpb25zID0gbmV3IE9ic2VydmFibGU8VFtdPigpO1xyXG4gICAgICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5maWx0ZXJlZE9wdGlvbnMgPSB0aGlzLmZpbHRlckZuO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICAgIHJldHVybiBuZXcgT2JzZXJ2YWJsZTxUW10+KCk7XHJcbiAgICAgIH1cclxuICAgIH0pLFxyXG4gICAgZmluYWxpemUoKCkgPT4geyB0aGlzLmxvb2t1cEV2ZW50LmVtaXQoQWN0aW9uLk9OUkVBRFkpOyB9KVxyXG4gICk7XHJcblxyXG5cclxuICBwcml2YXRlIGNvbmZpZ3VyZUZpbHRlcmVkT3B0aW9ucygpIHtcclxuICAgIGlmICh0aGlzLm1vZGUgPT09IE1vZGUuU0VMRUNUKSB7XHJcbiAgICAgIHRoaXMuZmlsdGVyZWRPcHRpb25zID0gdGhpcy5fZmlsdGVyKCcnKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZmlsdGVyZWRPcHRpb25zID0gdGhpcy5maWx0ZXJGbjtcclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbiJdfQ==