/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { ConfirmationDialogService } from './../confirmation-dialog/confirmation-dialog.service';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { FormControl, FormBuilder, Validators, NG_VALUE_ACCESSOR } from '@angular/forms';
import { MessageService } from './../../services/toaster/message.service';
import { EFieldsType, EMethod, EAction } from './../../models/startup/configuration.model';
import { Component, Input, Output, EventEmitter, ViewChild, ElementRef, forwardRef } from '@angular/core';
import { MatPaginator, MatTableDataSource, MatDialog, MatSort } from '@angular/material';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { CrudTableService } from '../../services/crud-table/crud-table.service';
import { List } from 'immutable';
import { ServiceRequest, baseGridStatePath, baseResourcePath, baseUsersPath } from './../../service-resource.constant';
import { HttpParams } from '@angular/common/http';
import { ELookupType, Mode, GridMode } from './../../models/lookup/lookup';
import { CrudGridHelper } from './../../helpers/crud-grid/crud-grid-helper';
import { Helper } from './../../helpers/date/helper';
import { LocalStorageService } from 'angular-2-local-storage';
/** @type {?} */
var ResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
var GridStateRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
var UserGridRequest = {
    url: '',
    methodtype: EMethod.GET,
};
var AssureCrudTableComponent = /** @class */ (function () {
    function AssureCrudTableComponent(fb, dialog, helper, messageService, confirmationDialogService, config, crudHelper, elRef, dateHelper, _localStorageService) {
        var _this = this;
        this.fb = fb;
        this.dialog = dialog;
        this.helper = helper;
        this.messageService = messageService;
        this.confirmationDialogService = confirmationDialogService;
        this.config = config;
        this.crudHelper = crudHelper;
        this.elRef = elRef;
        this.dateHelper = dateHelper;
        this._localStorageService = _localStorageService;
        this.allowpagination = false;
        this.searchable = true;
        this.allowserverSideRequest = false;
        this.isAddRequired = false;
        this.isEditRequired = false;
        this.isDeleteRequired = false;
        this.uniqueIdentifier = '';
        //Child to Parent
        this.action = new EventEmitter();
        this.customColumnRenderer = new EventEmitter();
        this.formControlUpdater = new EventEmitter();
        this.stateChange = new EventEmitter();
        this.displayedColumns = null;
        this.editableFields = List();
        this.dateFields = [];
        this.paginationOptions = [];
        this.selectedRowIndex = -1;
        this.expandedElement = null;
        this.loaded = false;
        this.dataSource = new MatTableDataSource(null);
        this.fieldsType = EFieldsType;
        this.isUnSavedData = false;
        this.gridStateRequest = GridStateRequest;
        this.userGridStateRequest = GridStateRequest;
        this.resourceRequest = ResourceRequest;
        this.lookupResourceRequest = ResourceRequest;
        this.lookupMode = Mode;
        this.GridModeValues = GridMode;
        this.lookupType = ELookupType;
        this.distributionValue = { id: 0, desc: '', shortCode: '', table: '' };
        this.isEditForm = false;
        this.fieldOptions = List();
        this.userGridRequest = UserGridRequest;
        this.reload = (/**
         * @return {?}
         */
        function () {
            _this.bindOptions();
        });
        this.setDataSourceAttributes = (/**
         * @return {?}
         */
        function () {
            _this.dataSource.sort = _this.sort;
        });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { });
        this.addRow = (/**
         * @return {?}
         */
        function () {
            if (_this.isAddRequired) {
                _this.isEditForm = false;
                if (Object.keys(_this.claimsForm.controls).length) {
                    return;
                }
                /** @type {?} */
                var crudFormModel_1 = {};
                crudFormModel_1[_this.uniqueIdentifier] = "";
                _this.claimsForm = _this.fb.group({});
                _this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col && col.name.toLowerCase() !== 'action' && col.visible != false) {
                        if (col && col.name.toLowerCase() === _this.uniqueIdentifier.toLowerCase()) {
                            crudFormModel_1[col.valueProperty] = 0;
                            _this.claimsForm.addControl(col.name, new FormControl(0, (col.required && col.required == true) ? Validators.required : null));
                        }
                        else {
                            crudFormModel_1[col.name] = '';
                            if (col.fieldType == _this.fieldsType.dropdown) {
                                crudFormModel_1[((/** @type {?} */ (col))).viewValue] = '';
                                _this.claimsForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).options.length < 1 ? '' : ((/** @type {?} */ (col))).options[0].value, (col.required && col.required == true) ? Validators.required : null));
                                if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                                    /** @type {?} */
                                    var control_1 = (/** @type {?} */ (col));
                                    /** @type {?} */
                                    var formControlUpdater_1 = _this.formControlUpdater;
                                    _this.claimsForm.get(col.name).valueChanges.subscribe((/**
                                     * @param {?} data
                                     * @return {?}
                                     */
                                    function (data) {
                                        _this.onChangeRegister(_this.dataSource.data);
                                        formControlUpdater_1.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_1, form: _this.claimsForm });
                                    }));
                                }
                            }
                            else if (col.fieldType == _this.fieldsType.checkbox) {
                                _this.claimsForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).checked, (col.required && col.required == true) ? Validators.required : null));
                            }
                            else if (col.fieldType == _this.fieldsType.codeLookup || col.fieldType == _this.fieldsType.userLookup) {
                                crudFormModel_1[col.name] = {};
                                _this.claimsForm.addControl(col.name, new FormControl(crudFormModel_1[col.name], (col.required && col.required == true) ? Validators.required : null));
                                if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                                    /** @type {?} */
                                    var control_2 = (/** @type {?} */ (col));
                                    /** @type {?} */
                                    var formControlUpdater_2 = _this.formControlUpdater;
                                    _this.claimsForm.get(col.name).valueChanges.subscribe((/**
                                     * @param {?} data
                                     * @return {?}
                                     */
                                    function (data) {
                                        _this.onChangeRegister(_this.dataSource.data);
                                        formControlUpdater_2.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_2, form: _this.claimsForm });
                                    }));
                                }
                            }
                            else {
                                _this.claimsForm.addControl(col.name, new FormControl('', (col.required && col.required == true) ? Validators.required : null));
                            }
                        }
                    }
                }));
                _this.registerFormValueChange(_this.claimsForm);
                /** @type {?} */
                var data = _this.dataSource.data;
                data.unshift(crudFormModel_1);
                _this.expandedElement = crudFormModel_1;
                _this.dataSource.data = tslib_1.__spread(data);
                _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
                /** @type {?} */
                var dataToEmit = {
                    action: EAction.ONLOAD,
                    columns: _this.editableFields,
                    data: _this.dataSource.data,
                    error: { isError: false, msg: "" },
                    form: _this.claimsForm,
                    control: _this.editableFields.get(0)
                };
                _this.formControlUpdater.emit(dataToEmit);
            }
            _this.setFocus();
        });
        this.deleteRow = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            if (_this.deleteRequest) {
                /** @type {?} */
                var options = {
                    title: _this.config.configservice.Resource.deleteTitle,
                    message: _this.config.configservice.Resource.confirmDeleteMsg,
                    cancelText: _this.config.configservice.Resource.cancelButtonText,
                    confirmText: _this.config.configservice.Resource.confirmTitle
                };
                _this.confirmationDialogService.confirm(options);
                _this.confirmationDialogService.confirmed().subscribe((/**
                 * @param {?} confirmed
                 * @return {?}
                 */
                function (confirmed) {
                    if (confirmed) {
                        _this.helper.deleteData(_this.deleteRequest, _this.uniqueIdentifier, row).subscribe((/**
                         * @param {?} response
                         * @return {?}
                         */
                        function (response) {
                            if (response == true) {
                                _this.removeRowFromDataSource(row);
                                _this.data = tslib_1.__spread(_this.dataSource.data);
                                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                                _this.messageService.Success(_this.resource.deleteSuccess);
                                _this.setFocus('searchInput');
                            }
                            else {
                                _this.messageService.Error(response);
                            }
                        }));
                    }
                }));
            }
            else {
                _this.removeRowFromDataSource(row);
                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                _this.onChangeRegister(_this.dataSource.data);
                // After Delete Event Emitter
                _this.formControlUpdater.emit({ action: EAction.DELETE, columns: _this.editableFields, data: row });
                _this.setFocus('searchInput');
            }
        });
        this.removeRowFromDataSource = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            /** @type {?} */
            var index = _this.dataSource.data.indexOf(row);
            _this.dataSource.data.splice(index, 1);
            /** @type {?} */
            var data = _this.dataSource.data;
            _this.dataSource.data = tslib_1.__spread(data);
        });
        this.rowsave = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            if (_this.claimsForm.invalid) {
                Object.values(_this.claimsForm.controls).forEach((/**
                 * @param {?} control
                 * @return {?}
                 */
                function (control) {
                    if (control.errors && control.errors.required)
                        control.markAsTouched();
                }));
                return false;
            }
            // Befor Save Event Emitter
            /** @type {?} */
            var objDataToEmit;
            objDataToEmit = {
                action: EAction.BEFORESAVE,
                columns: _this.editableFields,
                data: _this.dataSource.data,
                error: { isError: false, msg: "" },
                form: _this.claimsForm,
                control: _this.editableFields.get(0)
            };
            _this.formControlUpdater.emit(objDataToEmit);
            if (!objDataToEmit.error.isError) {
                if (!_this.isEditForm) {
                    /** @type {?} */
                    var minUniqueIdentifier = Math.min.apply(null, _this.dataSource.data.map((/**
                     * @param {?} data
                     * @return {?}
                     */
                    function (data) { return data[_this.uniqueIdentifier]; })));
                    if (minUniqueIdentifier < 0) {
                        _this.expandedElement[_this.uniqueIdentifier] = minUniqueIdentifier - 1;
                    }
                    else {
                        _this.expandedElement[_this.uniqueIdentifier] = -1;
                    }
                }
                _this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col && col.name.toLowerCase() !== 'action' && col.name.toLowerCase() != _this.uniqueIdentifier.toLowerCase() && col.visible != false) {
                        /** @type {?} */
                        var row_1 = _this.claimsForm.getRawValue();
                        if (col.fieldType == EFieldsType.dropdown) {
                            /** @type {?} */
                            var dropdownFieldProp_1 = ((/** @type {?} */ (col)));
                            /** @type {?} */
                            var filteredRecord = ((/** @type {?} */ (dropdownFieldProp_1.options))).filter((/**
                             * @param {?} option
                             * @return {?}
                             */
                            function (option) { return option.value == row_1[dropdownFieldProp_1.name]; }));
                            _this.expandedElement[col.name] = row_1[col.name];
                            _this.expandedElement[dropdownFieldProp_1.viewValue] = filteredRecord.length > 0 ? filteredRecord[0].label : '';
                            _this.expandedElement[dropdownFieldProp_1.valueProperty] = row_1[dropdownFieldProp_1.valueProperty];
                        }
                        else if (col.fieldType == EFieldsType.codeLookup) {
                            _this.expandedElement[col.name] = row_1[col.name];
                            _this.expandedElement[col.label] = row_1[col.name].shortCode + " " + row_1[col.name].desc;
                        }
                        else if (col.fieldType == EFieldsType.userLookup) {
                            _this.expandedElement[col.name] = row_1[col.name];
                            _this.expandedElement[col.label] = row_1[col.name].name;
                            _this.expandedElement[col.valueProperty] = row_1[col.name].id;
                        }
                        else if (col.fieldType == EFieldsType.dxcDate) {
                            _this.expandedElement[col.name] = _this.dateHelper.convertDateToControlFormat(row_1[col.name], ((/** @type {?} */ (col))).format);
                        }
                        else {
                            _this.expandedElement[col.name] = row_1[col.name];
                        }
                    }
                }));
                _this.customColumnRenderer.emit(_this.expandedElement);
                /** @type {?} */
                var serverRequest = undefined;
                /** @type {?} */
                var data_1 = _this.dataSource.data;
                if (_this.selectedRowIndex > -1) {
                    serverRequest = _this.editRequest;
                    data_1[_this.selectedRowIndex] = _this.expandedElement;
                }
                else {
                    serverRequest = _this.createRequest;
                }
                if (serverRequest != null && _this.expandedElement) {
                    /** @type {?} */
                    var selectedRowIndex_1 = _this.selectedRowIndex;
                    _this.helper.saveData(serverRequest, _this.expandedElement).subscribe((/**
                     * @param {?} response
                     * @return {?}
                     */
                    function (response) {
                        if (response == true) {
                            _this.claimsForm.markAsPristine();
                            _this.claimsForm.markAsUntouched();
                            if (selectedRowIndex_1 > -1)
                                _this.dataSource.data = data_1;
                            else
                                _this.getData();
                            selectedRowIndex_1 = -1;
                            // After save Event Emitter
                            _this.formControlUpdater.emit({ action: EAction.ADD, columns: _this.editableFields, data: _this.expandedElement });
                            _this.setFocus('searchInput');
                        }
                        else {
                            _this.messageService.Error(response);
                        }
                    }), (/**
                     * @param {?} err
                     * @return {?}
                     */
                    function (err) {
                        /** @type {?} */
                        var dataDef = tslib_1.__spread(_this.dataSource.data);
                        dataDef.splice(0, 1);
                        _this.dataSource.data = tslib_1.__spread(dataDef);
                    }));
                }
                else {
                    _this.onChangeRegister(data_1);
                    _this.dataSource.data = data_1;
                    // After save Event Emitter
                    _this.formControlUpdater.emit({ action: EAction.ADD, columns: _this.editableFields, data: _this.expandedElement });
                    _this.setFocus('searchInput');
                    // For save and continue future implementation
                    //this.addRow();
                }
                // for Save
                _this.expandedElement = null;
                _this.claimsForm = _this.fb.group({});
            }
            else {
                _this.messageService.Error(objDataToEmit.error.msg);
                return false;
            }
            _this.isEditForm = false;
        });
        this.closeExpandRow = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            _this.expandedElement = null;
            _this.claimsForm = _this.fb.group({});
            if (!_this.isEditForm) {
                /** @type {?} */
                var dataDef = tslib_1.__spread(_this.dataSource.data);
                /** @type {?} */
                var rowId = row[_this.uniqueIdentifier];
                /** @type {?} */
                var index = -1;
                for (var i = 0; i < dataDef.length; i++) {
                    if (dataDef[i][_this.uniqueIdentifier] === rowId) {
                        index = i;
                        break;
                    }
                }
                dataDef.splice(index, 1);
                _this.dataSource.data = tslib_1.__spread(dataDef);
            }
            else {
                _this.isEditForm = false;
            }
            _this.tableHeight = _this.crudHelper.calculateFormHeight(false, _this.tableHeight);
        });
        this.expandRow = (/**
         * @param {?} index
         * @param {?} row
         * @return {?}
         */
        function (index, row) {
            if (Object.keys(_this.claimsForm.controls).length) {
                /** @type {?} */
                var dataDef = tslib_1.__spread(_this.dataSource.data);
                dataDef.splice(0, 1);
                _this.dataSource.data = tslib_1.__spread(dataDef);
            }
            _this.isEditForm = true;
            _this.selectedRowIndex = _this.dataSource.filteredData.indexOf(row);
            _this.expandedElement = _this.expandedElement === row ? null : row;
            _this.claimsForm = _this.fb.group({});
            if (!(_this.expandedElement === null)) {
                _this.claimsForm.addControl(_this.uniqueIdentifier, new FormControl(row[_this.uniqueIdentifier]));
                _this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    if (col && col.name.toLowerCase() !== 'action' && col.visible != false) {
                        if (col && col.name.toLowerCase() === _this.uniqueIdentifier.toLowerCase()) {
                            _this.expandedElement[col.valueProperty] = 0;
                            _this.claimsForm.addControl(col.name, new FormControl(_this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                        }
                        else {
                            if (col.fieldType == _this.fieldsType.codeLookup && !(_this.expandedElement[col.name] instanceof Object)) {
                                _this.expandedElement[col.name] = { id: parseInt(_this.expandedElement[col.name]), shortCode: "", desc: _this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                            }
                            else
                                _this.expandedElement[col.name] = _this.expandedElement[col.name];
                            if (col.fieldType == _this.fieldsType.dropdown) {
                                _this.expandedElement[((/** @type {?} */ (col))).viewValue] = _this.expandedElement[((/** @type {?} */ (col))).viewValue];
                            }
                            if (col.fieldType == _this.fieldsType.dxcDate) {
                                /** @type {?} */
                                var date = _this.dateHelper.convertDateToUserFormat(new Date(_this.expandedElement[col.name]));
                                _this.claimsForm.addControl(col.name, new FormControl(date, (col.required && col.required == true) ? Validators.required : null));
                            }
                            else {
                                _this.claimsForm.addControl(col.name, new FormControl(_this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                            }
                        }
                    }
                }));
                _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
            }
            _this.registerFormValueChange(_this.claimsForm);
            // Edit Event dispatcher
            /** @type {?} */
            var objDataToEmit = {
                action: EAction.EDIT,
                columns: _this.editableFields,
                data: _this.expandedElement,
                error: { isError: false, msg: "" },
                form: _this.claimsForm,
                control: _this.editableFields.get(0)
            };
            _this.formControlUpdater.emit(objDataToEmit);
            _this.setFocus();
        });
        this.bindOptions = (/**
         * @return {?}
         */
        function () {
            _this.displayedColumns = _this.columns;
            //this.editableFields = this.editableColumns;
            _this.editableFields = _this.fieldOptions.map((/**
             * @param {?} obj
             * @return {?}
             */
            function (obj) { return (tslib_1.__assign({}, obj)); }));
            _this.editableColumns = _this.fieldOptions.map((/**
             * @param {?} obj
             * @return {?}
             */
            function (obj) { return (tslib_1.__assign({}, obj)); }));
            _this.claimsForm = _this.fb.group({});
            if (_this.sourceRequest) {
                _this.getData();
            }
            else {
                _this.dataSource.data = tslib_1.__spread(_this.data);
                _this.paginationOptions = _this.pageSizeOptions; // page size options
                _this.dataSource.paginator = _this.paginator; // pagination
                _this.loaded = true;
                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                _this.onChangeRegister(_this.dataSource.data);
            }
            if (_this.displayedColumns.length === 0) {
                //// future Implementation
            }
            if (_this.editableFields.count() === 0) {
                //// future Implementation
            }
        });
        this.getData = (/**
         * @return {?}
         */
        function () {
            _this.helper.getData(_this.sourceRequest).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            function (response) {
                _this.dataSource.data = response._embedded[_this.dataNodeName];
                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
            }));
        });
        this.onBlur = (/**
         * @param {?} data
         * @return {?}
         */
        function (data) { });
        this.isToShowRow = (/**
         * @param {?} index
         * @param {?} row
         * @return {?}
         */
        function (index, row) {
            if (!(row[_this.uniqueColumn])) {
                return false;
            }
            return true;
        });
        this.setFocus = (/**
         * @param {?=} id
         * @return {?}
         */
        function (id) {
            if (id === void 0) { id = "saveBtn"; }
            setTimeout((/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var element = _this.elRef.nativeElement.querySelector('#' + id);
                if (element)
                    _this.elRef.nativeElement.querySelector('#' + id).focus();
            }), 0);
        });
        this.userName = this._localStorageService.get('userName');
        /** @type {?} */
        var url = '';
        /** @type {?} */
        var server = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'codelookuptextnew');
        this.gridStateRequest.url = url;
        url = '';
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'userlookuptextnew');
        this.userGridStateRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseResourcePath.replace('{pageid}', '9112');
        this.resourceRequest.url = url;
        url = '';
        url = server + '/' + baseResourcePath.replace('{pageid}', '559');
        this.lookupResourceRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseUsersPath;
        this.userGridRequest.url = url;
        this.userGridRequest.params = new HttpParams()
            .set('start', '0');
    }
    Object.defineProperty(AssureCrudTableComponent.prototype, "state", {
        get: /**
         * @return {?}
         */
        function () {
            return this.distributionValue;
        },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this.distributionValue = value;
            this.stateChange.emit(value);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    AssureCrudTableComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.isSearchable = this.searchable; // search
        this.maxCharsInColumn = this.maxChar; // maximum charatcters in a column
        this.dataSource.data = [];
        this.globalResource = this.config.configservice.Resource;
        this.saveIconName = this.createRequest ? 'save' : 'done';
        this.uniqueColumn = this.uniqueIdentifier;
    };
    /**
     * @return {?}
     */
    AssureCrudTableComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
    };
    // Search
    // Search
    /**
     * @param {?} filterValue
     * @return {?}
     */
    AssureCrudTableComponent.prototype.applyFilter = 
    // Search
    /**
     * @param {?} filterValue
     * @return {?}
     */
    function (filterValue) {
        this.dataSource.filter = filterValue.trim().toLowerCase();
    };
    /**
     * @param {?} rowData
     * @param {?} i
     * @return {?}
     */
    AssureCrudTableComponent.prototype.openEdit = /**
     * @param {?} rowData
     * @param {?} i
     * @return {?}
     */
    function (rowData, i) {
        this.k = i;
        this.highlight(rowData);
    };
    /**
     * @param {?} rowData
     * @return {?}
     */
    AssureCrudTableComponent.prototype.closeEdit = /**
     * @param {?} rowData
     * @return {?}
     */
    function (rowData) {
        this.k = -1;
        this.selectedRowIndex = -1;
    };
    /**
     * @param {?} date
     * @return {?}
     */
    AssureCrudTableComponent.prototype.formatDate = /**
     * @param {?} date
     * @return {?}
     */
    function (date) {
        /** @type {?} */
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        /** @type {?} */
        var day = date.getDate();
        /** @type {?} */
        var monthIndex = date.getMonth();
        /** @type {?} */
        var year = date.getFullYear();
        return year + '-' + [monthIndex + 1] + '-' + day;
    };
    /**
     * @param {?} rowData
     * @return {?}
     */
    AssureCrudTableComponent.prototype.doneEdit = /**
     * @param {?} rowData
     * @return {?}
     */
    function (rowData) {
        for (var prop in rowData) {
            if (rowData[prop] instanceof Date) {
                rowData[prop] = this.formatDate(rowData[prop]);
            }
        }
        rowData["operation"] = 'updated';
        this.action.emit(rowData);
    };
    /**
     * @param {?} rowData
     * @return {?}
     */
    AssureCrudTableComponent.prototype.openDialog = /**
     * @param {?} rowData
     * @return {?}
     */
    function (rowData) {
        // const dialogRef = this.dialog.open(DialogComponent, {
        //   width: rowData === 'add' ? '300px' : '250px',
        //   data: rowData === 'add' ? { 'columns': this.columns, 'dateFields': this.dateColumns } : rowData
        // });
        // dialogRef.afterClosed().subscribe(result => {
        //   if (result.data && result.data.operation === 'deleted') { //doneDelete
        //     this.action.emit(result.data);
        //     this.removeFromArray(result.data)
        //     if (this.notification && this.notification.length > 0)
        //       this.UI_notifications(this.notification[0], this.notification[1]);
        //     else
        //       this.UI_notifications('', 'Delete action completed!');// default delete notification
        //   }
        //   if (result.data && result.data.operation === 'added') { //doneAdd
        //     this.action.emit(result.data);
        //     if (this.notification && this.notification.length > 0)
        //       this.UI_notifications(this.notification[0], this.notification[1]);
        //     else
        //       this.UI_notifications('', 'Add action completed!');// default add notification
        //   }
        // });
    };
    /**
     * @param {?} elementToBeDeleted
     * @return {?}
     */
    AssureCrudTableComponent.prototype.removeFromArray = /**
     * @param {?} elementToBeDeleted
     * @return {?}
     */
    function (elementToBeDeleted) {
        /** @type {?} */
        var index = this.data.indexOf(elementToBeDeleted);
        if (index !== -1) {
            this.data.splice(index, 1);
            this.dataSource.data = this.data;
        }
    };
    // Highlight row on edit click
    // Highlight row on edit click
    /**
     * @param {?} row
     * @return {?}
     */
    AssureCrudTableComponent.prototype.highlight = 
    // Highlight row on edit click
    /**
     * @param {?} row
     * @return {?}
     */
    function (row) {
        this.selectedRowIndex = row.id;
    };
    /**
     * @param {?} val
     * @return {?}
     */
    AssureCrudTableComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.displayedColumns = this.columns;
        this.editableFields = this.editableColumns;
        this.claimsForm = this.fb.group({});
        if (this.sourceRequest) {
            this.getData();
        }
        else {
            this.data = val;
            this.dataSource.data = tslib_1.__spread(this.data);
            this.paginationOptions = this.pageSizeOptions; // page size options
            this.loaded = true;
            this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
        }
        this.fieldOptions = this.editableFields.map((/**
         * @param {?} obj
         * @return {?}
         */
        function (obj) { return (tslib_1.__assign({}, obj)); }));
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    AssureCrudTableComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onChangeRegister = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    AssureCrudTableComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) { };
    /**
     * @param {?} e
     * @param {?} value
     * @return {?}
     */
    AssureCrudTableComponent.prototype.onChange = /**
     * @param {?} e
     * @param {?} value
     * @return {?}
     */
    function (e, value) { };
    // UI toast notifications
    // UI toast notifications
    /**
     * @param {?} status
     * @param {?} message
     * @return {?}
     */
    AssureCrudTableComponent.prototype.UI_notifications = 
    // UI toast notifications
    /**
     * @param {?} status
     * @param {?} message
     * @return {?}
     */
    function (status, message) {
        this.closeEdit('UI_notifications');
    };
    /**
     * @param {?} formGroup
     * @return {?}
     */
    AssureCrudTableComponent.prototype.registerFormValueChange = /**
     * @param {?} formGroup
     * @return {?}
     */
    function (formGroup) {
        var _this = this;
        formGroup.valueChanges.subscribe((/**
         * @return {?}
         */
        function () {
            /** @type {?} */
            var objDataToEmit = {
                action: EAction.FORMDIRTY,
                columns: _this.editableFields,
                data: _this.claimsForm.getRawValue(),
                error: { isError: false, msg: "" },
                form: _this.claimsForm,
                control: _this.editableFields.get(0)
            };
            _this.formControlUpdater.emit(objDataToEmit);
            _this.onChangeRegister(_this.dataSource.data);
        }));
    };
    AssureCrudTableComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-crud-table',
                    template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search id=\"searchInput\" (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<div class=\"crud-scroll\" [style.max-height]=\"tableHeight\">\r\n<table mat-table [dataSource]=\"dataSource\"  class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n  <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n    <th tabindex=\"0\" mat-header-cell *matHeaderCellDef > \r\n      <p *ngIf=\"(column && column.toLowerCase() !=='action')\">{{resource[column]}}</p>\r\n      <div id=\"addRowDv\" class=\"example-flex-container display-flex-d float-right\" *ngIf=\"isAddRequired && last\">\r\n        <div class=\"example-button-container button-margin\">\r\n          <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n        <div class=\"example-button-container\">\r\n          <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n      </div>\r\n    </th>\r\n    <td  mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position cell-focus\">\r\n      <p tabindex=\"0\" *ngIf=\"(column && column.toLowerCase() !=='action' && element[column] && element[column].toLowerCase() != 'false' && element[column].toLowerCase() != 'true')\">\r\n        {{element[column]}} {{j}}\r\n      </p>\r\n      <button aria-label=\"true\" class=\"cellIcon\" *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'true'\">\r\n        <mat-icon class=\"green-icon\">check</mat-icon>\r\n      </button>\r\n      <button tabindex=\"0\" aria-label=\"false\" class=\"cellIcon\" *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'false'\">\r\n        <mat-icon class=\"red-icon\">close</mat-icon>\r\n      </button>\r\n      <div class=\"example-button-row float-right cell-position\">\r\n        <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n          <div class=\"example-button-container button-margin\" *ngIf=\"isEditRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"create\" [title]=\"globalResource.lookupTooltipEdit\" (onclick)=\"expandRow(j, element)\"></dxc-claims-button>\r\n          </div>\r\n          <div class=\"example-button-container\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"delete\" [title]=\"globalResource.deleteTitle\"\r\n              (onclick)=\"deleteRow(element)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n      </div>\r\n\r\n    </td>\r\n\r\n  </ng-container>\r\n\r\n  <ng-container matColumnDef=\"expandedDetail\" *ngIf=\"editableColumns.count() !== 0\">\r\n    <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\">\r\n      <div class=\"example-element-detail\" *ngIf=\"element == expandedElement\"\r\n        [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n        <form [formGroup]=\"claimsForm\" (ngSubmit)=\"rowsave(element)\" class=\"form-width form-height crud-scroll\">\r\n          <div class=\"group-button\">\r\n            <div>\r\n              <dxc-claims-button name=\"saveBtn\" iconname=\"{{saveIconName}}\" [title]=\"saveIconName == 'save' ? globalResource.save : globalResource.okayButtonText\" (onclick)=\"rowsave(element)\" class=\"save-icon-align\">\r\n              </dxc-claims-button>\r\n            </div>\r\n            <a role=\"button\" href=\"javascript:void(0);\"  [matTooltip]=\"globalResource.closes\" class=\"tpa-closeicon-border icon-dxc icon-dxc-border icon-primary float-left ml-4\" (click)=\"closeExpandRow(element)\">\r\n              <span class=\"closeIcon ng-star-inserted\">\r\n                <svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\" xmlns=\"http://www.w3.org/2000/svg\">\r\n                  <path d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"></path>\r\n                  <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n                </svg>\r\n              </span>\r\n            </a>\r\n          </div>\r\n          <div class=\"row col-md-12\">\r\n            <ng-container *ngFor=\"let editField of editableFields\">\r\n              <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\" formControlName=\"{{editField.name}}\"  [attr.aria-disabled]=\"editField.disabled\" multiline=\"{{editField.multiline}}\" size=\"fillParent\" [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-textinput>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\" [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\" formControlName=\"{{editField.name}}\" [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-dropdown>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\" [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\" disableRipple=\"true\" view=\"multi-year\" \r\n                      [iconSrc]=\"editField.iconSrc\" formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\" [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\" formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\" \r\n                      [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" \r\n                      [sourcerequest]=\"editField.codeRequest\" [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\" \r\n                      formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-user-lookup [label]=\"resource[editField.label]\" [userlookupoptions]=\"editField.userLookupOptions\"\r\n                      id=\"{{editField.name}}\" [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\" \r\n                      [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" [usergridrequest]=\"userGridRequest\" \r\n                      [lookupresourcerequest]=\"lookupResourceRequest\" [usergridstaterequest]=\"userGridStateRequest\" \r\n                      [resourcerequest]=\"resourceRequest\" formControlName=\"{{editField.name}}\">\r\n                    </dxc-claims-user-lookup>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-textarea  id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"  \r\n                    [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\" maxLength={{editField.maxLength}}\r\n                    autosizeMinRows=\"{{editField.autosizeMinRows}}\" textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                    </dxc-claims-textarea>\r\n                    <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n              </ng-container>\r\n              <!-- <div class=\"col-md-4\">\r\n\t\t\t          <span *ngIf=\"this.requiredField.includes(editField)\" class=\"mandatory-Field\">*</span>\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"claimsForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"claimsForm.controls[editField]\"></show-errors>\r\n              </div> -->\r\n            </ng-container>\r\n          </div>\r\n\r\n\r\n        </form>\r\n      </div>\r\n    </td>\r\n  </ng-container>\r\n\r\n  <!--  Columns -->\r\n  <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n  <tr mat-header-row *matHeaderRowDef=\"displayedColumns;sticky:true\"></tr>\r\n  <tr mat-row *matRowDef=\"let element; columns: displayedColumns; when:isToShowRow\" class=\"container example-element-row\"\r\n    [class.example-expanded-row]=\"expandedElement === element\">\r\n  </tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n  <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n</table>\r\n</div>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->\r\n",
                    providers: [CrudTableService, {
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return AssureCrudTableComponent; })),
                            multi: true
                        }],
                    animations: [
                        trigger('detailExpand', [
                            state('collapsed', style({ height: '0px', minHeight: '0' })),
                            state('expanded', style({ height: '*' })),
                            transition('expanded <=> collapsed', animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
                        ]),
                    ],
                    styles: ["table{height:50%;width:100%}.material-icons{cursor:pointer}.highlight{background:#f5f5f5}tr.example-detail-row{height:0}tr.example-element-row:not(.example-expanded-row):hover{background:#f5f5f5}tr.example-element-row:not(.example-expanded-row):active{background:#efefef}.example-element-row td{border-bottom-width:0}.example-element-detail{overflow:hidden;display:-webkit-box;display:flex}.example-element-diagram{min-width:80px;border:2px solid #000;padding:8px;font-weight:lighter;margin:8px 0;height:104px}.example-element-symbol{font-weight:700;font-size:40px;line-height:normal}.example-element-description{padding:16px}.example-element-description-attribution{opacity:.5}button{margin:2px}.container{position:relative;width:300px}td{position:relative!important}.container>img{border:1px solid red}.container>td>div{display:block;visibility:hidden;top:0;position:absolute;text-align:center;background:#ffffff26}.cell-focus:focus>div,.container:focus-within>td>div,.container:hover>td>div{visibility:visible}.table-icons{margin-top:-8%}.row-create{float:right;right:1%;position:absolute}.expand-row-class{display:-webkit-box;display:flex;position:absolute;right:4%;float:right}.display-flex-d{display:-webkit-box;display:flex}.button-margin{margin-right:20%}.cell-position{position:relative!important}.form-width{width:100%}.form-height{max-height:290px}.group-button{display:-webkit-inline-box;display:inline-flex;float:right;width:10%}.close-icon{position:absolute;right:0;top:0}.mandatory-Field{color:red;float:left}.save-icon-align{margin-right:-1px}.crud-scroll{overflow:auto;box-shadow:0 5px 5px -3px rgba(0,0,0,.2),0 8px 10px 1px rgba(0,0,0,.14),0 3px 14px 2px rgba(0,0,0,.12)}::-webkit-scrollbar{width:5px;height:5px}.crud-scroll .mat-cell:focus,.crud-scroll .mat-header-cell:focus,.crud-scroll .mat-row:focus{outline:solid 2px;outline-color:#499fea!important}td.mat-cell:last-of-type,td.mat-footer-cell:last-of-type,th.mat-header-cell:last-of-type{padding-right:2%}.cellIcon{border:none;background:0 0}.green-icon{color:green}.red-icon{color:red}"]
                }] }
    ];
    /** @nocollapse */
    AssureCrudTableComponent.ctorParameters = function () { return [
        { type: FormBuilder },
        { type: MatDialog },
        { type: CrudTableService },
        { type: MessageService },
        { type: ConfirmationDialogService },
        { type: ConfigurationsetupService },
        { type: CrudGridHelper },
        { type: ElementRef },
        { type: Helper },
        { type: LocalStorageService }
    ]; };
    AssureCrudTableComponent.propDecorators = {
        data: [{ type: Input }],
        columns: [{ type: Input }],
        editableColumns: [{ type: Input }],
        dateColumns: [{ type: Input }],
        requiredField: [{ type: Input }],
        allowpagination: [{ type: Input }],
        pageSizeOptions: [{ type: Input }],
        notification: [{ type: Input }],
        searchable: [{ type: Input }],
        maxChar: [{ type: Input }],
        sourceRequest: [{ type: Input }],
        deleteRequest: [{ type: Input }],
        editRequest: [{ type: Input }],
        createRequest: [{ type: Input }],
        allowserverSideRequest: [{ type: Input }],
        isAddRequired: [{ type: Input }],
        isEditRequired: [{ type: Input }],
        isDeleteRequired: [{ type: Input }],
        uniqueIdentifier: [{ type: Input }],
        resource: [{ type: Input }],
        dataNodeName: [{ type: Input }],
        action: [{ type: Output }],
        customColumnRenderer: [{ type: Output }],
        formControlUpdater: [{ type: Output }],
        stateChange: [{ type: Output }],
        state: [{ type: Input }],
        paginator: [{ type: ViewChild, args: [MatPaginator, { static: false },] }],
        sort: [{ type: ViewChild, args: [MatSort, { static: false },] }]
    };
    return AssureCrudTableComponent;
}());
export { AssureCrudTableComponent };
if (false) {
    /** @type {?} */
    AssureCrudTableComponent.prototype.data;
    /** @type {?} */
    AssureCrudTableComponent.prototype.columns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editableColumns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dateColumns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.requiredField;
    /** @type {?} */
    AssureCrudTableComponent.prototype.allowpagination;
    /** @type {?} */
    AssureCrudTableComponent.prototype.pageSizeOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.notification;
    /** @type {?} */
    AssureCrudTableComponent.prototype.searchable;
    /** @type {?} */
    AssureCrudTableComponent.prototype.maxChar;
    /** @type {?} */
    AssureCrudTableComponent.prototype.sourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.deleteRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.createRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.allowserverSideRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isAddRequired;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isEditRequired;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isDeleteRequired;
    /** @type {?} */
    AssureCrudTableComponent.prototype.uniqueIdentifier;
    /** @type {?} */
    AssureCrudTableComponent.prototype.resource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dataNodeName;
    /** @type {?} */
    AssureCrudTableComponent.prototype.action;
    /** @type {?} */
    AssureCrudTableComponent.prototype.customColumnRenderer;
    /** @type {?} */
    AssureCrudTableComponent.prototype.formControlUpdater;
    /** @type {?} */
    AssureCrudTableComponent.prototype.stateChange;
    /** @type {?} */
    AssureCrudTableComponent.prototype.paginator;
    /** @type {?} */
    AssureCrudTableComponent.prototype.sort;
    /** @type {?} */
    AssureCrudTableComponent.prototype.claimsForm;
    /** @type {?} */
    AssureCrudTableComponent.prototype.displayedColumns;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editableFields;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dateFields;
    /** @type {?} */
    AssureCrudTableComponent.prototype.paginationOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.k;
    /** @type {?} */
    AssureCrudTableComponent.prototype.rowData;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isSearchable;
    /** @type {?} */
    AssureCrudTableComponent.prototype.selectedRowIndex;
    /** @type {?} */
    AssureCrudTableComponent.prototype.maxCharsInColumn;
    /** @type {?} */
    AssureCrudTableComponent.prototype.message;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isEnabled;
    /** @type {?} */
    AssureCrudTableComponent.prototype.expandedElement;
    /** @type {?} */
    AssureCrudTableComponent.prototype.loaded;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dataSource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.fieldsType;
    /** @type {?} */
    AssureCrudTableComponent.prototype.globalResource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isUnSavedData;
    /** @type {?} */
    AssureCrudTableComponent.prototype.gridStateRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.userGridStateRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.resourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.lookupResourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.lookupMode;
    /** @type {?} */
    AssureCrudTableComponent.prototype.GridModeValues;
    /** @type {?} */
    AssureCrudTableComponent.prototype.lookupType;
    /** @type {?} */
    AssureCrudTableComponent.prototype.distributionValue;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isEditForm;
    /** @type {?} */
    AssureCrudTableComponent.prototype.objDataToEmit;
    /** @type {?} */
    AssureCrudTableComponent.prototype.fieldOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.tableHeight;
    /** @type {?} */
    AssureCrudTableComponent.prototype.saveIconName;
    /** @type {?} */
    AssureCrudTableComponent.prototype.uniqueColumn;
    /** @type {?} */
    AssureCrudTableComponent.prototype.userGridRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.userName;
    /** @type {?} */
    AssureCrudTableComponent.prototype.reload;
    /** @type {?} */
    AssureCrudTableComponent.prototype.setDataSourceAttributes;
    /** @type {?} */
    AssureCrudTableComponent.prototype.onChangeRegister;
    /** @type {?} */
    AssureCrudTableComponent.prototype.addRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.deleteRow;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.removeRowFromDataSource;
    /** @type {?} */
    AssureCrudTableComponent.prototype.rowsave;
    /** @type {?} */
    AssureCrudTableComponent.prototype.closeExpandRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.expandRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.bindOptions;
    /** @type {?} */
    AssureCrudTableComponent.prototype.getData;
    /** @type {?} */
    AssureCrudTableComponent.prototype.onBlur;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isToShowRow;
    /** @type {?} */
    AssureCrudTableComponent.prototype.setFocus;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.fb;
    /** @type {?} */
    AssureCrudTableComponent.prototype.dialog;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.helper;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.messageService;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.confirmationDialogService;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.config;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.crudHelper;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.elRef;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype.dateHelper;
    /**
     * @type {?}
     * @private
     */
    AssureCrudTableComponent.prototype._localStorageService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sc0RBQXNELENBQUM7QUFDakcsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFhLFdBQVcsRUFBRSxXQUFXLEVBQUUsVUFBVSxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzFILE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUMxRSxPQUFPLEVBQVksV0FBVyxFQUErRCxPQUFPLEVBQUUsT0FBTyxFQUFzRSxNQUFNLDRDQUE0QyxDQUFDO0FBQ3RPLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsU0FBUyxFQUFFLFVBQVUsRUFBRSxVQUFVLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQ2pJLE9BQU8sRUFBRSxZQUFZLEVBQUUsa0JBQWtCLEVBQUUsU0FBUyxFQUFtQixPQUFPLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUMxRyxPQUFPLEVBQUUsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUUsVUFBVSxFQUFFLE9BQU8sRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ2pGLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLDhDQUE4QyxDQUFDO0FBQ2hGLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFpQixjQUFjLEVBQUUsaUJBQWlCLEVBQUUsZ0JBQWdCLEVBQUUsYUFBYSxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDdEksT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxXQUFXLEVBQUUsSUFBSSxFQUFFLFFBQVEsRUFBNEIsTUFBTSw4QkFBOEIsQ0FBQztBQUNyRyxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNENBQTRDLENBQUM7QUFDNUUsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBQ3JELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDOztJQUV4RCxlQUFlLEdBQWE7SUFDaEMsR0FBRyxFQUFFLEVBQUU7SUFDUCxVQUFVLEVBQUUsT0FBTyxDQUFDLEdBQUc7Q0FDeEI7O0lBRUssZ0JBQWdCLEdBQWE7SUFDakMsR0FBRyxFQUFFLEVBQUU7SUFDUCxVQUFVLEVBQUUsT0FBTyxDQUFDLEdBQUc7Q0FDeEI7O0lBRUssZUFBZSxHQUFhO0lBQ2hDLEdBQUcsRUFBRSxFQUFFO0lBQ1AsVUFBVSxFQUFFLE9BQU8sQ0FBQyxHQUFHO0NBQ3hCO0FBRUQ7SUE4RkUsa0NBQW9CLEVBQWUsRUFBUyxNQUFpQixFQUNuRCxNQUF3QixFQUFVLGNBQThCLEVBQ2hFLHlCQUFvRCxFQUNwRCxNQUFpQyxFQUFVLFVBQTBCLEVBQ3JFLEtBQWdCLEVBQVUsVUFBbUIsRUFBVSxvQkFBeUM7UUFKMUcsaUJBZ0NDO1FBaENtQixPQUFFLEdBQUYsRUFBRSxDQUFhO1FBQVMsV0FBTSxHQUFOLE1BQU0sQ0FBVztRQUNuRCxXQUFNLEdBQU4sTUFBTSxDQUFrQjtRQUFVLG1CQUFjLEdBQWQsY0FBYyxDQUFnQjtRQUNoRSw4QkFBeUIsR0FBekIseUJBQXlCLENBQTJCO1FBQ3BELFdBQU0sR0FBTixNQUFNLENBQTJCO1FBQVUsZUFBVSxHQUFWLFVBQVUsQ0FBZ0I7UUFDckUsVUFBSyxHQUFMLEtBQUssQ0FBVztRQUFVLGVBQVUsR0FBVixVQUFVLENBQVM7UUFBVSx5QkFBb0IsR0FBcEIsb0JBQW9CLENBQXFCO1FBM0VqRyxvQkFBZSxHQUFHLEtBQUssQ0FBQztRQUd4QixlQUFVLEdBQVksSUFBSSxDQUFDO1FBTTNCLDJCQUFzQixHQUFHLEtBQUssQ0FBQztRQUMvQixrQkFBYSxHQUFHLEtBQUssQ0FBQztRQUN0QixtQkFBYyxHQUFHLEtBQUssQ0FBQztRQUN2QixxQkFBZ0IsR0FBRyxLQUFLLENBQUM7UUFDekIscUJBQWdCLEdBQUcsRUFBRSxDQUFDOztRQUtyQixXQUFNLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUNqQyx5QkFBb0IsR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBQy9DLHVCQUFrQixHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFDN0MsZ0JBQVcsR0FBRyxJQUFJLFlBQVksRUFBUSxDQUFDO1FBZ0JqRCxxQkFBZ0IsR0FBYSxJQUFJLENBQUM7UUFDbEMsbUJBQWMsR0FBZ0MsSUFBSSxFQUFFLENBQUM7UUFDckQsZUFBVSxHQUFHLEVBQUUsQ0FBQztRQUNoQixzQkFBaUIsR0FBRyxFQUFFLENBQUM7UUFJdkIscUJBQWdCLEdBQVcsQ0FBQyxDQUFDLENBQUM7UUFJOUIsb0JBQWUsR0FBRyxJQUFJLENBQUM7UUFDdkIsV0FBTSxHQUFHLEtBQUssQ0FBQztRQUNmLGVBQVUsR0FBRyxJQUFJLGtCQUFrQixDQUFDLElBQUksQ0FBQyxDQUFDO1FBQzFDLGVBQVUsR0FBRyxXQUFXLENBQUM7UUFFekIsa0JBQWEsR0FBRyxLQUFLLENBQUM7UUFDdEIscUJBQWdCLEdBQWEsZ0JBQWdCLENBQUM7UUFDOUMseUJBQW9CLEdBQWEsZ0JBQWdCLENBQUM7UUFDbEQsb0JBQWUsR0FBYSxlQUFlLENBQUM7UUFDNUMsMEJBQXFCLEdBQWEsZUFBZSxDQUFDO1FBQ2xELGVBQVUsR0FBRyxJQUFJLENBQUM7UUFDbEIsbUJBQWMsR0FBRyxRQUFRLENBQUM7UUFDMUIsZUFBVSxHQUFHLFdBQVcsQ0FBQztRQUN6QixzQkFBaUIsR0FBUyxFQUFFLEVBQUUsRUFBRSxDQUFDLEVBQUUsSUFBSSxFQUFFLEVBQUUsRUFBRSxTQUFTLEVBQUUsRUFBRSxFQUFFLEtBQUssRUFBRSxFQUFFLEVBQUUsQ0FBQztRQUN4RSxlQUFVLEdBQUcsS0FBSyxDQUFDO1FBRW5CLGlCQUFZLEdBQWdDLElBQUksRUFBRSxDQUFDO1FBSW5ELG9CQUFlLEdBQUcsZUFBZSxDQUFDO1FBbURsQyxXQUFNOzs7UUFBRztZQUNQLEtBQUksQ0FBQyxXQUFXLEVBQUUsQ0FBQztRQUNyQixDQUFDLEVBQUE7UUFPRCw0QkFBdUI7OztRQUFHO1lBQ3hCLEtBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxHQUFHLEtBQUksQ0FBQyxJQUFJLENBQUM7UUFDbkMsQ0FBQyxFQUFBO1FBaUdELHFCQUFnQjs7OztRQUFHLFVBQUMsR0FBRyxJQUFPLENBQUMsRUFBQTtRQUUvQixXQUFNOzs7UUFBRztZQUNQLElBQUksS0FBSSxDQUFDLGFBQWEsRUFBRTtnQkFFdEIsS0FBSSxDQUFDLFVBQVUsR0FBRyxLQUFLLENBQUM7Z0JBQ3hCLElBQUksTUFBTSxDQUFDLElBQUksQ0FBQyxLQUFJLENBQUMsVUFBVSxDQUFDLFFBQVEsQ0FBQyxDQUFDLE1BQU0sRUFBRTtvQkFDaEQsT0FBTztpQkFDUjs7b0JBRUcsZUFBYSxHQUFHLEVBQUU7Z0JBQ3RCLGVBQWEsQ0FBQyxLQUFJLENBQUMsZ0JBQWdCLENBQUMsR0FBRyxFQUFFLENBQUM7Z0JBQzFDLEtBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSSxDQUFDLEVBQUUsQ0FBQyxLQUFLLENBQUMsRUFBRSxDQUFDLENBQUM7Z0JBQ3BDLEtBQUksQ0FBQyxjQUFjLENBQUMsT0FBTzs7OztnQkFBQyxVQUFDLEdBQUc7b0JBQzlCLElBQUksR0FBRyxJQUFJLEdBQUcsQ0FBQyxJQUFJLENBQUMsV0FBVyxFQUFFLEtBQUssUUFBUSxJQUFJLEdBQUcsQ0FBQyxPQUFPLElBQUksS0FBSyxFQUFFO3dCQUN0RSxJQUFJLEdBQUcsSUFBSSxHQUFHLENBQUMsSUFBSSxDQUFDLFdBQVcsRUFBRSxLQUFLLEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxXQUFXLEVBQUUsRUFBRTs0QkFDekUsZUFBYSxDQUFDLEdBQUcsQ0FBQyxhQUFhLENBQUMsR0FBRyxDQUFDLENBQUM7NEJBQ3JDLEtBQUksQ0FBQyxVQUFVLENBQUMsVUFBVSxDQUFDLEdBQUcsQ0FBQyxJQUFJLEVBQUUsSUFBSSxXQUFXLENBQUMsQ0FBQyxFQUNwRCxDQUFDLEdBQUcsQ0FBQyxRQUFRLElBQUksR0FBRyxDQUFDLFFBQVEsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsVUFBVSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQzt5QkFDekU7NkJBQU07NEJBQ0wsZUFBYSxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsR0FBRyxFQUFFLENBQUM7NEJBQzdCLElBQUksR0FBRyxDQUFDLFNBQVMsSUFBSSxLQUFJLENBQUMsVUFBVSxDQUFDLFFBQVEsRUFBRTtnQ0FDN0MsZUFBYSxDQUFDLENBQUMsbUJBQUEsR0FBRyxFQUF1QixDQUFDLENBQUMsU0FBUyxDQUFDLEdBQUcsRUFBRSxDQUFDO2dDQUMzRCxLQUFJLENBQUMsVUFBVSxDQUFDLFVBQVUsQ0FBQyxHQUFHLENBQUMsSUFBSSxFQUFFLElBQUksV0FBVyxDQUFDLENBQUMsbUJBQUEsR0FBRyxFQUF1QixDQUFDLENBQUMsT0FBTyxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUMsQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLENBQUUsQ0FBQyxtQkFBQSxHQUFHLEVBQXVCLENBQUMsQ0FBQyxPQUFPLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxFQUMxSixDQUFDLEdBQUcsQ0FBQyxRQUFRLElBQUksR0FBRyxDQUFDLFFBQVEsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsVUFBVSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQztnQ0FFdEUsSUFBRyxDQUFDLG1CQUFBLEdBQUcsRUFBdUIsQ0FBQyxDQUFDLGtCQUFrQixFQUFDOzt3Q0FDM0MsU0FBTyxHQUFHLG1CQUFBLEdBQUcsRUFBdUI7O3dDQUNwQyxvQkFBa0IsR0FBRyxLQUFJLENBQUMsa0JBQWtCO29DQUNsRCxLQUFJLENBQUMsVUFBVSxDQUFDLEdBQUcsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLENBQUMsWUFBWSxDQUFDLFNBQVM7Ozs7b0NBQUMsVUFBQyxJQUFJO3dDQUN4RCxLQUFJLENBQUMsZ0JBQWdCLENBQUMsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsQ0FBQzt3Q0FDNUMsb0JBQWtCLENBQUMsSUFBSSxDQUFDLEVBQUMsTUFBTSxFQUFHLE9BQU8sQ0FBQyxNQUFNLEVBQUUsT0FBTyxFQUFHLEtBQUksQ0FBQyxjQUFjLEVBQUUsSUFBSSxFQUFHLElBQUksRUFBRSxPQUFPLEVBQUUsU0FBTyxFQUFFLElBQUksRUFBRyxLQUFJLENBQUMsVUFBVSxFQUFFLENBQUMsQ0FBQztvQ0FDNUksQ0FBQyxFQUFDLENBQUM7aUNBQ0o7NkJBRUY7aUNBQUssSUFBRyxHQUFHLENBQUMsU0FBUyxJQUFJLEtBQUksQ0FBQyxVQUFVLENBQUMsUUFBUSxFQUFDO2dDQUNqRCxLQUFJLENBQUMsVUFBVSxDQUFDLFVBQVUsQ0FBQyxHQUFHLENBQUMsSUFBSSxFQUFFLElBQUksV0FBVyxDQUFDLENBQUMsbUJBQUEsR0FBRyxFQUF1QixDQUFDLENBQUMsT0FBTyxFQUN6RixDQUFDLEdBQUcsQ0FBQyxRQUFRLElBQUksR0FBRyxDQUFDLFFBQVEsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsVUFBVSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQzs2QkFDdkU7aUNBQUssSUFBRyxHQUFHLENBQUMsU0FBUyxJQUFJLEtBQUksQ0FBQyxVQUFVLENBQUMsVUFBVSxJQUFJLEdBQUcsQ0FBQyxTQUFTLElBQUksS0FBSSxDQUFDLFVBQVUsQ0FBQyxVQUFVLEVBQUM7Z0NBQ2xHLGVBQWEsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxDQUFDO2dDQUM3QixLQUFJLENBQUMsVUFBVSxDQUFDLFVBQVUsQ0FBQyxHQUFHLENBQUMsSUFBSSxFQUFFLElBQUksV0FBVyxDQUFDLGVBQWEsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLEVBQzVFLENBQUMsR0FBRyxDQUFDLFFBQVEsSUFBSSxHQUFHLENBQUMsUUFBUSxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsQ0FBQyxVQUFVLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDO2dDQUV0RSxJQUFHLENBQUMsbUJBQUEsR0FBRyxFQUF5QixDQUFDLENBQUMsa0JBQWtCLEVBQUM7O3dDQUM3QyxTQUFPLEdBQUcsbUJBQUEsR0FBRyxFQUF5Qjs7d0NBQ3RDLG9CQUFrQixHQUFHLEtBQUksQ0FBQyxrQkFBa0I7b0NBQ2xELEtBQUksQ0FBQyxVQUFVLENBQUMsR0FBRyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUMsU0FBUzs7OztvQ0FBQyxVQUFDLElBQUk7d0NBQ3hELEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQyxDQUFDO3dDQUM1QyxvQkFBa0IsQ0FBQyxJQUFJLENBQUMsRUFBQyxNQUFNLEVBQUcsT0FBTyxDQUFDLE1BQU0sRUFBRSxPQUFPLEVBQUcsS0FBSSxDQUFDLGNBQWMsRUFBRSxJQUFJLEVBQUcsSUFBSSxFQUFFLE9BQU8sRUFBRSxTQUFPLEVBQUUsSUFBSSxFQUFHLEtBQUksQ0FBQyxVQUFVLEVBQUUsQ0FBQyxDQUFDO29DQUM1SSxDQUFDLEVBQUMsQ0FBQztpQ0FDSjs2QkFFRjtpQ0FBSTtnQ0FDSCxLQUFJLENBQUMsVUFBVSxDQUFDLFVBQVUsQ0FBQyxHQUFHLENBQUMsSUFBSSxFQUFFLElBQUksV0FBVyxDQUFDLEVBQUUsRUFDdkQsQ0FBQyxHQUFHLENBQUMsUUFBUSxJQUFJLEdBQUcsQ0FBQyxRQUFRLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLFVBQVUsQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUM7NkJBQ3ZFO3lCQUNGO3FCQUNGO2dCQUNILENBQUMsRUFBQyxDQUFDO2dCQUNILEtBQUksQ0FBQyx1QkFBdUIsQ0FBQyxLQUFJLENBQUMsVUFBVSxDQUFDLENBQUM7O29CQUN4QyxJQUFJLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJO2dCQUNqQyxJQUFJLENBQUMsT0FBTyxDQUFDLGVBQWEsQ0FBQyxDQUFDO2dCQUU1QixLQUFJLENBQUMsZUFBZSxHQUFHLGVBQWEsQ0FBQztnQkFDckMsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLG9CQUFPLElBQUksQ0FBQyxDQUFDO2dCQUNqQyxLQUFJLENBQUMsV0FBVyxHQUFHLEtBQUksQ0FBQyxVQUFVLENBQUMsbUJBQW1CLENBQUMsSUFBSSxFQUFFLEtBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQzs7b0JBQ3pFLFVBQVUsR0FBNEI7b0JBQzFDLE1BQU0sRUFBRyxPQUFPLENBQUMsTUFBTTtvQkFDdkIsT0FBTyxFQUFHLEtBQUksQ0FBQyxjQUFjO29CQUM3QixJQUFJLEVBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJO29CQUMzQixLQUFLLEVBQUUsRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLEdBQUcsRUFBQyxFQUFFLEVBQUM7b0JBQ2hDLElBQUksRUFBRSxLQUFJLENBQUMsVUFBVTtvQkFDckIsT0FBTyxFQUFFLEtBQUksQ0FBQyxjQUFjLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQztpQkFDcEM7Z0JBQ0QsS0FBSSxDQUFDLGtCQUFrQixDQUFDLElBQUksQ0FBQyxVQUFVLENBQUMsQ0FBQzthQUMxQztZQUNELEtBQUksQ0FBQyxRQUFRLEVBQUUsQ0FBQztRQUNsQixDQUFDLEVBQUE7UUFFRCxjQUFTOzs7O1FBQUcsVUFBQyxHQUFHO1lBQ2QsSUFBRyxLQUFJLENBQUMsYUFBYSxFQUFDOztvQkFDZCxPQUFPLEdBQUc7b0JBQ2QsS0FBSyxFQUFFLEtBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxXQUFXO29CQUNyRCxPQUFPLEVBQUUsS0FBSSxDQUFDLE1BQU0sQ0FBQyxhQUFhLENBQUMsUUFBUSxDQUFDLGdCQUFnQjtvQkFDNUQsVUFBVSxFQUFFLEtBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLFFBQVEsQ0FBQyxnQkFBZ0I7b0JBQy9ELFdBQVcsRUFBRSxLQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxRQUFRLENBQUMsWUFBWTtpQkFDN0Q7Z0JBQ0QsS0FBSSxDQUFDLHlCQUF5QixDQUFDLE9BQU8sQ0FBQyxPQUFPLENBQUMsQ0FBQztnQkFDaEQsS0FBSSxDQUFDLHlCQUF5QixDQUFDLFNBQVMsRUFBRSxDQUFDLFNBQVM7Ozs7Z0JBQUMsVUFBQSxTQUFTO29CQUM1RCxJQUFJLFNBQVMsRUFBRTt3QkFDYixLQUFJLENBQUMsTUFBTSxDQUFDLFVBQVUsQ0FBQyxLQUFJLENBQUMsYUFBYSxFQUFFLEtBQUksQ0FBQyxnQkFBZ0IsRUFBRSxHQUFHLENBQUMsQ0FBQyxTQUFTOzs7O3dCQUFDLFVBQUMsUUFBUTs0QkFDeEYsSUFBRyxRQUFRLElBQUksSUFBSSxFQUFDO2dDQUNsQixLQUFJLENBQUMsdUJBQXVCLENBQUMsR0FBRyxDQUFDLENBQUM7Z0NBQ2xDLEtBQUksQ0FBQyxJQUFJLG9CQUFPLEtBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLENBQUM7Z0NBQ3RDLEtBQUksQ0FBQyxXQUFXLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxvQkFBb0IsQ0FBQyxLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQyxDQUFDO2dDQUM5RSxLQUFJLENBQUMsY0FBYyxDQUFDLE9BQU8sQ0FBQyxLQUFJLENBQUMsUUFBUSxDQUFDLGFBQWEsQ0FBQyxDQUFDO2dDQUN6RCxLQUFJLENBQUMsUUFBUSxDQUFDLGFBQWEsQ0FBQyxDQUFDOzZCQUM5QjtpQ0FBSTtnQ0FDSCxLQUFJLENBQUMsY0FBYyxDQUFDLEtBQUssQ0FBQyxRQUFRLENBQUMsQ0FBQzs2QkFDckM7d0JBQ0gsQ0FBQyxFQUFDLENBQUM7cUJBQ0o7Z0JBQ0gsQ0FBQyxFQUFDLENBQUM7YUFDSjtpQkFBSTtnQkFDSCxLQUFJLENBQUMsdUJBQXVCLENBQUMsR0FBRyxDQUFDLENBQUM7Z0JBQ2xDLEtBQUksQ0FBQyxXQUFXLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxvQkFBb0IsQ0FBQyxLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQyxDQUFDO2dCQUM5RSxLQUFJLENBQUMsZ0JBQWdCLENBQUMsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsQ0FBQztnQkFDNUMsNkJBQTZCO2dCQUM3QixLQUFJLENBQUMsa0JBQWtCLENBQUMsSUFBSSxDQUFDLEVBQUMsTUFBTSxFQUFHLE9BQU8sQ0FBQyxNQUFNLEVBQUUsT0FBTyxFQUFHLEtBQUksQ0FBQyxjQUFjLEVBQUUsSUFBSSxFQUFHLEdBQUcsRUFBQyxDQUFDLENBQUM7Z0JBQ25HLEtBQUksQ0FBQyxRQUFRLENBQUMsYUFBYSxDQUFDLENBQUM7YUFDOUI7UUFDSCxDQUFDLEVBQUE7UUFFTyw0QkFBdUI7Ozs7UUFBRyxVQUFDLEdBQUc7O2dCQUM5QixLQUFLLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQztZQUMvQyxLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsS0FBSyxFQUFFLENBQUMsQ0FBQyxDQUFDOztnQkFDaEMsSUFBSSxHQUFHLEtBQUksQ0FBQyxVQUFVLENBQUMsSUFBSTtZQUNqQyxLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksb0JBQU8sSUFBSSxDQUFDLENBQUM7UUFDbkMsQ0FBQyxFQUFBO1FBSUQsWUFBTzs7OztRQUFHLFVBQUMsR0FBRztZQUNaLElBQUksS0FBSSxDQUFDLFVBQVUsQ0FBQyxPQUFPLEVBQUU7Z0JBQzNCLE1BQU0sQ0FBQyxNQUFNLENBQUMsS0FBSSxDQUFDLFVBQVUsQ0FBQyxRQUFRLENBQUMsQ0FBQyxPQUFPOzs7O2dCQUFDLFVBQUEsT0FBTztvQkFDckQsSUFBRyxPQUFPLENBQUMsTUFBTSxJQUFJLE9BQU8sQ0FBQyxNQUFNLENBQUMsUUFBUTt3QkFDMUMsT0FBTyxDQUFDLGFBQWEsRUFBRSxDQUFDO2dCQUM1QixDQUFDLEVBQUMsQ0FBQztnQkFDSCxPQUFPLEtBQUssQ0FBQzthQUNkOzs7Z0JBRUcsYUFBc0M7WUFDMUMsYUFBYSxHQUFJO2dCQUNmLE1BQU0sRUFBRyxPQUFPLENBQUMsVUFBVTtnQkFDM0IsT0FBTyxFQUFHLEtBQUksQ0FBQyxjQUFjO2dCQUM3QixJQUFJLEVBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJO2dCQUMzQixLQUFLLEVBQUUsRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLEdBQUcsRUFBQyxFQUFFLEVBQUM7Z0JBQ2hDLElBQUksRUFBRSxLQUFJLENBQUMsVUFBVTtnQkFDckIsT0FBTyxFQUFFLEtBQUksQ0FBQyxjQUFjLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQzthQUNwQyxDQUFDO1lBRUYsS0FBSSxDQUFDLGtCQUFrQixDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsQ0FBQztZQUM1QyxJQUFHLENBQUMsYUFBYSxDQUFDLEtBQUssQ0FBQyxPQUFPLEVBQUM7Z0JBQzlCLElBQUcsQ0FBQyxLQUFJLENBQUMsVUFBVSxFQUFDOzt3QkFDWixtQkFBbUIsR0FBRyxJQUFJLENBQUMsR0FBRyxDQUFDLEtBQUssQ0FBQyxJQUFJLEVBQUUsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsR0FBRzs7OztvQkFBQyxVQUFDLElBQUksSUFBSSxPQUFBLElBQUksQ0FBQyxLQUFJLENBQUMsZ0JBQWdCLENBQUMsRUFBM0IsQ0FBMkIsRUFBQyxDQUFDO29CQUNoSCxJQUFHLG1CQUFtQixHQUFHLENBQUMsRUFBQzt3QkFDekIsS0FBSSxDQUFDLGVBQWUsQ0FBQyxLQUFJLENBQUMsZ0JBQWdCLENBQUMsR0FBRyxtQkFBbUIsR0FBRyxDQUFDLENBQUM7cUJBQ3ZFO3lCQUFJO3dCQUNILEtBQUksQ0FBQyxlQUFlLENBQUMsS0FBSSxDQUFDLGdCQUFnQixDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7cUJBQ2xEO2lCQUNGO2dCQUVELEtBQUksQ0FBQyxjQUFjLENBQUMsT0FBTzs7OztnQkFBQyxVQUFDLEdBQUc7b0JBQzlCLElBQUksR0FBRyxJQUFJLEdBQUcsQ0FBQyxJQUFJLENBQUMsV0FBVyxFQUFFLEtBQUssUUFBUSxJQUFJLEdBQUcsQ0FBQyxJQUFJLENBQUMsV0FBVyxFQUFFLElBQUksS0FBSSxDQUFDLGdCQUFnQixDQUFDLFdBQVcsRUFBRSxJQUFJLEdBQUcsQ0FBQyxPQUFPLElBQUksS0FBSyxFQUFFOzs0QkFDbkksS0FBRyxHQUFHLEtBQUksQ0FBQyxVQUFVLENBQUMsV0FBVyxFQUFFO3dCQUN2QyxJQUFJLEdBQUcsQ0FBQyxTQUFTLElBQUksV0FBVyxDQUFDLFFBQVEsRUFBRTs7Z0NBQ3JDLG1CQUFpQixHQUFHLENBQUMsbUJBQUEsR0FBRyxFQUF1QixDQUFDOztnQ0FDaEQsY0FBYyxHQUFHLENBQUMsbUJBQUEsbUJBQWlCLENBQUMsT0FBTyxFQUFnRCxDQUFDLENBQUMsTUFBTTs7Ozs0QkFBQyxVQUFBLE1BQU0sSUFBTSxPQUFPLE1BQU0sQ0FBQyxLQUFLLElBQUksS0FBRyxDQUFDLG1CQUFpQixDQUFDLElBQUksQ0FBQyxDQUFBLENBQUMsQ0FBQyxFQUFDOzRCQUN6SyxLQUFJLENBQUMsZUFBZSxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsR0FBRyxLQUFHLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxDQUFDOzRCQUMvQyxLQUFJLENBQUMsZUFBZSxDQUFDLG1CQUFpQixDQUFDLFNBQVMsQ0FBQyxHQUFHLGNBQWMsQ0FBQyxNQUFNLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQyxjQUFjLENBQUMsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLENBQUMsQ0FBQyxFQUFFLENBQUM7NEJBQzdHLEtBQUksQ0FBQyxlQUFlLENBQUMsbUJBQWlCLENBQUMsYUFBYSxDQUFDLEdBQUcsS0FBRyxDQUFDLG1CQUFpQixDQUFDLGFBQWEsQ0FBQyxDQUFDO3lCQUM5Rjs2QkFBSyxJQUFHLEdBQUcsQ0FBQyxTQUFTLElBQUksV0FBVyxDQUFDLFVBQVUsRUFBQzs0QkFDL0MsS0FBSSxDQUFDLGVBQWUsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLEdBQUcsS0FBRyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsQ0FBQzs0QkFDL0MsS0FBSSxDQUFDLGVBQWUsQ0FBQyxHQUFHLENBQUMsS0FBSyxDQUFDLEdBQUcsS0FBRyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsQ0FBQyxTQUFTLEdBQUcsR0FBRyxHQUFHLEtBQUcsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLENBQUMsSUFBSSxDQUFDO3lCQUN0Rjs2QkFBSyxJQUFHLEdBQUcsQ0FBQyxTQUFTLElBQUksV0FBVyxDQUFDLFVBQVUsRUFBQzs0QkFDL0MsS0FBSSxDQUFDLGVBQWUsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLEdBQUcsS0FBRyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsQ0FBQzs0QkFDL0MsS0FBSSxDQUFDLGVBQWUsQ0FBQyxHQUFHLENBQUMsS0FBSyxDQUFDLEdBQUcsS0FBRyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsQ0FBQyxJQUFJLENBQUM7NEJBQ3JELEtBQUksQ0FBQyxlQUFlLENBQUMsR0FBRyxDQUFDLGFBQWEsQ0FBQyxHQUFHLEtBQUcsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLENBQUMsRUFBRSxDQUFDO3lCQUM1RDs2QkFBSyxJQUFHLEdBQUcsQ0FBQyxTQUFTLElBQUksV0FBVyxDQUFDLE9BQU8sRUFBQzs0QkFDNUMsS0FBSSxDQUFDLGVBQWUsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQywwQkFBMEIsQ0FBQyxLQUFHLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsbUJBQUEsR0FBRyxFQUFtQixDQUFDLENBQUMsTUFBTSxDQUFDLENBQUM7eUJBQzdIOzZCQUNJOzRCQUNILEtBQUksQ0FBQyxlQUFlLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxHQUFHLEtBQUcsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLENBQUM7eUJBQ2hEO3FCQUNGO2dCQUNILENBQUMsRUFBQyxDQUFDO2dCQUVILEtBQUksQ0FBQyxvQkFBb0IsQ0FBQyxJQUFJLENBQUMsS0FBSSxDQUFDLGVBQWUsQ0FBQyxDQUFDOztvQkFDakQsYUFBYSxHQUFhLFNBQVM7O29CQUNqQyxNQUFJLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJO2dCQUNqQyxJQUFJLEtBQUksQ0FBQyxnQkFBZ0IsR0FBRyxDQUFDLENBQUMsRUFBRTtvQkFDOUIsYUFBYSxHQUFHLEtBQUksQ0FBQyxXQUFXLENBQUM7b0JBQ2pDLE1BQUksQ0FBQyxLQUFJLENBQUMsZ0JBQWdCLENBQUMsR0FBRyxLQUFJLENBQUMsZUFBZSxDQUFDO2lCQUNwRDtxQkFDSTtvQkFDSCxhQUFhLEdBQUcsS0FBSSxDQUFDLGFBQWEsQ0FBQztpQkFDcEM7Z0JBRUQsSUFBSSxhQUFhLElBQUksSUFBSSxJQUFJLEtBQUksQ0FBQyxlQUFlLEVBQUU7O3dCQUM3QyxrQkFBZ0IsR0FBRyxLQUFJLENBQUMsZ0JBQWdCO29CQUM1QyxLQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxhQUFhLEVBQUUsS0FBSSxDQUFDLGVBQWUsQ0FBQyxDQUFDLFNBQVM7Ozs7b0JBQ2pFLFVBQUMsUUFBUTt3QkFDUCxJQUFJLFFBQVEsSUFBSSxJQUFJLEVBQUU7NEJBQ3BCLEtBQUksQ0FBQyxVQUFVLENBQUMsY0FBYyxFQUFFLENBQUM7NEJBQ2pDLEtBQUksQ0FBQyxVQUFVLENBQUMsZUFBZSxFQUFFLENBQUM7NEJBRWxDLElBQUksa0JBQWdCLEdBQUcsQ0FBQyxDQUFDO2dDQUN2QixLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksR0FBRyxNQUFJLENBQUM7O2dDQUN6QixLQUFJLENBQUMsT0FBTyxFQUFFLENBQUM7NEJBRXBCLGtCQUFnQixHQUFHLENBQUMsQ0FBQyxDQUFDOzRCQUN0QiwyQkFBMkI7NEJBQzNCLEtBQUksQ0FBQyxrQkFBa0IsQ0FBQyxJQUFJLENBQUMsRUFBQyxNQUFNLEVBQUcsT0FBTyxDQUFDLEdBQUcsRUFBRSxPQUFPLEVBQUcsS0FBSSxDQUFDLGNBQWMsRUFBRSxJQUFJLEVBQUcsS0FBSSxDQUFDLGVBQWUsRUFBQyxDQUFDLENBQUM7NEJBQ2pILEtBQUksQ0FBQyxRQUFRLENBQUMsYUFBYSxDQUFDLENBQUM7eUJBQzlCOzZCQUFJOzRCQUNILEtBQUksQ0FBQyxjQUFjLENBQUMsS0FBSyxDQUFDLFFBQVEsQ0FBQyxDQUFDO3lCQUNyQztvQkFDSCxDQUFDOzs7O29CQUNELFVBQUMsR0FBRzs7NEJBQ0UsT0FBTyxvQkFBTyxLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQzt3QkFDdkMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLENBQUM7d0JBQ3JCLEtBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxvQkFBTyxPQUFPLENBQUMsQ0FBQztvQkFDdEMsQ0FBQyxFQUNGLENBQUM7aUJBQ0g7cUJBQ0k7b0JBQ0gsS0FBSSxDQUFDLGdCQUFnQixDQUFDLE1BQUksQ0FBQyxDQUFDO29CQUM1QixLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksR0FBRyxNQUFJLENBQUM7b0JBQzVCLDJCQUEyQjtvQkFDM0IsS0FBSSxDQUFDLGtCQUFrQixDQUFDLElBQUksQ0FBQyxFQUFDLE1BQU0sRUFBRyxPQUFPLENBQUMsR0FBRyxFQUFFLE9BQU8sRUFBRyxLQUFJLENBQUMsY0FBYyxFQUFFLElBQUksRUFBRyxLQUFJLENBQUMsZUFBZSxFQUFDLENBQUMsQ0FBQztvQkFDakgsS0FBSSxDQUFDLFFBQVEsQ0FBQyxhQUFhLENBQUMsQ0FBQztvQkFDN0IsOENBQThDO29CQUM5QyxnQkFBZ0I7aUJBQ2pCO2dCQUNELFdBQVc7Z0JBQ1gsS0FBSSxDQUFDLGVBQWUsR0FBRyxJQUFJLENBQUM7Z0JBQzVCLEtBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSSxDQUFDLEVBQUUsQ0FBQyxLQUFLLENBQUMsRUFBRSxDQUFDLENBQUM7YUFDckM7aUJBQUk7Z0JBQ0gsS0FBSSxDQUFDLGNBQWMsQ0FBQyxLQUFLLENBQUMsYUFBYSxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUMsQ0FBQztnQkFDbkQsT0FBTyxLQUFLLENBQUM7YUFDZDtZQUNELEtBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSyxDQUFDO1FBQzFCLENBQUMsRUFBQTtRQU9ELG1CQUFjOzs7O1FBQUcsVUFBQyxHQUFHO1lBQ25CLEtBQUksQ0FBQyxlQUFlLEdBQUcsSUFBSSxDQUFDO1lBQzVCLEtBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSSxDQUFDLEVBQUUsQ0FBQyxLQUFLLENBQUMsRUFBRSxDQUFDLENBQUM7WUFDcEMsSUFBSSxDQUFDLEtBQUksQ0FBQyxVQUFVLEVBQUU7O29CQUNoQixPQUFPLG9CQUFPLEtBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDOztvQkFDakMsS0FBSyxHQUFHLEdBQUcsQ0FBQyxLQUFJLENBQUMsZ0JBQWdCLENBQUM7O29CQUNwQyxLQUFLLEdBQUcsQ0FBQyxDQUFDO2dCQUNkLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxPQUFPLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO29CQUN2QyxJQUFJLE9BQU8sQ0FBQyxDQUFDLENBQUMsQ0FBQyxLQUFJLENBQUMsZ0JBQWdCLENBQUMsS0FBSyxLQUFLLEVBQUU7d0JBQy9DLEtBQUssR0FBRyxDQUFDLENBQUM7d0JBQ1YsTUFBTTtxQkFDUDtpQkFDRjtnQkFDRCxPQUFPLENBQUMsTUFBTSxDQUFDLEtBQUssRUFBRSxDQUFDLENBQUMsQ0FBQztnQkFDekIsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLG9CQUFPLE9BQU8sQ0FBQyxDQUFDO2FBQ3JDO2lCQUFJO2dCQUNILEtBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSyxDQUFDO2FBQ3pCO1lBQ0QsS0FBSSxDQUFDLFdBQVcsR0FBRyxLQUFJLENBQUMsVUFBVSxDQUFDLG1CQUFtQixDQUFDLEtBQUssRUFBRSxLQUFJLENBQUMsV0FBVyxDQUFDLENBQUM7UUFDbEYsQ0FBQyxFQUFBO1FBRUQsY0FBUzs7Ozs7UUFBRyxVQUFDLEtBQUssRUFBRSxHQUFHO1lBQ3JCLElBQUksTUFBTSxDQUFDLElBQUksQ0FBQyxLQUFJLENBQUMsVUFBVSxDQUFDLFFBQVEsQ0FBQyxDQUFDLE1BQU0sRUFBRTs7b0JBQzVDLE9BQU8sb0JBQU8sS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUM7Z0JBQ3ZDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDO2dCQUNyQixLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksb0JBQU8sT0FBTyxDQUFDLENBQUM7YUFDckM7WUFDRCxLQUFJLENBQUMsVUFBVSxHQUFHLElBQUksQ0FBQztZQUN2QixLQUFJLENBQUMsZ0JBQWdCLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxZQUFZLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxDQUFDO1lBQ2xFLEtBQUksQ0FBQyxlQUFlLEdBQUcsS0FBSSxDQUFDLGVBQWUsS0FBSyxHQUFHLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDO1lBQ2pFLEtBQUksQ0FBQyxVQUFVLEdBQUcsS0FBSSxDQUFDLEVBQUUsQ0FBQyxLQUFLLENBQUMsRUFBRSxDQUFDLENBQUM7WUFDcEMsSUFBSSxDQUFDLENBQUMsS0FBSSxDQUFDLGVBQWUsS0FBSyxJQUFJLENBQUMsRUFBRTtnQkFDcEMsS0FBSSxDQUFDLFVBQVUsQ0FBQyxVQUFVLENBQUMsS0FBSSxDQUFDLGdCQUFnQixFQUFFLElBQUksV0FBVyxDQUFDLEdBQUcsQ0FBQyxLQUFJLENBQUMsZ0JBQWdCLENBQUMsQ0FBQyxDQUFDLENBQUM7Z0JBRS9GLEtBQUksQ0FBQyxjQUFjLENBQUMsT0FBTzs7OztnQkFBQyxVQUFDLEdBQUc7b0JBQzlCLElBQUksR0FBRyxJQUFJLEdBQUcsQ0FBQyxJQUFJLENBQUMsV0FBVyxFQUFFLEtBQUssUUFBUSxJQUFLLEdBQUcsQ0FBQyxPQUFPLElBQUksS0FBSyxFQUFFO3dCQUN2RSxJQUFJLEdBQUcsSUFBSSxHQUFHLENBQUMsSUFBSSxDQUFDLFdBQVcsRUFBRSxLQUFLLEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxXQUFXLEVBQUUsRUFBRTs0QkFDekUsS0FBSSxDQUFDLGVBQWUsQ0FBQyxHQUFHLENBQUMsYUFBYSxDQUFDLEdBQUcsQ0FBQyxDQUFDOzRCQUM1QyxLQUFJLENBQUMsVUFBVSxDQUFDLFVBQVUsQ0FBQyxHQUFHLENBQUMsSUFBSSxFQUFFLElBQUksV0FBVyxDQUFDLEtBQUksQ0FBQyxlQUFlLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxFQUNqRixDQUFDLEdBQUcsQ0FBQyxRQUFRLElBQUksR0FBRyxDQUFDLFFBQVEsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsVUFBVSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQzt5QkFDekU7NkJBQU07NEJBQ0wsSUFBRyxHQUFHLENBQUMsU0FBUyxJQUFJLEtBQUksQ0FBQyxVQUFVLENBQUMsVUFBVSxJQUFJLENBQUMsQ0FBQyxLQUFJLENBQUMsZUFBZSxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsWUFBWSxNQUFNLENBQUMsRUFBQztnQ0FDcEcsS0FBSSxDQUFDLGVBQWUsQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLEdBQUcsRUFBRSxFQUFFLEVBQUUsUUFBUSxDQUFDLEtBQUksQ0FBQyxlQUFlLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxDQUFDLEVBQUUsU0FBUyxFQUFFLEVBQUUsRUFBRSxJQUFJLEVBQUUsS0FBSSxDQUFDLGVBQWUsQ0FBQyxHQUFHLENBQUMsS0FBSyxDQUFDLEVBQUUsU0FBUyxFQUFFLEVBQUUsRUFBRSxnQkFBZ0IsRUFBRSxFQUFFLEVBQUUsQ0FBRTs2QkFDL0s7O2dDQUNDLEtBQUksQ0FBQyxlQUFlLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxHQUFHLEtBQUksQ0FBQyxlQUFlLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxDQUFDOzRCQUVsRSxJQUFJLEdBQUcsQ0FBQyxTQUFTLElBQUksS0FBSSxDQUFDLFVBQVUsQ0FBQyxRQUFRLEVBQUU7Z0NBQzdDLEtBQUksQ0FBQyxlQUFlLENBQUMsQ0FBQyxtQkFBQSxHQUFHLEVBQXVCLENBQUMsQ0FBQyxTQUFTLENBQUMsR0FBRyxLQUFJLENBQUMsZUFBZSxDQUFDLENBQUMsbUJBQUEsR0FBRyxFQUF1QixDQUFDLENBQUMsU0FBUyxDQUFDLENBQUM7NkJBQzdIOzRCQUVELElBQUcsR0FBRyxDQUFDLFNBQVMsSUFBSSxLQUFJLENBQUMsVUFBVSxDQUFDLE9BQU8sRUFBQzs7b0NBQ3RDLElBQUksR0FBRyxLQUFJLENBQUMsVUFBVSxDQUFDLHVCQUF1QixDQUFDLElBQUksSUFBSSxDQUFDLEtBQUksQ0FBQyxlQUFlLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUM7Z0NBQzVGLEtBQUksQ0FBQyxVQUFVLENBQUMsVUFBVSxDQUFDLEdBQUcsQ0FBQyxJQUFJLEVBQUUsSUFBSSxXQUFXLENBQUMsSUFBSSxFQUFDLENBQUMsR0FBRyxDQUFDLFFBQVEsSUFBSSxHQUFHLENBQUMsUUFBUSxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsQ0FBQyxVQUFVLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDOzZCQUNqSTtpQ0FBSTtnQ0FDSCxLQUFJLENBQUMsVUFBVSxDQUFDLFVBQVUsQ0FBQyxHQUFHLENBQUMsSUFBSSxFQUFFLElBQUksV0FBVyxDQUFDLEtBQUksQ0FBQyxlQUFlLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxFQUNqRixDQUFDLEdBQUcsQ0FBQyxRQUFRLElBQUksR0FBRyxDQUFDLFFBQVEsSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDLENBQUMsVUFBVSxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsSUFBSSxDQUFDLENBQUMsQ0FBQzs2QkFDekU7eUJBQ0Y7cUJBQ0Y7Z0JBQ0gsQ0FBQyxFQUFDLENBQUM7Z0JBQ0gsS0FBSSxDQUFDLFdBQVcsR0FBRyxLQUFJLENBQUMsVUFBVSxDQUFDLG1CQUFtQixDQUFDLElBQUksRUFBRSxLQUFJLENBQUMsV0FBVyxDQUFDLENBQUM7YUFDaEY7WUFDRCxLQUFJLENBQUMsdUJBQXVCLENBQUMsS0FBSSxDQUFDLFVBQVUsQ0FBQyxDQUFDOzs7Z0JBRTFDLGFBQWEsR0FBNkI7Z0JBQzVDLE1BQU0sRUFBRyxPQUFPLENBQUMsSUFBSTtnQkFDckIsT0FBTyxFQUFHLEtBQUksQ0FBQyxjQUFjO2dCQUM3QixJQUFJLEVBQUcsS0FBSSxDQUFDLGVBQWU7Z0JBQzNCLEtBQUssRUFBRSxFQUFFLE9BQU8sRUFBRSxLQUFLLEVBQUUsR0FBRyxFQUFDLEVBQUUsRUFBQztnQkFDaEMsSUFBSSxFQUFFLEtBQUksQ0FBQyxVQUFVO2dCQUNyQixPQUFPLEVBQUUsS0FBSSxDQUFDLGNBQWMsQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDO2FBQ3BDO1lBQ0QsS0FBSSxDQUFDLGtCQUFrQixDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsQ0FBQztZQUM1QyxLQUFJLENBQUMsUUFBUSxFQUFFLENBQUM7UUFDbEIsQ0FBQyxFQUFBO1FBRUQsZ0JBQVc7OztRQUFHO1lBQ1osS0FBSSxDQUFDLGdCQUFnQixHQUFHLEtBQUksQ0FBQyxPQUFPLENBQUM7WUFDckMsNkNBQTZDO1lBRTdDLEtBQUksQ0FBQyxjQUFjLEdBQUcsS0FBSSxDQUFDLFlBQVksQ0FBQyxHQUFHOzs7O1lBQUMsVUFBQSxHQUFHLElBQUksT0FBQSxzQkFBSyxHQUFHLEVBQUUsRUFBVixDQUFVLEVBQUMsQ0FBQztZQUMvRCxLQUFJLENBQUMsZUFBZSxHQUFHLEtBQUksQ0FBQyxZQUFZLENBQUMsR0FBRzs7OztZQUFDLFVBQUEsR0FBRyxJQUFJLE9BQUEsc0JBQUssR0FBRyxFQUFFLEVBQVYsQ0FBVSxFQUFDLENBQUM7WUFDaEUsS0FBSSxDQUFDLFVBQVUsR0FBRyxLQUFJLENBQUMsRUFBRSxDQUFDLEtBQUssQ0FBQyxFQUFFLENBQUMsQ0FBQztZQUVwQyxJQUFJLEtBQUksQ0FBQyxhQUFhLEVBQUU7Z0JBQ3RCLEtBQUksQ0FBQyxPQUFPLEVBQUUsQ0FBQzthQUNoQjtpQkFBTTtnQkFDTCxLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksb0JBQU8sS0FBSSxDQUFDLElBQUksQ0FBQyxDQUFDO2dCQUN0QyxLQUFJLENBQUMsaUJBQWlCLEdBQUcsS0FBSSxDQUFDLGVBQWUsQ0FBQyxDQUFDLG9CQUFvQjtnQkFDbkUsS0FBSSxDQUFDLFVBQVUsQ0FBQyxTQUFTLEdBQUcsS0FBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDLGFBQWE7Z0JBQ3pELEtBQUksQ0FBQyxNQUFNLEdBQUcsSUFBSSxDQUFDO2dCQUNuQixLQUFJLENBQUMsV0FBVyxHQUFHLEtBQUksQ0FBQyxVQUFVLENBQUMsb0JBQW9CLENBQUMsS0FBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsQ0FBQztnQkFDOUUsS0FBSSxDQUFDLGdCQUFnQixDQUFDLEtBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLENBQUM7YUFDN0M7WUFFRCxJQUFJLEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxNQUFNLEtBQUssQ0FBQyxFQUFFO2dCQUN0QywwQkFBMEI7YUFDM0I7WUFDRCxJQUFJLEtBQUksQ0FBQyxjQUFjLENBQUMsS0FBSyxFQUFFLEtBQUssQ0FBQyxFQUFFO2dCQUNyQywwQkFBMEI7YUFDM0I7UUFDSCxDQUFDLEVBQUE7UUFFRCxZQUFPOzs7UUFBRztZQUNSLEtBQUksQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLEtBQUksQ0FBQyxhQUFhLENBQUMsQ0FBQyxTQUFTOzs7O1lBQUMsVUFBQyxRQUFRO2dCQUN6RCxLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksR0FBRyxRQUFRLENBQUMsU0FBUyxDQUFDLEtBQUksQ0FBQyxZQUFZLENBQUMsQ0FBQztnQkFDN0QsS0FBSSxDQUFDLFdBQVcsR0FBRyxLQUFJLENBQUMsVUFBVSxDQUFDLG9CQUFvQixDQUFDLEtBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLENBQUM7WUFDaEYsQ0FBQyxFQUFDLENBQUM7UUFDTCxDQUFDLEVBQUE7UUFFRCxXQUFNOzs7O1FBQUcsVUFBQyxJQUFJLElBQU8sQ0FBQyxFQUFBO1FBaUJ0QixnQkFBVzs7Ozs7UUFBRyxVQUFDLEtBQWEsRUFBRSxHQUFRO1lBQ3BDLElBQUcsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxLQUFJLENBQUMsWUFBWSxDQUFDLENBQUMsRUFBQztnQkFDM0IsT0FBTyxLQUFLLENBQUM7YUFDZDtZQUNELE9BQU8sSUFBSSxDQUFDO1FBQ2QsQ0FBQyxFQUFBO1FBRUQsYUFBUTs7OztRQUFHLFVBQUMsRUFBcUI7WUFBckIsbUJBQUEsRUFBQSxjQUFxQjtZQUMvQixVQUFVOzs7WUFBQzs7b0JBQ0wsT0FBTyxHQUFHLEtBQUksQ0FBQyxLQUFLLENBQUMsYUFBYSxDQUFDLGFBQWEsQ0FBQyxHQUFHLEdBQUMsRUFBRSxDQUFDO2dCQUM1RCxJQUFHLE9BQU87b0JBQ1IsS0FBSSxDQUFDLEtBQUssQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLEdBQUcsR0FBQyxFQUFFLENBQUMsQ0FBQyxLQUFLLEVBQUUsQ0FBQztZQUMzRCxDQUFDLEdBQUUsQ0FBQyxDQUFDLENBQUM7UUFDUixDQUFDLEVBQUE7UUFsaEJDLElBQUksQ0FBQyxRQUFRLEdBQUcsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxVQUFVLENBQUMsQ0FBQzs7WUFFdEQsR0FBRyxHQUFHLEVBQUU7O1lBQ1IsTUFBTSxHQUFHLEVBQUU7UUFDZixNQUFNLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLENBQUMsY0FBYyxDQUFDLGNBQWMsRUFBRSxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxDQUFDO1FBQ3pGLEdBQUcsR0FBRyxNQUFNLEdBQUcsR0FBRyxHQUFHLGlCQUFpQixDQUFDLE9BQU8sQ0FBQyxVQUFVLEVBQUUsbUJBQW1CLENBQUMsQ0FBQztRQUNoRixJQUFJLENBQUMsZ0JBQWdCLENBQUMsR0FBRyxHQUFHLEdBQUcsQ0FBQztRQUVoQyxHQUFHLEdBQUMsRUFBRSxDQUFBO1FBQ04sR0FBRyxHQUFHLE1BQU0sR0FBRyxHQUFHLEdBQUcsaUJBQWlCLENBQUMsT0FBTyxDQUFDLFVBQVUsRUFBRSxtQkFBbUIsQ0FBQyxDQUFDO1FBQ2hGLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLEdBQUcsR0FBRyxDQUFDO1FBRXBDLEdBQUcsR0FBRyxFQUFFLENBQUM7UUFDVCxNQUFNLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLENBQUMsY0FBYyxDQUFDLGNBQWMsRUFBRSxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxDQUFDO1FBQ3pGLEdBQUcsR0FBRyxNQUFNLEdBQUcsR0FBRyxHQUFHLGdCQUFnQixDQUFDLE9BQU8sQ0FBQyxVQUFVLEVBQUUsTUFBTSxDQUFDLENBQUM7UUFDbEUsSUFBSSxDQUFDLGVBQWUsQ0FBQyxHQUFHLEdBQUcsR0FBRyxDQUFDO1FBRS9CLEdBQUcsR0FBRyxFQUFFLENBQUM7UUFDVCxHQUFHLEdBQUcsTUFBTSxHQUFHLEdBQUcsR0FBRyxnQkFBZ0IsQ0FBQyxPQUFPLENBQUMsVUFBVSxFQUFFLEtBQUssQ0FBQyxDQUFDO1FBQ2pFLElBQUksQ0FBQyxxQkFBcUIsQ0FBQyxHQUFHLEdBQUcsR0FBRyxDQUFDO1FBRXJDLEdBQUcsR0FBRyxFQUFFLENBQUM7UUFDVCxNQUFNLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxTQUFTLENBQUMsY0FBYyxDQUFDLGNBQWMsRUFBRSxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxDQUFDO1FBQ3pGLEdBQUcsR0FBRyxNQUFNLEdBQUcsR0FBRyxHQUFHLGFBQWEsQ0FBQztRQUNuQyxJQUFJLENBQUMsZUFBZSxDQUFDLEdBQUcsR0FBRyxHQUFHLENBQUM7UUFDL0IsSUFBSSxDQUFDLGVBQWUsQ0FBQyxNQUFNLEdBQUcsSUFBSSxVQUFVLEVBQUU7YUFDM0MsR0FBRyxDQUFDLE9BQU8sRUFBRSxHQUFHLENBQUMsQ0FBQTtJQUN0QixDQUFDO0lBL0VELHNCQUNJLDJDQUFLOzs7O1FBRFQ7WUFFRSxPQUFPLElBQUksQ0FBQyxpQkFBaUIsQ0FBQztRQUNoQyxDQUFDOzs7OztRQUNELFVBQVUsS0FBSztZQUNiLElBQUksQ0FBQyxpQkFBaUIsR0FBRyxLQUFLLENBQUM7WUFDL0IsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDL0IsQ0FBQzs7O09BSkE7Ozs7SUE4RUQsMkNBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLFlBQVksR0FBRyxJQUFJLENBQUMsVUFBVSxDQUFDLENBQUMsU0FBUztRQUM5QyxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLGtDQUFrQztRQUN4RSxJQUFJLENBQUMsVUFBVSxDQUFDLElBQUksR0FBRyxFQUFFLENBQUM7UUFDMUIsSUFBSSxDQUFDLGNBQWMsR0FBRyxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxRQUFRLENBQUM7UUFDekQsSUFBSSxDQUFDLFlBQVksR0FBRyxJQUFJLENBQUMsYUFBYSxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQztRQUN6RCxJQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQztJQUM1QyxDQUFDOzs7O0lBRUQsa0RBQWU7OztJQUFmO1FBQ0UsSUFBSSxDQUFDLFVBQVUsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLFNBQVMsQ0FBQztRQUMzQyxJQUFJLENBQUMsVUFBVSxDQUFDLElBQUksR0FBRyxJQUFJLENBQUMsSUFBSSxDQUFDO0lBQ25DLENBQUM7SUFNRCxTQUFTOzs7Ozs7SUFDVCw4Q0FBVzs7Ozs7O0lBQVgsVUFBWSxXQUFtQjtRQUM3QixJQUFJLENBQUMsVUFBVSxDQUFDLE1BQU0sR0FBRyxXQUFXLENBQUMsSUFBSSxFQUFFLENBQUMsV0FBVyxFQUFFLENBQUM7SUFDNUQsQ0FBQzs7Ozs7O0lBTUQsMkNBQVE7Ozs7O0lBQVIsVUFBUyxPQUFZLEVBQUUsQ0FBUztRQUM5QixJQUFJLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQztRQUNYLElBQUksQ0FBQyxTQUFTLENBQUMsT0FBTyxDQUFDLENBQUM7SUFDMUIsQ0FBQzs7Ozs7SUFFRCw0Q0FBUzs7OztJQUFULFVBQVUsT0FBWTtRQUNwQixJQUFJLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQyxDQUFDO1FBQ1osSUFBSSxDQUFDLGdCQUFnQixHQUFHLENBQUMsQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsNkNBQVU7Ozs7SUFBVixVQUFXLElBQUk7O1lBQ1QsVUFBVSxHQUFHLENBQUMsU0FBUyxFQUFFLFVBQVUsRUFBRSxPQUFPLEVBQUUsT0FBTyxFQUFFLEtBQUssRUFBRSxNQUFNLEVBQUUsTUFBTSxFQUFFLFFBQVEsRUFBRSxXQUFXLEVBQUUsU0FBUyxFQUFFLFVBQVUsRUFBRSxVQUFVLENBQUM7O1lBQ3ZJLEdBQUcsR0FBRyxJQUFJLENBQUMsT0FBTyxFQUFFOztZQUNwQixVQUFVLEdBQUcsSUFBSSxDQUFDLFFBQVEsRUFBRTs7WUFDNUIsSUFBSSxHQUFHLElBQUksQ0FBQyxXQUFXLEVBQUU7UUFDN0IsT0FBTyxJQUFJLEdBQUcsR0FBRyxHQUFHLENBQUMsVUFBVSxHQUFHLENBQUMsQ0FBQyxHQUFHLEdBQUcsR0FBRyxHQUFHLENBQUM7SUFDbkQsQ0FBQzs7Ozs7SUFFRCwyQ0FBUTs7OztJQUFSLFVBQVMsT0FBWTtRQUNuQixLQUFLLElBQUksSUFBSSxJQUFJLE9BQU8sRUFBRTtZQUN4QixJQUFJLE9BQU8sQ0FBQyxJQUFJLENBQUMsWUFBWSxJQUFJLEVBQUU7Z0JBQ2pDLE9BQU8sQ0FBQyxJQUFJLENBQUMsR0FBRyxJQUFJLENBQUMsVUFBVSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFBO2FBQy9DO1NBQ0Y7UUFDRCxPQUFPLENBQUMsV0FBVyxDQUFDLEdBQUcsU0FBUyxDQUFDO1FBQ2pDLElBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDO0lBQzVCLENBQUM7Ozs7O0lBRUQsNkNBQVU7Ozs7SUFBVixVQUFXLE9BQVk7UUFFckIsd0RBQXdEO1FBQ3hELGtEQUFrRDtRQUNsRCxvR0FBb0c7UUFDcEcsTUFBTTtRQUVOLGdEQUFnRDtRQUVoRCwyRUFBMkU7UUFFM0UscUNBQXFDO1FBQ3JDLHdDQUF3QztRQUV4Qyw2REFBNkQ7UUFDN0QsMkVBQTJFO1FBQzNFLFdBQVc7UUFDWCw2RkFBNkY7UUFDN0YsTUFBTTtRQUVOLHNFQUFzRTtRQUV0RSxxQ0FBcUM7UUFFckMsNkRBQTZEO1FBQzdELDJFQUEyRTtRQUMzRSxXQUFXO1FBQ1gsdUZBQXVGO1FBQ3ZGLE1BQU07UUFDTixNQUFNO0lBQ1IsQ0FBQzs7Ozs7SUFFRCxrREFBZTs7OztJQUFmLFVBQWdCLGtCQUEwQjs7WUFDbEMsS0FBSyxHQUFXLElBQUksQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLGtCQUFrQixDQUFDO1FBQzNELElBQUksS0FBSyxLQUFLLENBQUMsQ0FBQyxFQUFFO1lBQ2hCLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLEtBQUssRUFBRSxDQUFDLENBQUMsQ0FBQztZQUMzQixJQUFJLENBQUMsVUFBVSxDQUFDLElBQUksR0FBRyxJQUFJLENBQUMsSUFBSSxDQUFDO1NBQ2xDO0lBQ0gsQ0FBQztJQUVELDhCQUE4Qjs7Ozs7O0lBQzlCLDRDQUFTOzs7Ozs7SUFBVCxVQUFVLEdBQUc7UUFDWCxJQUFJLENBQUMsZ0JBQWdCLEdBQUcsR0FBRyxDQUFDLEVBQUUsQ0FBQztJQUNqQyxDQUFDOzs7OztJQUVELDZDQUFVOzs7O0lBQVYsVUFBVyxHQUFRO1FBQ2pCLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxJQUFJLENBQUMsT0FBTyxDQUFDO1FBQ3JDLElBQUksQ0FBQyxjQUFjLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQztRQUMzQyxJQUFJLENBQUMsVUFBVSxHQUFHLElBQUksQ0FBQyxFQUFFLENBQUMsS0FBSyxDQUFDLEVBQUUsQ0FBQyxDQUFDO1FBQ3BDLElBQUksSUFBSSxDQUFDLGFBQWEsRUFBRTtZQUN0QixJQUFJLENBQUMsT0FBTyxFQUFFLENBQUM7U0FDaEI7YUFBTTtZQUNMLElBQUksQ0FBQyxJQUFJLEdBQUcsR0FBRyxDQUFDO1lBQ2hCLElBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxvQkFBTyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7WUFDdEMsSUFBSSxDQUFDLGlCQUFpQixHQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsQ0FBQyxvQkFBb0I7WUFDbkUsSUFBSSxDQUFDLE1BQU0sR0FBRyxJQUFJLENBQUM7WUFDbkIsSUFBSSxDQUFDLFdBQVcsR0FBRyxJQUFJLENBQUMsVUFBVSxDQUFDLG9CQUFvQixDQUFDLElBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLENBQUM7U0FDL0U7UUFDRCxJQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQyxjQUFjLENBQUMsR0FBRzs7OztRQUFDLFVBQUEsR0FBRyxJQUFJLE9BQUEsc0JBQUssR0FBRyxFQUFFLEVBQVYsQ0FBVSxFQUFDLENBQUM7SUFDakUsQ0FBQzs7Ozs7SUFFRCxtREFBZ0I7Ozs7SUFBaEIsVUFBaUIsRUFBTztRQUN0QixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsRUFBRSxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsb0RBQWlCOzs7O0lBQWpCLFVBQWtCLEVBQU8sSUFBVSxDQUFDOzs7Ozs7SUEwSHBDLDJDQUFROzs7OztJQUFSLFVBQVMsQ0FBTyxFQUFFLEtBQVMsSUFBSSxDQUFDO0lBa0hoQyx5QkFBeUI7Ozs7Ozs7SUFDekIsbURBQWdCOzs7Ozs7O0lBQWhCLFVBQWlCLE1BQWMsRUFBRSxPQUFlO1FBQzlDLElBQUksQ0FBQyxTQUFTLENBQUMsa0JBQWtCLENBQUMsQ0FBQztJQUNyQyxDQUFDOzs7OztJQWtIRCwwREFBdUI7Ozs7SUFBdkIsVUFBd0IsU0FBb0I7UUFBNUMsaUJBYUM7UUFaRyxTQUFTLENBQUMsWUFBWSxDQUFDLFNBQVM7OztRQUFDOztnQkFDM0IsYUFBYSxHQUE2QjtnQkFDNUMsTUFBTSxFQUFHLE9BQU8sQ0FBQyxTQUFTO2dCQUMxQixPQUFPLEVBQUcsS0FBSSxDQUFDLGNBQWM7Z0JBQzdCLElBQUksRUFBRyxLQUFJLENBQUMsVUFBVSxDQUFDLFdBQVcsRUFBRTtnQkFDcEMsS0FBSyxFQUFFLEVBQUUsT0FBTyxFQUFFLEtBQUssRUFBRSxHQUFHLEVBQUMsRUFBRSxFQUFDO2dCQUNoQyxJQUFJLEVBQUUsS0FBSSxDQUFDLFVBQVU7Z0JBQ3JCLE9BQU8sRUFBRSxLQUFJLENBQUMsY0FBYyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7YUFDcEM7WUFDRCxLQUFJLENBQUMsa0JBQWtCLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxDQUFDO1lBQzVDLEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQyxDQUFDO1FBQzlDLENBQUMsRUFBQyxDQUFDO0lBQ1AsQ0FBQzs7Z0JBdG1CRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLHVCQUF1QjtvQkFDakMsa3dhQUEwQztvQkFFMUMsU0FBUyxFQUFFLENBQUMsZ0JBQWdCLEVBQUU7NEJBQzVCLE9BQU8sRUFBRSxpQkFBaUI7NEJBQzFCLFdBQVcsRUFBRSxVQUFVOzs7NEJBQUMsY0FBTSxPQUFBLHdCQUF3QixFQUF4QixDQUF3QixFQUFDOzRCQUN2RCxLQUFLLEVBQUUsSUFBSTt5QkFDWixDQUFDO29CQUNGLFVBQVUsRUFBRTt3QkFDVixPQUFPLENBQUMsY0FBYyxFQUFFOzRCQUN0QixLQUFLLENBQUMsV0FBVyxFQUFFLEtBQUssQ0FBQyxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUUsU0FBUyxFQUFFLEdBQUcsRUFBRSxDQUFDLENBQUM7NEJBQzVELEtBQUssQ0FBQyxVQUFVLEVBQUUsS0FBSyxDQUFDLEVBQUUsTUFBTSxFQUFFLEdBQUcsRUFBRSxDQUFDLENBQUM7NEJBQ3pDLFVBQVUsQ0FBQyx3QkFBd0IsRUFBRSxPQUFPLENBQUMsc0NBQXNDLENBQUMsQ0FBQzt5QkFDdEYsQ0FBQztxQkFDSDs7aUJBQ0Y7Ozs7Z0JBOUNnQyxXQUFXO2dCQUlELFNBQVM7Z0JBRTNDLGdCQUFnQjtnQkFMaEIsY0FBYztnQkFIZCx5QkFBeUI7Z0JBQ3pCLHlCQUF5QjtnQkFZekIsY0FBYztnQkFSNkMsVUFBVTtnQkFTckUsTUFBTTtnQkFDTixtQkFBbUI7Ozt1QkFtQ3pCLEtBQUs7MEJBQ0wsS0FBSztrQ0FDTCxLQUFLOzhCQUNMLEtBQUs7Z0NBQ0wsS0FBSztrQ0FDTCxLQUFLO2tDQUNMLEtBQUs7K0JBQ0wsS0FBSzs2QkFDTCxLQUFLOzBCQUNMLEtBQUs7Z0NBQ0wsS0FBSztnQ0FDTCxLQUFLOzhCQUNMLEtBQUs7Z0NBQ0wsS0FBSzt5Q0FDTCxLQUFLO2dDQUNMLEtBQUs7aUNBQ0wsS0FBSzttQ0FDTCxLQUFLO21DQUNMLEtBQUs7MkJBQ0wsS0FBSzsrQkFDTCxLQUFLO3lCQUdMLE1BQU07dUNBQ04sTUFBTTtxQ0FDTixNQUFNOzhCQUNOLE1BQU07d0JBR04sS0FBSzs0QkFTTCxTQUFTLFNBQUMsWUFBWSxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTt1QkFDekMsU0FBUyxTQUFDLE9BQU8sRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7O0lBOGpCdkMsK0JBQUM7Q0FBQSxBQXZuQkQsSUF1bkJDO1NBdG1CWSx3QkFBd0I7OztJQUNuQyx3Q0FBbUI7O0lBQ25CLDJDQUFxQjs7SUFDckIsbURBQXNEOztJQUN0RCwrQ0FBMEI7O0lBQzFCLGlEQUFpQzs7SUFDakMsbURBQWlDOztJQUNqQyxtREFBbUM7O0lBQ25DLGdEQUEyQjs7SUFDM0IsOENBQW9DOztJQUNwQywyQ0FBeUI7O0lBQ3pCLGlEQUFpQzs7SUFDakMsaURBQWlDOztJQUNqQywrQ0FBK0I7O0lBQy9CLGlEQUFpQzs7SUFDakMsMERBQXdDOztJQUN4QyxpREFBK0I7O0lBQy9CLGtEQUFnQzs7SUFDaEMsb0RBQWtDOztJQUNsQyxvREFBK0I7O0lBQy9CLDRDQUE2Qzs7SUFDN0MsZ0RBQThCOztJQUc5QiwwQ0FBMkM7O0lBQzNDLHdEQUF5RDs7SUFDekQsc0RBQXVEOztJQUN2RCwrQ0FBaUQ7O0lBWWpELDZDQUFvRTs7SUFDcEUsd0NBQXFEOztJQUVyRCw4Q0FBNkI7O0lBQzdCLG9EQUFrQzs7SUFDbEMsa0RBQXFEOztJQUNyRCw4Q0FBZ0I7O0lBQ2hCLHFEQUF1Qjs7SUFDdkIscUNBQVU7O0lBQ1YsMkNBQWE7O0lBQ2IsZ0RBQXNCOztJQUN0QixvREFBOEI7O0lBQzlCLG9EQUF5Qjs7SUFDekIsMkNBQWdCOztJQUNoQiw2Q0FBbUI7O0lBQ25CLG1EQUF1Qjs7SUFDdkIsMENBQWU7O0lBQ2YsOENBQTBDOztJQUMxQyw4Q0FBeUI7O0lBQ3pCLGtEQUEwQzs7SUFDMUMsaURBQXNCOztJQUN0QixvREFBOEM7O0lBQzlDLHdEQUFrRDs7SUFDbEQsbURBQTRDOztJQUM1Qyx5REFBa0Q7O0lBQ2xELDhDQUFrQjs7SUFDbEIsa0RBQTBCOztJQUMxQiw4Q0FBeUI7O0lBQ3pCLHFEQUF3RTs7SUFDeEUsOENBQW1COztJQUNuQixpREFBc0M7O0lBQ3RDLGdEQUFtRDs7SUFDbkQsK0NBQW1COztJQUNuQixnREFBb0I7O0lBQ3BCLGdEQUFvQjs7SUFDcEIsbURBQWtDOztJQUNsQyw0Q0FBZ0I7O0lBa0RoQiwwQ0FFQzs7SUFPRCwyREFFQzs7SUFpR0Qsb0RBQStCOztJQUUvQiwwQ0EyRUM7O0lBRUQsNkNBZ0NDOzs7OztJQUVELDJEQUtDOztJQUlELDJDQThHQzs7SUFPRCxrREFtQkM7O0lBRUQsNkNBcURDOztJQUVELCtDQXlCQzs7SUFFRCwyQ0FLQzs7SUFFRCwwQ0FBc0I7O0lBaUJ0QiwrQ0FLQzs7SUFFRCw0Q0FNQzs7Ozs7SUF2aEJXLHNDQUF1Qjs7SUFBRSwwQ0FBd0I7Ozs7O0lBQzNELDBDQUFnQzs7Ozs7SUFBRSxrREFBc0M7Ozs7O0lBQ3hFLDZEQUE0RDs7Ozs7SUFDNUQsMENBQXlDOzs7OztJQUFFLDhDQUFrQzs7Ozs7SUFDN0UseUNBQXdCOzs7OztJQUFFLDhDQUEyQjs7Ozs7SUFBRSx3REFBaUQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlIH0gZnJvbSAnLi8uLi9jb25maXJtYXRpb24tZGlhbG9nL2NvbmZpcm1hdGlvbi1kaWFsb2cuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBGb3JtR3JvdXAsIEZvcm1Db250cm9sLCBGb3JtQnVpbGRlciwgVmFsaWRhdG9ycywgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRUZpZWxkc1R5cGUsIElEYXRlUHJvcGVydGllcywgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzLCBJRHJvcGRvd25Qcm9wZXJ0aWVzLCBFTWV0aG9kLCBFQWN0aW9uLCBJQ2hlY2tib3hQcm9wZXJ0aWVzLCBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0LCBJQ29kZUxvb2t1cFByb3BlcnRpZXMgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYsIGZvcndhcmRSZWYsIEFmdGVyVmlld0luaXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0UGFnaW5hdG9yLCBNYXRUYWJsZURhdGFTb3VyY2UsIE1hdERpYWxvZywgTUFUX0RJQUxPR19EQVRBLCBNYXRTb3J0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBhbmltYXRlLCBzdGF0ZSwgc3R5bGUsIHRyYW5zaXRpb24sIHRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ3J1ZFRhYmxlU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IGJhc2VDb2Rlc1BhdGgsIFNlcnZpY2VSZXF1ZXN0LCBiYXNlR3JpZFN0YXRlUGF0aCwgYmFzZVJlc291cmNlUGF0aCwgYmFzZVVzZXJzUGF0aCB9IGZyb20gJy4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgQ29kZSwgRVVzZXJMb29rdXBPcHRpb25zIH0gZnJvbSAnLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IENydWRHcmlkSGVscGVyIH0gZnJvbSAnLi8uLi8uLi9oZWxwZXJzL2NydWQtZ3JpZC9jcnVkLWdyaWQtaGVscGVyJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi8uLi8uLi9oZWxwZXJzL2RhdGUvaGVscGVyJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuXHJcbmNvbnN0IFJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG59O1xyXG5cclxuY29uc3QgR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG59O1xyXG5cclxuY29uc3QgVXNlckdyaWRSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG59O1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWNydWQtdGFibGUnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jcnVkLXRhYmxlLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jcnVkLXRhYmxlLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbQ3J1ZFRhYmxlU2VydmljZSwge1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBBc3N1cmVDcnVkVGFibGVDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XSxcclxuICBhbmltYXRpb25zOiBbXHJcbiAgICB0cmlnZ2VyKCdkZXRhaWxFeHBhbmQnLCBbXHJcbiAgICAgIHN0YXRlKCdjb2xsYXBzZWQnLCBzdHlsZSh7IGhlaWdodDogJzBweCcsIG1pbkhlaWdodDogJzAnIH0pKSxcclxuICAgICAgc3RhdGUoJ2V4cGFuZGVkJywgc3R5bGUoeyBoZWlnaHQ6ICcqJyB9KSksXHJcbiAgICAgIHRyYW5zaXRpb24oJ2V4cGFuZGVkIDw9PiBjb2xsYXBzZWQnLCBhbmltYXRlKCcyMjVtcyBjdWJpYy1iZXppZXIoMC40LCAwLjAsIDAuMiwgMSknKSksXHJcbiAgICBdKSxcclxuICBdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgQXNzdXJlQ3J1ZFRhYmxlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciwgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQElucHV0KCkgZGF0YTogYW55O1xyXG4gIEBJbnB1dCgpIGNvbHVtbnM6IGFueVxyXG4gIEBJbnB1dCgpIGVkaXRhYmxlQ29sdW1uczogTGlzdDxJRmllbGRzQmFzZVByb3BlcnRpZXM+O1xyXG4gIEBJbnB1dCgpIGRhdGVDb2x1bW5zOiBhbnk7XHJcbiAgQElucHV0KCkgcmVxdWlyZWRGaWVsZDogc3RyaW5nW107XHJcbiAgQElucHV0KCkgYWxsb3dwYWdpbmF0aW9uID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcGFnZVNpemVPcHRpb25zOiBbc3RyaW5nXTtcclxuICBASW5wdXQoKSBub3RpZmljYXRpb246IGFueTtcclxuICBASW5wdXQoKSBzZWFyY2hhYmxlOiBib29sZWFuID0gdHJ1ZTtcclxuICBASW5wdXQoKSBtYXhDaGFyOiBudW1iZXI7XHJcbiAgQElucHV0KCkgc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZGVsZXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZWRpdFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNyZWF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGFsbG93c2VydmVyU2lkZVJlcXVlc3QgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0FkZFJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNFZGl0UmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0RlbGV0ZVJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgdW5pcXVlSWRlbnRpZmllciA9ICcnO1xyXG4gIEBJbnB1dCgpIHJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIEBJbnB1dCgpIGRhdGFOb2RlTmFtZTogc3RyaW5nO1xyXG5cclxuICAvL0NoaWxkIHRvIFBhcmVudFxyXG4gIEBPdXRwdXQoKSBhY3Rpb24gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgY3VzdG9tQ29sdW1uUmVuZGVyZXIgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgZm9ybUNvbnRyb2xVcGRhdGVyID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHN0YXRlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxDb2RlPigpO1xyXG4gIFxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBzdGF0ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLmRpc3RyaWJ1dGlvblZhbHVlO1xyXG4gIH1cclxuICBzZXQgc3RhdGUodmFsdWUpIHtcclxuICAgIHRoaXMuZGlzdHJpYnV0aW9uVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc3RhdGVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAVmlld0NoaWxkKE1hdFBhZ2luYXRvciwgeyBzdGF0aWM6IGZhbHNlIH0pIHBhZ2luYXRvcjogTWF0UGFnaW5hdG9yO1xyXG4gIEBWaWV3Q2hpbGQoTWF0U29ydCwgeyBzdGF0aWM6IGZhbHNlIH0pIHNvcnQ6IE1hdFNvcnQ7XHJcbiAgXHJcbiAgcHVibGljIGNsYWltc0Zvcm06IEZvcm1Hcm91cDtcclxuICBkaXNwbGF5ZWRDb2x1bW5zOiBzdHJpbmdbXSA9IG51bGw7XHJcbiAgZWRpdGFibGVGaWVsZHM6IExpc3Q8SUZpZWxkc0Jhc2VQcm9wZXJ0aWVzPiA9IExpc3QoKTtcclxuICBkYXRlRmllbGRzID0gW107XHJcbiAgcGFnaW5hdGlvbk9wdGlvbnMgPSBbXTtcclxuICBrOiBudW1iZXI7XHJcbiAgcm93RGF0YTogYW55O1xyXG4gIGlzU2VhcmNoYWJsZTogYm9vbGVhbjtcclxuICBzZWxlY3RlZFJvd0luZGV4OiBudW1iZXIgPSAtMTtcclxuICBtYXhDaGFyc0luQ29sdW1uOiBudW1iZXI7XHJcbiAgbWVzc2FnZTogc3RyaW5nO1xyXG4gIGlzRW5hYmxlZDogYm9vbGVhbjtcclxuICBleHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gIGxvYWRlZCA9IGZhbHNlO1xyXG4gIGRhdGFTb3VyY2UgPSBuZXcgTWF0VGFibGVEYXRhU291cmNlKG51bGwpO1xyXG4gIGZpZWxkc1R5cGUgPSBFRmllbGRzVHlwZTtcclxuICBnbG9iYWxSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBpc1VuU2F2ZWREYXRhID0gZmFsc2U7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSBHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gIHVzZXJHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IEdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFJlc291cmNlUmVxdWVzdDtcclxuICBsb29rdXBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0gUmVzb3VyY2VSZXF1ZXN0O1xyXG4gIGxvb2t1cE1vZGUgPSBNb2RlO1xyXG4gIEdyaWRNb2RlVmFsdWVzID0gR3JpZE1vZGU7XHJcbiAgbG9va3VwVHlwZSA9IEVMb29rdXBUeXBlO1xyXG4gIGRpc3RyaWJ1dGlvblZhbHVlOiBDb2RlID0geyBpZDogMCwgZGVzYzogJycsIHNob3J0Q29kZTogJycsIHRhYmxlOiAnJyB9O1xyXG4gIGlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICBvYmpEYXRhVG9FbWl0OiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0O1xyXG4gIGZpZWxkT3B0aW9uczogTGlzdDxJRmllbGRzQmFzZVByb3BlcnRpZXM+ID0gTGlzdCgpO1xyXG4gIHRhYmxlSGVpZ2h0OnN0cmluZztcclxuICBzYXZlSWNvbk5hbWU6c3RyaW5nO1xyXG4gIHVuaXF1ZUNvbHVtbjpzdHJpbmc7XHJcbiAgdXNlckdyaWRSZXF1ZXN0ID0gVXNlckdyaWRSZXF1ZXN0O1xyXG4gIHVzZXJOYW1lOnN0cmluZztcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBmYjogRm9ybUJ1aWxkZXIsIHB1YmxpYyBkaWFsb2c6IE1hdERpYWxvZyxcclxuICAgIHByaXZhdGUgaGVscGVyOiBDcnVkVGFibGVTZXJ2aWNlLCBwcml2YXRlIG1lc3NhZ2VTZXJ2aWNlOiBNZXNzYWdlU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlybWF0aW9uRGlhbG9nU2VydmljZTogQ29uZmlybWF0aW9uRGlhbG9nU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLCBwcml2YXRlIGNydWRIZWxwZXI6IENydWRHcmlkSGVscGVyLCBcclxuICAgIHByaXZhdGUgZWxSZWY6RWxlbWVudFJlZiwgcHJpdmF0ZSBkYXRlSGVscGVyIDogSGVscGVyLCBwcml2YXRlIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlOiBMb2NhbFN0b3JhZ2VTZXJ2aWNlKSB7XHJcbiAgICB0aGlzLnVzZXJOYW1lID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3VzZXJOYW1lJyk7XHJcblxyXG4gICAgbGV0IHVybCA9ICcnO1xyXG4gICAgbGV0IHNlcnZlciA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VHcmlkU3RhdGVQYXRoLnJlcGxhY2UoJ3tncmlkaWR9JywgJ2NvZGVsb29rdXB0ZXh0bmV3Jyk7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybD0nJ1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZUdyaWRTdGF0ZVBhdGgucmVwbGFjZSgne2dyaWRpZH0nLCAndXNlcmxvb2t1cHRleHRuZXcnKTtcclxuICAgIHRoaXMudXNlckdyaWRTdGF0ZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VSZXNvdXJjZVBhdGgucmVwbGFjZSgne3BhZ2VpZH0nLCAnOTExMicpO1xyXG4gICAgdGhpcy5yZXNvdXJjZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZVJlc291cmNlUGF0aC5yZXBsYWNlKCd7cGFnZWlkfScsICc1NTknKTtcclxuICAgIHRoaXMubG9va3VwUmVzb3VyY2VSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlVXNlcnNQYXRoO1xyXG4gICAgdGhpcy51c2VyR3JpZFJlcXVlc3QudXJsID0gdXJsO1xyXG4gICAgdGhpcy51c2VyR3JpZFJlcXVlc3QucGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKVxyXG4gICAgICAuc2V0KCdzdGFydCcsICcwJylcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pc1NlYXJjaGFibGUgPSB0aGlzLnNlYXJjaGFibGU7IC8vIHNlYXJjaFxyXG4gICAgdGhpcy5tYXhDaGFyc0luQ29sdW1uID0gdGhpcy5tYXhDaGFyOyAvLyBtYXhpbXVtIGNoYXJhdGN0ZXJzIGluIGEgY29sdW1uXHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFtdO1xyXG4gICAgdGhpcy5nbG9iYWxSZXNvdXJjZSA9IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2U7XHJcbiAgICB0aGlzLnNhdmVJY29uTmFtZSA9IHRoaXMuY3JlYXRlUmVxdWVzdCA/ICdzYXZlJyA6ICdkb25lJztcclxuICAgIHRoaXMudW5pcXVlQ29sdW1uID0gdGhpcy51bmlxdWVJZGVudGlmaWVyO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCkge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLnBhZ2luYXRvciA9IHRoaXMucGFnaW5hdG9yO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLnNvcnQgPSB0aGlzLnNvcnQ7XHJcbiAgfVxyXG5cclxuICByZWxvYWQgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmJpbmRPcHRpb25zKCk7XHJcbiAgfVxyXG5cclxuICAvLyBTZWFyY2hcclxuICBhcHBseUZpbHRlcihmaWx0ZXJWYWx1ZTogc3RyaW5nKSB7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZmlsdGVyID0gZmlsdGVyVmFsdWUudHJpbSgpLnRvTG93ZXJDYXNlKCk7XHJcbiAgfVxyXG5cclxuICBzZXREYXRhU291cmNlQXR0cmlidXRlcyA9ICgpID0+IHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5zb3J0ID0gdGhpcy5zb3J0O1xyXG4gIH1cclxuXHJcbiAgb3BlbkVkaXQocm93RGF0YTogYW55LCBpOiBudW1iZXIpIHtcclxuICAgIHRoaXMuayA9IGk7XHJcbiAgICB0aGlzLmhpZ2hsaWdodChyb3dEYXRhKTtcclxuICB9XHJcblxyXG4gIGNsb3NlRWRpdChyb3dEYXRhOiBhbnkpIHtcclxuICAgIHRoaXMuayA9IC0xO1xyXG4gICAgdGhpcy5zZWxlY3RlZFJvd0luZGV4ID0gLTE7XHJcbiAgfVxyXG5cclxuICBmb3JtYXREYXRlKGRhdGUpIHtcclxuICAgIHZhciBtb250aE5hbWVzID0gW1wiSmFudWFyeVwiLCBcIkZlYnJ1YXJ5XCIsIFwiTWFyY2hcIiwgXCJBcHJpbFwiLCBcIk1heVwiLCBcIkp1bmVcIiwgXCJKdWx5XCIsIFwiQXVndXN0XCIsIFwiU2VwdGVtYmVyXCIsIFwiT2N0b2JlclwiLCBcIk5vdmVtYmVyXCIsIFwiRGVjZW1iZXJcIl07XHJcbiAgICB2YXIgZGF5ID0gZGF0ZS5nZXREYXRlKCk7XHJcbiAgICB2YXIgbW9udGhJbmRleCA9IGRhdGUuZ2V0TW9udGgoKTtcclxuICAgIHZhciB5ZWFyID0gZGF0ZS5nZXRGdWxsWWVhcigpO1xyXG4gICAgcmV0dXJuIHllYXIgKyAnLScgKyBbbW9udGhJbmRleCArIDFdICsgJy0nICsgZGF5O1xyXG4gIH1cclxuXHJcbiAgZG9uZUVkaXQocm93RGF0YTogYW55KSB7XHJcbiAgICBmb3IgKGxldCBwcm9wIGluIHJvd0RhdGEpIHtcclxuICAgICAgaWYgKHJvd0RhdGFbcHJvcF0gaW5zdGFuY2VvZiBEYXRlKSB7XHJcbiAgICAgICAgcm93RGF0YVtwcm9wXSA9IHRoaXMuZm9ybWF0RGF0ZShyb3dEYXRhW3Byb3BdKVxyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByb3dEYXRhW1wib3BlcmF0aW9uXCJdID0gJ3VwZGF0ZWQnO1xyXG4gICAgdGhpcy5hY3Rpb24uZW1pdChyb3dEYXRhKTtcclxuICB9XHJcblxyXG4gIG9wZW5EaWFsb2cocm93RGF0YTogYW55KTogdm9pZCB7XHJcblxyXG4gICAgLy8gY29uc3QgZGlhbG9nUmVmID0gdGhpcy5kaWFsb2cub3BlbihEaWFsb2dDb21wb25lbnQsIHtcclxuICAgIC8vICAgd2lkdGg6IHJvd0RhdGEgPT09ICdhZGQnID8gJzMwMHB4JyA6ICcyNTBweCcsXHJcbiAgICAvLyAgIGRhdGE6IHJvd0RhdGEgPT09ICdhZGQnID8geyAnY29sdW1ucyc6IHRoaXMuY29sdW1ucywgJ2RhdGVGaWVsZHMnOiB0aGlzLmRhdGVDb2x1bW5zIH0gOiByb3dEYXRhXHJcbiAgICAvLyB9KTtcclxuXHJcbiAgICAvLyBkaWFsb2dSZWYuYWZ0ZXJDbG9zZWQoKS5zdWJzY3JpYmUocmVzdWx0ID0+IHtcclxuXHJcbiAgICAvLyAgIGlmIChyZXN1bHQuZGF0YSAmJiByZXN1bHQuZGF0YS5vcGVyYXRpb24gPT09ICdkZWxldGVkJykgeyAvL2RvbmVEZWxldGVcclxuXHJcbiAgICAvLyAgICAgdGhpcy5hY3Rpb24uZW1pdChyZXN1bHQuZGF0YSk7XHJcbiAgICAvLyAgICAgdGhpcy5yZW1vdmVGcm9tQXJyYXkocmVzdWx0LmRhdGEpXHJcblxyXG4gICAgLy8gICAgIGlmICh0aGlzLm5vdGlmaWNhdGlvbiAmJiB0aGlzLm5vdGlmaWNhdGlvbi5sZW5ndGggPiAwKVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKHRoaXMubm90aWZpY2F0aW9uWzBdLCB0aGlzLm5vdGlmaWNhdGlvblsxXSk7XHJcbiAgICAvLyAgICAgZWxzZVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKCcnLCAnRGVsZXRlIGFjdGlvbiBjb21wbGV0ZWQhJyk7Ly8gZGVmYXVsdCBkZWxldGUgbm90aWZpY2F0aW9uXHJcbiAgICAvLyAgIH1cclxuXHJcbiAgICAvLyAgIGlmIChyZXN1bHQuZGF0YSAmJiByZXN1bHQuZGF0YS5vcGVyYXRpb24gPT09ICdhZGRlZCcpIHsgLy9kb25lQWRkXHJcblxyXG4gICAgLy8gICAgIHRoaXMuYWN0aW9uLmVtaXQocmVzdWx0LmRhdGEpO1xyXG5cclxuICAgIC8vICAgICBpZiAodGhpcy5ub3RpZmljYXRpb24gJiYgdGhpcy5ub3RpZmljYXRpb24ubGVuZ3RoID4gMClcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucyh0aGlzLm5vdGlmaWNhdGlvblswXSwgdGhpcy5ub3RpZmljYXRpb25bMV0pO1xyXG4gICAgLy8gICAgIGVsc2VcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucygnJywgJ0FkZCBhY3Rpb24gY29tcGxldGVkIScpOy8vIGRlZmF1bHQgYWRkIG5vdGlmaWNhdGlvblxyXG4gICAgLy8gICB9XHJcbiAgICAvLyB9KTtcclxuICB9XHJcblxyXG4gIHJlbW92ZUZyb21BcnJheShlbGVtZW50VG9CZURlbGV0ZWQ6IHN0cmluZykge1xyXG4gICAgY29uc3QgaW5kZXg6IG51bWJlciA9IHRoaXMuZGF0YS5pbmRleE9mKGVsZW1lbnRUb0JlRGVsZXRlZCk7XHJcbiAgICBpZiAoaW5kZXggIT09IC0xKSB7XHJcbiAgICAgIHRoaXMuZGF0YS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHRoaXMuZGF0YTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8vIEhpZ2hsaWdodCByb3cgb24gZWRpdCBjbGlja1xyXG4gIGhpZ2hsaWdodChyb3cpIHtcclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IHJvdy5pZDtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzcGxheWVkQ29sdW1ucyA9IHRoaXMuY29sdW1ucztcclxuICAgIHRoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmVkaXRhYmxlQ29sdW1ucztcclxuICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgaWYgKHRoaXMuc291cmNlUmVxdWVzdCkge1xyXG4gICAgICB0aGlzLmdldERhdGEoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZGF0YSA9IHZhbDtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4udGhpcy5kYXRhXTtcclxuICAgICAgdGhpcy5wYWdpbmF0aW9uT3B0aW9ucyA9IHRoaXMucGFnZVNpemVPcHRpb25zOyAvLyBwYWdlIHNpemUgb3B0aW9uc1xyXG4gICAgICB0aGlzLmxvYWRlZCA9IHRydWU7XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5maWVsZE9wdGlvbnMgPSB0aGlzLmVkaXRhYmxlRmllbGRzLm1hcChvYmogPT4gKHsuLi5vYmp9KSk7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQgeyB9XHJcblxyXG4gIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7IH1cclxuXHJcbiAgYWRkUm93ID0gKCkgPT4ge1xyXG4gICAgaWYgKHRoaXMuaXNBZGRSZXF1aXJlZCkge1xyXG4gICAgICBcclxuICAgICAgdGhpcy5pc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgICAgIGlmIChPYmplY3Qua2V5cyh0aGlzLmNsYWltc0Zvcm0uY29udHJvbHMpLmxlbmd0aCkge1xyXG4gICAgICAgIHJldHVybjtcclxuICAgICAgfVxyXG5cclxuICAgICAgbGV0IGNydWRGb3JtTW9kZWwgPSB7fTtcclxuICAgICAgY3J1ZEZvcm1Nb2RlbFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gXCJcIjtcclxuICAgICAgdGhpcy5jbGFpbXNGb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9uJyAmJiBjb2wudmlzaWJsZSAhPSBmYWxzZSkge1xyXG4gICAgICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpID09PSB0aGlzLnVuaXF1ZUlkZW50aWZpZXIudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC52YWx1ZVByb3BlcnR5XSA9IDA7XHJcbiAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woMCxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSA9ICcnO1xyXG4gICAgICAgICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuZHJvcGRvd24pIHtcclxuICAgICAgICAgICAgICBjcnVkRm9ybU1vZGVsWyhjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykudmlld1ZhbHVlXSA9ICcnO1xyXG4gICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS5vcHRpb25zLmxlbmd0aCA8IDEgPyAnJyA6ICAoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLm9wdGlvbnNbMF0udmFsdWUsXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICAgIFxyXG4gICAgICAgICAgICAgIGlmKChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykuaXNBcHBseUNoYW5nZUV2ZW50KXtcclxuICAgICAgICAgICAgICAgIGNvbnN0IGNvbnRyb2wgPSBjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcztcclxuICAgICAgICAgICAgICAgIGNvbnN0IGZvcm1Db250cm9sVXBkYXRlciA9IHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmdldChjb2wubmFtZSkudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoZGF0YSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICAgICAgICAgICAgICBmb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5DSEFOR0UsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhIDogZGF0YSwgY29udHJvbDogY29udHJvbCwgZm9ybSA6IHRoaXMuY2xhaW1zRm9ybSB9KTtcclxuICAgICAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIH1lbHNlIGlmKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNoZWNrYm94KXtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKChjb2wgYXMgSUNoZWNrYm94UHJvcGVydGllcykuY2hlY2tlZCxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgIH1lbHNlIGlmKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNvZGVMb29rdXAgfHwgY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUudXNlckxvb2t1cCl7XHJcbiAgICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFtjb2wubmFtZV0gPSB7fTtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKGNydWRGb3JtTW9kZWxbY29sLm5hbWVdLFxyXG4gICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuXHJcbiAgICAgICAgICAgICAgaWYoKGNvbCBhcyBJQ29kZUxvb2t1cFByb3BlcnRpZXMpLmlzQXBwbHlDaGFuZ2VFdmVudCl7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBjb250cm9sID0gY29sIGFzIElDb2RlTG9va3VwUHJvcGVydGllcztcclxuICAgICAgICAgICAgICAgIGNvbnN0IGZvcm1Db250cm9sVXBkYXRlciA9IHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmdldChjb2wubmFtZSkudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoZGF0YSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICAgICAgICAgICAgICBmb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5DSEFOR0UsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhIDogZGF0YSwgY29udHJvbDogY29udHJvbCwgZm9ybSA6IHRoaXMuY2xhaW1zRm9ybSB9KTtcclxuICAgICAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIH1lbHNle1xyXG4gICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woJycsXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy5yZWdpc3RlckZvcm1WYWx1ZUNoYW5nZSh0aGlzLmNsYWltc0Zvcm0pO1xyXG4gICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgIGRhdGEudW5zaGlmdChjcnVkRm9ybU1vZGVsKTtcclxuXHJcbiAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gY3J1ZEZvcm1Nb2RlbDtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodCh0cnVlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICAgICAgY29uc3QgZGF0YVRvRW1pdCA6IElGb3JtVXBkYXRlRXZlbnRGb3JtYXQgPSB7XHJcbiAgICAgICAgYWN0aW9uIDogRUFjdGlvbi5PTkxPQUQsXHJcbiAgICAgICAgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVGaWVsZHMsXHJcbiAgICAgICAgZGF0YSA6IHRoaXMuZGF0YVNvdXJjZS5kYXRhLFxyXG4gICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6XCJcIn0sXHJcbiAgICAgICAgZm9ybSA6dGhpcy5jbGFpbXNGb3JtLFxyXG4gICAgICAgIGNvbnRyb2w6IHRoaXMuZWRpdGFibGVGaWVsZHMuZ2V0KDApXHJcbiAgICAgIH07XHJcbiAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoZGF0YVRvRW1pdCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnNldEZvY3VzKCk7XHJcbiAgfVxyXG4gIFxyXG4gIGRlbGV0ZVJvdyA9IChyb3cpID0+IHtcclxuICAgIGlmKHRoaXMuZGVsZXRlUmVxdWVzdCl7XHJcbiAgICAgIGNvbnN0IG9wdGlvbnMgPSB7XHJcbiAgICAgICAgdGl0bGU6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuZGVsZXRlVGl0bGUsXHJcbiAgICAgICAgbWVzc2FnZTogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtRGVsZXRlTXNnLFxyXG4gICAgICAgIGNhbmNlbFRleHQ6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuY2FuY2VsQnV0dG9uVGV4dCxcclxuICAgICAgICBjb25maXJtVGV4dDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtVGl0bGVcclxuICAgICAgfTtcclxuICAgICAgdGhpcy5jb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLmNvbmZpcm0ob3B0aW9ucyk7XHJcbiAgICAgIHRoaXMuY29uZmlybWF0aW9uRGlhbG9nU2VydmljZS5jb25maXJtZWQoKS5zdWJzY3JpYmUoY29uZmlybWVkID0+IHtcclxuICAgICAgICBpZiAoY29uZmlybWVkKSB7XHJcbiAgICAgICAgICB0aGlzLmhlbHBlci5kZWxldGVEYXRhKHRoaXMuZGVsZXRlUmVxdWVzdCwgdGhpcy51bmlxdWVJZGVudGlmaWVyLCByb3cpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgICAgaWYocmVzcG9uc2UgPT0gdHJ1ZSl7XHJcbiAgICAgICAgICAgICAgdGhpcy5yZW1vdmVSb3dGcm9tRGF0YVNvdXJjZShyb3cpO1xyXG4gICAgICAgICAgICAgIHRoaXMuZGF0YSA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgICAgICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5TdWNjZXNzKHRoaXMucmVzb3VyY2UuZGVsZXRlU3VjY2Vzcyk7XHJcbiAgICAgICAgICAgICAgdGhpcy5zZXRGb2N1cygnc2VhcmNoSW5wdXQnKTtcclxuICAgICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihyZXNwb25zZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgdGhpcy5yZW1vdmVSb3dGcm9tRGF0YVNvdXJjZShyb3cpO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgLy8gQWZ0ZXIgRGVsZXRlIEV2ZW50IEVtaXR0ZXJcclxuICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5ERUxFVEUsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhIDogcm93fSk7XHJcbiAgICAgIHRoaXMuc2V0Rm9jdXMoJ3NlYXJjaElucHV0Jyk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHJlbW92ZVJvd0Zyb21EYXRhU291cmNlID0gKHJvdykgPT4ge1xyXG4gICAgY29uc3QgaW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZGF0YS5pbmRleE9mKHJvdyk7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZShlOkV2ZW50LCB2YWx1ZTphbnkpeyAgfVxyXG5cclxuICByb3dzYXZlID0gKHJvdykgPT4ge1xyXG4gICAgaWYgKHRoaXMuY2xhaW1zRm9ybS5pbnZhbGlkKSB7XHJcbiAgICAgIE9iamVjdC52YWx1ZXModGhpcy5jbGFpbXNGb3JtLmNvbnRyb2xzKS5mb3JFYWNoKGNvbnRyb2wgPT4ge1xyXG4gICAgICAgIGlmKGNvbnRyb2wuZXJyb3JzICYmIGNvbnRyb2wuZXJyb3JzLnJlcXVpcmVkKVxyXG4gICAgICAgICAgY29udHJvbC5tYXJrQXNUb3VjaGVkKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICAvLyBCZWZvciBTYXZlIEV2ZW50IEVtaXR0ZXJcclxuICAgIGxldCBvYmpEYXRhVG9FbWl0IDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdDtcclxuICAgIG9iakRhdGFUb0VtaXQgID0ge1xyXG4gICAgICBhY3Rpb24gOiBFQWN0aW9uLkJFRk9SRVNBVkUsIFxyXG4gICAgICBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgXHJcbiAgICAgIGRhdGEgOiB0aGlzLmRhdGFTb3VyY2UuZGF0YSxcclxuICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzpcIlwifSxcclxuICAgICAgZm9ybSA6dGhpcy5jbGFpbXNGb3JtLFxyXG4gICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlRmllbGRzLmdldCgwKVxyXG4gICAgfTsgXHJcblxyXG4gICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgIGlmKCFvYmpEYXRhVG9FbWl0LmVycm9yLmlzRXJyb3Ipe1xyXG4gICAgICBpZighdGhpcy5pc0VkaXRGb3JtKXtcclxuICAgICAgICBjb25zdCBtaW5VbmlxdWVJZGVudGlmaWVyID0gTWF0aC5taW4uYXBwbHkobnVsbCwgdGhpcy5kYXRhU291cmNlLmRhdGEubWFwKChkYXRhKT0+IGRhdGFbdGhpcy51bmlxdWVJZGVudGlmaWVyXSkpO1xyXG4gICAgICAgIGlmKG1pblVuaXF1ZUlkZW50aWZpZXIgPCAwKXtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPSBtaW5VbmlxdWVJZGVudGlmaWVyIC0gMTtcclxuICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPSAtMTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9uJyAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpICE9IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpICYmIGNvbC52aXNpYmxlICE9IGZhbHNlKSB7XHJcbiAgICAgICAgICBsZXQgcm93ID0gdGhpcy5jbGFpbXNGb3JtLmdldFJhd1ZhbHVlKCk7XHJcbiAgICAgICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5kcm9wZG93bikge1xyXG4gICAgICAgICAgICBsZXQgZHJvcGRvd25GaWVsZFByb3AgPSAoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpO1xyXG4gICAgICAgICAgICBsZXQgZmlsdGVyZWRSZWNvcmQgPSAoZHJvcGRvd25GaWVsZFByb3Aub3B0aW9ucyBhcyBBcnJheTx7IGxhYmVsOiAnJywgdmFsdWU6ICcnLCBpY29uU3JjOiAnJyB9PikuZmlsdGVyKG9wdGlvbiA9PiB7IHJldHVybiBvcHRpb24udmFsdWUgPT0gcm93W2Ryb3Bkb3duRmllbGRQcm9wLm5hbWVdIH0pO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtkcm9wZG93bkZpZWxkUHJvcC52aWV3VmFsdWVdID0gZmlsdGVyZWRSZWNvcmQubGVuZ3RoID4gMCA/IGZpbHRlcmVkUmVjb3JkWzBdLmxhYmVsIDogJyc7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2Ryb3Bkb3duRmllbGRQcm9wLnZhbHVlUHJvcGVydHldID0gcm93W2Ryb3Bkb3duRmllbGRQcm9wLnZhbHVlUHJvcGVydHldO1xyXG4gICAgICAgICAgfWVsc2UgaWYoY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5jb2RlTG9va3VwKXtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gcm93W2NvbC5uYW1lXTtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLmxhYmVsXSA9IHJvd1tjb2wubmFtZV0uc2hvcnRDb2RlICsgXCIgXCIgKyByb3dbY29sLm5hbWVdLmRlc2M7XHJcbiAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLnVzZXJMb29rdXApe1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdID0gcm93W2NvbC5uYW1lXS5uYW1lO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wudmFsdWVQcm9wZXJ0eV0gPSByb3dbY29sLm5hbWVdLmlkO1xyXG4gICAgICAgICAgfWVsc2UgaWYoY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5keGNEYXRlKXtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gdGhpcy5kYXRlSGVscGVyLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHJvd1tjb2wubmFtZV0sIChjb2wgYXMgSURhdGVQcm9wZXJ0aWVzKS5mb3JtYXQpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgXHJcbiAgICAgIHRoaXMuY3VzdG9tQ29sdW1uUmVuZGVyZXIuZW1pdCh0aGlzLmV4cGFuZGVkRWxlbWVudCk7XHJcbiAgICAgIGxldCBzZXJ2ZXJSZXF1ZXN0OiBJUmVxdWVzdCA9IHVuZGVmaW5lZDtcclxuICAgICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgICBpZiAodGhpcy5zZWxlY3RlZFJvd0luZGV4ID4gLTEpIHtcclxuICAgICAgICBzZXJ2ZXJSZXF1ZXN0ID0gdGhpcy5lZGl0UmVxdWVzdDtcclxuICAgICAgICBkYXRhW3RoaXMuc2VsZWN0ZWRSb3dJbmRleF0gPSB0aGlzLmV4cGFuZGVkRWxlbWVudDtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICBzZXJ2ZXJSZXF1ZXN0ID0gdGhpcy5jcmVhdGVSZXF1ZXN0O1xyXG4gICAgICB9XHJcblxyXG4gICAgICBpZiAoc2VydmVyUmVxdWVzdCAhPSBudWxsICYmIHRoaXMuZXhwYW5kZWRFbGVtZW50KSB7XHJcbiAgICAgICAgbGV0IHNlbGVjdGVkUm93SW5kZXggPSB0aGlzLnNlbGVjdGVkUm93SW5kZXg7IFxyXG4gICAgICAgIHRoaXMuaGVscGVyLnNhdmVEYXRhKHNlcnZlclJlcXVlc3QsIHRoaXMuZXhwYW5kZWRFbGVtZW50KS5zdWJzY3JpYmUoXHJcbiAgICAgICAgICAocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgICAgaWYgKHJlc3BvbnNlID09IHRydWUpIHtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0ubWFya0FzUHJpc3RpbmUoKTtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0ubWFya0FzVW50b3VjaGVkKCk7XHJcblxyXG4gICAgICAgICAgICAgIGlmIChzZWxlY3RlZFJvd0luZGV4ID4gLTEpXHJcbiAgICAgICAgICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IGRhdGE7XHJcbiAgICAgICAgICAgICAgZWxzZSB0aGlzLmdldERhdGEoKTtcclxuXHJcbiAgICAgICAgICAgICAgc2VsZWN0ZWRSb3dJbmRleCA9IC0xO1xyXG4gICAgICAgICAgICAgIC8vIEFmdGVyIHNhdmUgRXZlbnQgRW1pdHRlclxyXG4gICAgICAgICAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoe2FjdGlvbiA6IEVBY3Rpb24uQURELCBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YSA6IHRoaXMuZXhwYW5kZWRFbGVtZW50fSk7XHJcbiAgICAgICAgICAgICAgdGhpcy5zZXRGb2N1cygnc2VhcmNoSW5wdXQnKTtcclxuICAgICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihyZXNwb25zZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0sXHJcbiAgICAgICAgICAoZXJyKSA9PiB7XHJcbiAgICAgICAgICAgIGxldCBkYXRhRGVmID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgICAgICAgZGF0YURlZi5zcGxpY2UoMCwgMSk7XHJcbiAgICAgICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFEZWZdO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICk7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKGRhdGEpO1xyXG4gICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gZGF0YTtcclxuICAgICAgICAvLyBBZnRlciBzYXZlIEV2ZW50IEVtaXR0ZXJcclxuICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHthY3Rpb24gOiBFQWN0aW9uLkFERCwgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVGaWVsZHMsIGRhdGEgOiB0aGlzLmV4cGFuZGVkRWxlbWVudH0pO1xyXG4gICAgICAgIHRoaXMuc2V0Rm9jdXMoJ3NlYXJjaElucHV0Jyk7XHJcbiAgICAgICAgLy8gRm9yIHNhdmUgYW5kIGNvbnRpbnVlIGZ1dHVyZSBpbXBsZW1lbnRhdGlvblxyXG4gICAgICAgIC8vdGhpcy5hZGRSb3coKTtcclxuICAgICAgfVxyXG4gICAgICAvLyBmb3IgU2F2ZVxyXG4gICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgfWVsc2V7XHJcbiAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3Iob2JqRGF0YVRvRW1pdC5lcnJvci5tc2cpO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIC8vIFVJIHRvYXN0IG5vdGlmaWNhdGlvbnNcclxuICBVSV9ub3RpZmljYXRpb25zKHN0YXR1czogc3RyaW5nLCBtZXNzYWdlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuY2xvc2VFZGl0KCdVSV9ub3RpZmljYXRpb25zJyk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUV4cGFuZFJvdyA9IChyb3cpID0+IHtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgaWYgKCF0aGlzLmlzRWRpdEZvcm0pIHtcclxuICAgICAgbGV0IGRhdGFEZWYgPSBbLi4udGhpcy5kYXRhU291cmNlLmRhdGFdO1xyXG4gICAgICBjb25zdCByb3dJZCA9IHJvd1t0aGlzLnVuaXF1ZUlkZW50aWZpZXJdO1xyXG4gICAgICBsZXQgaW5kZXggPSAtMTtcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBkYXRhRGVmLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgaWYgKGRhdGFEZWZbaV1bdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9PT0gcm93SWQpIHtcclxuICAgICAgICAgIGluZGV4ID0gaTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBkYXRhRGVmLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFEZWZdO1xyXG4gICAgfWVsc2V7XHJcbiAgICAgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVGb3JtSGVpZ2h0KGZhbHNlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICB9XHJcblxyXG4gIGV4cGFuZFJvdyA9IChpbmRleCwgcm93KSA9PiB7XHJcbiAgICBpZiAoT2JqZWN0LmtleXModGhpcy5jbGFpbXNGb3JtLmNvbnRyb2xzKS5sZW5ndGgpIHtcclxuICAgICAgbGV0IGRhdGFEZWYgPSBbLi4udGhpcy5kYXRhU291cmNlLmRhdGFdO1xyXG4gICAgICBkYXRhRGVmLnNwbGljZSgwLCAxKTtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YURlZl07XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzRWRpdEZvcm0gPSB0cnVlO1xyXG4gICAgdGhpcy5zZWxlY3RlZFJvd0luZGV4ID0gdGhpcy5kYXRhU291cmNlLmZpbHRlcmVkRGF0YS5pbmRleE9mKHJvdyk7XHJcbiAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IHRoaXMuZXhwYW5kZWRFbGVtZW50ID09PSByb3cgPyBudWxsIDogcm93O1xyXG4gICAgdGhpcy5jbGFpbXNGb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICBpZiAoISh0aGlzLmV4cGFuZGVkRWxlbWVudCA9PT0gbnVsbCkpIHtcclxuICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2wodGhpcy51bmlxdWVJZGVudGlmaWVyLCBuZXcgRm9ybUNvbnRyb2wocm93W3RoaXMudW5pcXVlSWRlbnRpZmllcl0pKTtcclxuXHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9uJyAgJiYgY29sLnZpc2libGUgIT0gZmFsc2UpIHtcclxuICAgICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSA9PT0gdGhpcy51bmlxdWVJZGVudGlmaWVyLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLnZhbHVlUHJvcGVydHldID0gMDtcclxuICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgaWYoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuY29kZUxvb2t1cCAmJiAhKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSBpbnN0YW5jZW9mIE9iamVjdCkpe1xyXG4gICAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHsgaWQ6IHBhcnNlSW50KHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSksIHNob3J0Q29kZTogXCJcIiwgZGVzYzogdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLmxhYmVsXSwgY29kZVRhYmxlOiBcIlwiLCByZWxhdGVkU2hvcnRDb2RlOiBcIlwiIH0gO1xyXG4gICAgICAgICAgICB9ZWxzZVxyXG4gICAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXTtcclxuXHJcbiAgICAgICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5kcm9wZG93bikge1xyXG4gICAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50Wyhjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykudmlld1ZhbHVlXSA9IHRoaXMuZXhwYW5kZWRFbGVtZW50Wyhjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykudmlld1ZhbHVlXTtcclxuICAgICAgICAgICAgfVxyXG5cclxuICAgICAgICAgICAgaWYoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuZHhjRGF0ZSl7XHJcbiAgICAgICAgICAgICAgbGV0IGRhdGUgPSB0aGlzLmRhdGVIZWxwZXIuY29udmVydERhdGVUb1VzZXJGb3JtYXQobmV3IERhdGUodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdKSk7XHJcbiAgICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbChkYXRlLChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZUZvcm1IZWlnaHQodHJ1ZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKHRoaXMuY2xhaW1zRm9ybSk7XHJcbiAgICAvLyBFZGl0IEV2ZW50IGRpc3BhdGNoZXJcclxuICAgIGxldCBvYmpEYXRhVG9FbWl0IDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdCAgPSB7XHJcbiAgICAgIGFjdGlvbiA6IEVBY3Rpb24uRURJVCwgXHJcbiAgICAgIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBcclxuICAgICAgZGF0YSA6IHRoaXMuZXhwYW5kZWRFbGVtZW50LCBcclxuICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzpcIlwifSxcclxuICAgICAgZm9ybSA6dGhpcy5jbGFpbXNGb3JtLFxyXG4gICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlRmllbGRzLmdldCgwKVxyXG4gICAgfTsgXHJcbiAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KG9iakRhdGFUb0VtaXQpO1xyXG4gICAgdGhpcy5zZXRGb2N1cygpO1xyXG4gIH1cclxuXHJcbiAgYmluZE9wdGlvbnMgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmRpc3BsYXllZENvbHVtbnMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICAvL3RoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmVkaXRhYmxlQ29sdW1ucztcclxuICAgIFxyXG4gICAgdGhpcy5lZGl0YWJsZUZpZWxkcyA9IHRoaXMuZmllbGRPcHRpb25zLm1hcChvYmogPT4gKHsuLi5vYmp9KSk7XHJcbiAgICB0aGlzLmVkaXRhYmxlQ29sdW1ucyA9IHRoaXMuZmllbGRPcHRpb25zLm1hcChvYmogPT4gKHsuLi5vYmp9KSk7XHJcbiAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuXHJcbiAgICBpZiAodGhpcy5zb3VyY2VSZXF1ZXN0KSB7XHJcbiAgICAgIHRoaXMuZ2V0RGF0YSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4udGhpcy5kYXRhXTtcclxuICAgICAgdGhpcy5wYWdpbmF0aW9uT3B0aW9ucyA9IHRoaXMucGFnZVNpemVPcHRpb25zOyAvLyBwYWdlIHNpemUgb3B0aW9uc1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7IC8vIHBhZ2luYXRpb25cclxuICAgICAgdGhpcy5sb2FkZWQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAodGhpcy5kaXNwbGF5ZWRDb2x1bW5zLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAvLy8vIGZ1dHVyZSBJbXBsZW1lbnRhdGlvblxyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuZWRpdGFibGVGaWVsZHMuY291bnQoKSA9PT0gMCkge1xyXG4gICAgICAvLy8vIGZ1dHVyZSBJbXBsZW1lbnRhdGlvblxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YSA9ICgpID0+IHtcclxuICAgIHRoaXMuaGVscGVyLmdldERhdGEodGhpcy5zb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gcmVzcG9uc2UuX2VtYmVkZGVkW3RoaXMuZGF0YU5vZGVOYW1lXTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIG9uQmx1ciA9IChkYXRhKSA9PiB7IH1cclxuXHJcbiAgcmVnaXN0ZXJGb3JtVmFsdWVDaGFuZ2UoZm9ybUdyb3VwOiBGb3JtR3JvdXApe1xyXG4gICAgICBmb3JtR3JvdXAudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoKSA9PiB7XHJcbiAgICAgICAgbGV0IG9iakRhdGFUb0VtaXQgOiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0ICA9IHtcclxuICAgICAgICAgIGFjdGlvbiA6IEVBY3Rpb24uRk9STURJUlRZLCBcclxuICAgICAgICAgIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBcclxuICAgICAgICAgIGRhdGEgOiB0aGlzLmNsYWltc0Zvcm0uZ2V0UmF3VmFsdWUoKSwgXHJcbiAgICAgICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOlwiXCJ9LFxyXG4gICAgICAgICAgZm9ybSA6dGhpcy5jbGFpbXNGb3JtLFxyXG4gICAgICAgICAgY29udHJvbDogdGhpcy5lZGl0YWJsZUZpZWxkcy5nZXQoMClcclxuICAgICAgICB9OyBcclxuICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KG9iakRhdGFUb0VtaXQpO1xyXG4gICAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgaXNUb1Nob3dSb3cgPSAoaW5kZXg6IG51bWJlciwgcm93OiBhbnkpID0+IHtcclxuICAgIGlmKCEocm93W3RoaXMudW5pcXVlQ29sdW1uXSkpe1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdHJ1ZTtcclxuICB9XHJcblxyXG4gIHNldEZvY3VzID0gKGlkOnN0cmluZyA9IFwic2F2ZUJ0blwiICkgPT4ge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIGxldCBlbGVtZW50ID0gdGhpcy5lbFJlZi5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJyMnK2lkKTtcclxuICAgICAgaWYoZWxlbWVudClcclxuICAgICAgICB0aGlzLmVsUmVmLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignIycraWQpLmZvY3VzKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==