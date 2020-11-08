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
            var objDataToEmit = {
                action: EAction.BEFORESAVE,
                columns: _this.editableFields,
                data: _this.claimsForm.getRawValue(),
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sc0RBQXNELENBQUM7QUFDakcsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFhLFdBQVcsRUFBRSxXQUFXLEVBQUUsVUFBVSxFQUF3QixpQkFBaUIsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzFILE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSwwQ0FBMEMsQ0FBQztBQUMxRSxPQUFPLEVBQVksV0FBVyxFQUErRCxPQUFPLEVBQUUsT0FBTyxFQUFzRSxNQUFNLDRDQUE0QyxDQUFDO0FBQ3RPLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsU0FBUyxFQUFFLFVBQVUsRUFBRSxVQUFVLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQ2pJLE9BQU8sRUFBRSxZQUFZLEVBQUUsa0JBQWtCLEVBQUUsU0FBUyxFQUFtQixPQUFPLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUMxRyxPQUFPLEVBQUUsT0FBTyxFQUFFLEtBQUssRUFBRSxLQUFLLEVBQUUsVUFBVSxFQUFFLE9BQU8sRUFBRSxNQUFNLHFCQUFxQixDQUFDO0FBQ2pGLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLDhDQUE4QyxDQUFDO0FBQ2hGLE9BQU8sRUFBRSxJQUFJLEVBQUUsTUFBTSxXQUFXLENBQUM7QUFDakMsT0FBTyxFQUFpQixjQUFjLEVBQUUsaUJBQWlCLEVBQUUsZ0JBQWdCLEVBQUUsYUFBYSxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDdEksT0FBTyxFQUFFLFVBQVUsRUFBRSxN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VyxzQ0FBdUI7O0lBQUUsMENBQXdCOzs7OztJQUMzRCwwQ0FBZ0M7Ozs7O0lBQUUsa0RBQXNDOzs7OztJQUN4RSw2REFBNEQ7Ozs7O0lBQzVELDBDQUF5Qzs7Ozs7SUFBRSw4Q0FBa0M7Ozs7O0lBQzdFLHlDQUF3Qjs7Ozs7SUFBRSw4Q0FBMkI7Ozs7O0lBQUUsd0RBQWlEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlybWF0aW9uRGlhbG9nU2VydmljZSB9IGZyb20gJy4vLi4vY29uZmlybWF0aW9uLWRpYWxvZy9jb25maXJtYXRpb24tZGlhbG9nLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRm9ybUdyb3VwLCBGb3JtQ29udHJvbCwgRm9ybUJ1aWxkZXIsIFZhbGlkYXRvcnMsIENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVGaWVsZHNUeXBlLCBJRGF0ZVByb3BlcnRpZXMsIElGaWVsZHNCYXNlUHJvcGVydGllcywgSURyb3Bkb3duUHJvcGVydGllcywgRU1ldGhvZCwgRUFjdGlvbiwgSUNoZWNrYm94UHJvcGVydGllcywgSUZvcm1VcGRhdGVFdmVudEZvcm1hdCwgSUNvZGVMb29rdXBQcm9wZXJ0aWVzIH0gZnJvbSAnLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBmb3J3YXJkUmVmLCBBZnRlclZpZXdJbml0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IE1hdFBhZ2luYXRvciwgTWF0VGFibGVEYXRhU291cmNlLCBNYXREaWFsb2csIE1BVF9ESUFMT0dfREFUQSwgTWF0U29ydCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuaW1wb3J0IHsgYW5pbWF0ZSwgc3RhdGUsIHN0eWxlLCB0cmFuc2l0aW9uLCB0cmlnZ2VyIH0gZnJvbSAnQGFuZ3VsYXIvYW5pbWF0aW9ucyc7XHJcbmltcG9ydCB7IENydWRUYWJsZVNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9jcnVkLXRhYmxlL2NydWQtdGFibGUuc2VydmljZSc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBiYXNlQ29kZXNQYXRoLCBTZXJ2aWNlUmVxdWVzdCwgYmFzZUdyaWRTdGF0ZVBhdGgsIGJhc2VSZXNvdXJjZVBhdGgsIGJhc2VVc2Vyc1BhdGggfSBmcm9tICcuLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIENvZGUsIEVVc2VyTG9va3VwT3B0aW9ucyB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBDcnVkR3JpZEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9jcnVkLWdyaWQvY3J1ZC1ncmlkLWhlbHBlcic7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9kYXRlL2hlbHBlcic7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcblxyXG5jb25zdCBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcbmNvbnN0IEdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcbmNvbnN0IFVzZXJHcmlkUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVCxcclxufTtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1jcnVkLXRhYmxlJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW0NydWRUYWJsZVNlcnZpY2UsIHtcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gQXNzdXJlQ3J1ZFRhYmxlQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV0sXHJcbiAgYW5pbWF0aW9uczogW1xyXG4gICAgdHJpZ2dlcignZGV0YWlsRXhwYW5kJywgW1xyXG4gICAgICBzdGF0ZSgnY29sbGFwc2VkJywgc3R5bGUoeyBoZWlnaHQ6ICcwcHgnLCBtaW5IZWlnaHQ6ICcwJyB9KSksXHJcbiAgICAgIHN0YXRlKCdleHBhbmRlZCcsIHN0eWxlKHsgaGVpZ2h0OiAnKicgfSkpLFxyXG4gICAgICB0cmFuc2l0aW9uKCdleHBhbmRlZCA8PT4gY29sbGFwc2VkJywgYW5pbWF0ZSgnMjI1bXMgY3ViaWMtYmV6aWVyKDAuNCwgMC4wLCAwLjIsIDEpJykpLFxyXG4gICAgXSksXHJcbiAgXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIEFzc3VyZUNydWRUYWJsZUNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3IsIEFmdGVyVmlld0luaXQge1xyXG4gIEBJbnB1dCgpIGRhdGE6IGFueTtcclxuICBASW5wdXQoKSBjb2x1bW5zOiBhbnlcclxuICBASW5wdXQoKSBlZGl0YWJsZUNvbHVtbnM6IExpc3Q8SUZpZWxkc0Jhc2VQcm9wZXJ0aWVzPjtcclxuICBASW5wdXQoKSBkYXRlQ29sdW1uczogYW55O1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkRmllbGQ6IHN0cmluZ1tdO1xyXG4gIEBJbnB1dCgpIGFsbG93cGFnaW5hdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHBhZ2VTaXplT3B0aW9uczogW3N0cmluZ107XHJcbiAgQElucHV0KCkgbm90aWZpY2F0aW9uOiBhbnk7XHJcbiAgQElucHV0KCkgc2VhcmNoYWJsZTogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCkgbWF4Q2hhcjogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGRlbGV0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGVkaXRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBjcmVhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBhbGxvd3NlcnZlclNpZGVSZXF1ZXN0ID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNBZGRSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzRWRpdFJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNEZWxldGVSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHVuaXF1ZUlkZW50aWZpZXIgPSAnJztcclxuICBASW5wdXQoKSByZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBASW5wdXQoKSBkYXRhTm9kZU5hbWU6IHN0cmluZztcclxuXHJcbiAgLy9DaGlsZCB0byBQYXJlbnRcclxuICBAT3V0cHV0KCkgYWN0aW9uID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIGN1c3RvbUNvbHVtblJlbmRlcmVyID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIGZvcm1Db250cm9sVXBkYXRlciA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBzdGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Q29kZT4oKTtcclxuICBcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgc3RhdGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5kaXN0cmlidXRpb25WYWx1ZTtcclxuICB9XHJcbiAgc2V0IHN0YXRlKHZhbHVlKSB7XHJcbiAgICB0aGlzLmRpc3RyaWJ1dGlvblZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnN0YXRlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQFZpZXdDaGlsZChNYXRQYWdpbmF0b3IsIHsgc3RhdGljOiBmYWxzZSB9KSBwYWdpbmF0b3I6IE1hdFBhZ2luYXRvcjtcclxuICBAVmlld0NoaWxkKE1hdFNvcnQsIHsgc3RhdGljOiBmYWxzZSB9KSBzb3J0OiBNYXRTb3J0O1xyXG4gIFxyXG4gIHB1YmxpYyBjbGFpbXNGb3JtOiBGb3JtR3JvdXA7XHJcbiAgZGlzcGxheWVkQ29sdW1uczogc3RyaW5nW10gPSBudWxsO1xyXG4gIGVkaXRhYmxlRmllbGRzOiBMaXN0PElGaWVsZHNCYXNlUHJvcGVydGllcz4gPSBMaXN0KCk7XHJcbiAgZGF0ZUZpZWxkcyA9IFtdO1xyXG4gIHBhZ2luYXRpb25PcHRpb25zID0gW107XHJcbiAgazogbnVtYmVyO1xyXG4gIHJvd0RhdGE6IGFueTtcclxuICBpc1NlYXJjaGFibGU6IGJvb2xlYW47XHJcbiAgc2VsZWN0ZWRSb3dJbmRleDogbnVtYmVyID0gLTE7XHJcbiAgbWF4Q2hhcnNJbkNvbHVtbjogbnVtYmVyO1xyXG4gIG1lc3NhZ2U6IHN0cmluZztcclxuICBpc0VuYWJsZWQ6IGJvb2xlYW47XHJcbiAgZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICBsb2FkZWQgPSBmYWxzZTtcclxuICBkYXRhU291cmNlID0gbmV3IE1hdFRhYmxlRGF0YVNvdXJjZShudWxsKTtcclxuICBmaWVsZHNUeXBlID0gRUZpZWxkc1R5cGU7XHJcbiAgZ2xvYmFsUmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgaXNVblNhdmVkRGF0YSA9IGZhbHNlO1xyXG4gIGdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0gR3JpZFN0YXRlUmVxdWVzdDtcclxuICB1c2VyR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSBHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSBSZXNvdXJjZVJlcXVlc3Q7XHJcbiAgbG9va3VwUmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFJlc291cmNlUmVxdWVzdDtcclxuICBsb29rdXBNb2RlID0gTW9kZTtcclxuICBHcmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZTtcclxuICBkaXN0cmlidXRpb25WYWx1ZTogQ29kZSA9IHsgaWQ6IDAsIGRlc2M6ICcnLCBzaG9ydENvZGU6ICcnLCB0YWJsZTogJycgfTtcclxuICBpc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgb2JqRGF0YVRvRW1pdDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdDtcclxuICBmaWVsZE9wdGlvbnM6IExpc3Q8SUZpZWxkc0Jhc2VQcm9wZXJ0aWVzPiA9IExpc3QoKTtcclxuICB0YWJsZUhlaWdodDpzdHJpbmc7XHJcbiAgc2F2ZUljb25OYW1lOnN0cmluZztcclxuICB1bmlxdWVDb2x1bW46c3RyaW5nO1xyXG4gIHVzZXJHcmlkUmVxdWVzdCA9IFVzZXJHcmlkUmVxdWVzdDtcclxuICB1c2VyTmFtZTpzdHJpbmc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZmI6IEZvcm1CdWlsZGVyLCBwdWJsaWMgZGlhbG9nOiBNYXREaWFsb2csXHJcbiAgICBwcml2YXRlIGhlbHBlcjogQ3J1ZFRhYmxlU2VydmljZSwgcHJpdmF0ZSBtZXNzYWdlU2VydmljZTogTWVzc2FnZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2U6IENvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSwgcHJpdmF0ZSBjcnVkSGVscGVyOiBDcnVkR3JpZEhlbHBlciwgXHJcbiAgICBwcml2YXRlIGVsUmVmOkVsZW1lbnRSZWYsIHByaXZhdGUgZGF0ZUhlbHBlciA6IEhlbHBlciwgcHJpdmF0ZSBfbG9jYWxTdG9yYWdlU2VydmljZTogTG9jYWxTdG9yYWdlU2VydmljZSkge1xyXG4gICAgdGhpcy51c2VyTmFtZSA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCd1c2VyTmFtZScpO1xyXG5cclxuICAgIGxldCB1cmwgPSAnJztcclxuICAgIGxldCBzZXJ2ZXIgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlR3JpZFN0YXRlUGF0aC5yZXBsYWNlKCd7Z3JpZGlkfScsICdjb2RlbG9va3VwdGV4dG5ldycpO1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmw9JydcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VHcmlkU3RhdGVQYXRoLnJlcGxhY2UoJ3tncmlkaWR9JywgJ3VzZXJsb29rdXB0ZXh0bmV3Jyk7XHJcbiAgICB0aGlzLnVzZXJHcmlkU3RhdGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlUmVzb3VyY2VQYXRoLnJlcGxhY2UoJ3twYWdlaWR9JywgJzkxMTInKTtcclxuICAgIHRoaXMucmVzb3VyY2VSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VSZXNvdXJjZVBhdGgucmVwbGFjZSgne3BhZ2VpZH0nLCAnNTU5Jyk7XHJcbiAgICB0aGlzLmxvb2t1cFJlc291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZVVzZXJzUGF0aDtcclxuICAgIHRoaXMudXNlckdyaWRSZXF1ZXN0LnVybCA9IHVybDtcclxuICAgIHRoaXMudXNlckdyaWRSZXF1ZXN0LnBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKClcclxuICAgICAgLnNldCgnc3RhcnQnLCAnMCcpXHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaXNTZWFyY2hhYmxlID0gdGhpcy5zZWFyY2hhYmxlOyAvLyBzZWFyY2hcclxuICAgIHRoaXMubWF4Q2hhcnNJbkNvbHVtbiA9IHRoaXMubWF4Q2hhcjsgLy8gbWF4aW11bSBjaGFyYXRjdGVycyBpbiBhIGNvbHVtblxyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbXTtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgdGhpcy5zYXZlSWNvbk5hbWUgPSB0aGlzLmNyZWF0ZVJlcXVlc3QgPyAnc2F2ZScgOiAnZG9uZSc7XHJcbiAgICB0aGlzLnVuaXF1ZUNvbHVtbiA9IHRoaXMudW5pcXVlSWRlbnRpZmllcjtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5wYWdpbmF0b3IgPSB0aGlzLnBhZ2luYXRvcjtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5zb3J0ID0gdGhpcy5zb3J0O1xyXG4gIH1cclxuXHJcbiAgcmVsb2FkID0gKCkgPT4ge1xyXG4gICAgdGhpcy5iaW5kT3B0aW9ucygpO1xyXG4gIH1cclxuXHJcbiAgLy8gU2VhcmNoXHJcbiAgYXBwbHlGaWx0ZXIoZmlsdGVyVmFsdWU6IHN0cmluZykge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmZpbHRlciA9IGZpbHRlclZhbHVlLnRyaW0oKS50b0xvd2VyQ2FzZSgpO1xyXG4gIH1cclxuXHJcbiAgc2V0RGF0YVNvdXJjZUF0dHJpYnV0ZXMgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICB9XHJcblxyXG4gIG9wZW5FZGl0KHJvd0RhdGE6IGFueSwgaTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLmsgPSBpO1xyXG4gICAgdGhpcy5oaWdobGlnaHQocm93RGF0YSk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUVkaXQocm93RGF0YTogYW55KSB7XHJcbiAgICB0aGlzLmsgPSAtMTtcclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IC0xO1xyXG4gIH1cclxuXHJcbiAgZm9ybWF0RGF0ZShkYXRlKSB7XHJcbiAgICB2YXIgbW9udGhOYW1lcyA9IFtcIkphbnVhcnlcIiwgXCJGZWJydWFyeVwiLCBcIk1hcmNoXCIsIFwiQXByaWxcIiwgXCJNYXlcIiwgXCJKdW5lXCIsIFwiSnVseVwiLCBcIkF1Z3VzdFwiLCBcIlNlcHRlbWJlclwiLCBcIk9jdG9iZXJcIiwgXCJOb3ZlbWJlclwiLCBcIkRlY2VtYmVyXCJdO1xyXG4gICAgdmFyIGRheSA9IGRhdGUuZ2V0RGF0ZSgpO1xyXG4gICAgdmFyIG1vbnRoSW5kZXggPSBkYXRlLmdldE1vbnRoKCk7XHJcbiAgICB2YXIgeWVhciA9IGRhdGUuZ2V0RnVsbFllYXIoKTtcclxuICAgIHJldHVybiB5ZWFyICsgJy0nICsgW21vbnRoSW5kZXggKyAxXSArICctJyArIGRheTtcclxuICB9XHJcblxyXG4gIGRvbmVFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgZm9yIChsZXQgcHJvcCBpbiByb3dEYXRhKSB7XHJcbiAgICAgIGlmIChyb3dEYXRhW3Byb3BdIGluc3RhbmNlb2YgRGF0ZSkge1xyXG4gICAgICAgIHJvd0RhdGFbcHJvcF0gPSB0aGlzLmZvcm1hdERhdGUocm93RGF0YVtwcm9wXSlcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcm93RGF0YVtcIm9wZXJhdGlvblwiXSA9ICd1cGRhdGVkJztcclxuICAgIHRoaXMuYWN0aW9uLmVtaXQocm93RGF0YSk7XHJcbiAgfVxyXG5cclxuICBvcGVuRGlhbG9nKHJvd0RhdGE6IGFueSk6IHZvaWQge1xyXG5cclxuICAgIC8vIGNvbnN0IGRpYWxvZ1JlZiA9IHRoaXMuZGlhbG9nLm9wZW4oRGlhbG9nQ29tcG9uZW50LCB7XHJcbiAgICAvLyAgIHdpZHRoOiByb3dEYXRhID09PSAnYWRkJyA/ICczMDBweCcgOiAnMjUwcHgnLFxyXG4gICAgLy8gICBkYXRhOiByb3dEYXRhID09PSAnYWRkJyA/IHsgJ2NvbHVtbnMnOiB0aGlzLmNvbHVtbnMsICdkYXRlRmllbGRzJzogdGhpcy5kYXRlQ29sdW1ucyB9IDogcm93RGF0YVxyXG4gICAgLy8gfSk7XHJcblxyXG4gICAgLy8gZGlhbG9nUmVmLmFmdGVyQ2xvc2VkKCkuc3Vic2NyaWJlKHJlc3VsdCA9PiB7XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnZGVsZXRlZCcpIHsgLy9kb25lRGVsZXRlXHJcblxyXG4gICAgLy8gICAgIHRoaXMuYWN0aW9uLmVtaXQocmVzdWx0LmRhdGEpO1xyXG4gICAgLy8gICAgIHRoaXMucmVtb3ZlRnJvbUFycmF5KHJlc3VsdC5kYXRhKVxyXG5cclxuICAgIC8vICAgICBpZiAodGhpcy5ub3RpZmljYXRpb24gJiYgdGhpcy5ub3RpZmljYXRpb24ubGVuZ3RoID4gMClcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucyh0aGlzLm5vdGlmaWNhdGlvblswXSwgdGhpcy5ub3RpZmljYXRpb25bMV0pO1xyXG4gICAgLy8gICAgIGVsc2VcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucygnJywgJ0RlbGV0ZSBhY3Rpb24gY29tcGxldGVkIScpOy8vIGRlZmF1bHQgZGVsZXRlIG5vdGlmaWNhdGlvblxyXG4gICAgLy8gICB9XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnYWRkZWQnKSB7IC8vZG9uZUFkZFxyXG5cclxuICAgIC8vICAgICB0aGlzLmFjdGlvbi5lbWl0KHJlc3VsdC5kYXRhKTtcclxuXHJcbiAgICAvLyAgICAgaWYgKHRoaXMubm90aWZpY2F0aW9uICYmIHRoaXMubm90aWZpY2F0aW9uLmxlbmd0aCA+IDApXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnModGhpcy5ub3RpZmljYXRpb25bMF0sIHRoaXMubm90aWZpY2F0aW9uWzFdKTtcclxuICAgIC8vICAgICBlbHNlXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnMoJycsICdBZGQgYWN0aW9uIGNvbXBsZXRlZCEnKTsvLyBkZWZhdWx0IGFkZCBub3RpZmljYXRpb25cclxuICAgIC8vICAgfVxyXG4gICAgLy8gfSk7XHJcbiAgfVxyXG5cclxuICByZW1vdmVGcm9tQXJyYXkoZWxlbWVudFRvQmVEZWxldGVkOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IGluZGV4OiBudW1iZXIgPSB0aGlzLmRhdGEuaW5kZXhPZihlbGVtZW50VG9CZURlbGV0ZWQpO1xyXG4gICAgaWYgKGluZGV4ICE9PSAtMSkge1xyXG4gICAgICB0aGlzLmRhdGEuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSB0aGlzLmRhdGE7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvLyBIaWdobGlnaHQgcm93IG9uIGVkaXQgY2xpY2tcclxuICBoaWdobGlnaHQocm93KSB7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSByb3cuaWQ7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc3BsYXllZENvbHVtbnMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICB0aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5lZGl0YWJsZUNvbHVtbnM7XHJcbiAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICh0aGlzLnNvdXJjZVJlcXVlc3QpIHtcclxuICAgICAgdGhpcy5nZXREYXRhKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmRhdGEgPSB2YWw7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLnRoaXMuZGF0YV07XHJcbiAgICAgIHRoaXMucGFnaW5hdGlvbk9wdGlvbnMgPSB0aGlzLnBhZ2VTaXplT3B0aW9uczsgLy8gcGFnZSBzaXplIG9wdGlvbnNcclxuICAgICAgdGhpcy5sb2FkZWQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgIH1cclxuICAgIHRoaXMuZmllbGRPcHRpb25zID0gdGhpcy5lZGl0YWJsZUZpZWxkcy5tYXAob2JqID0+ICh7Li4ub2JqfSkpO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHsgfVxyXG5cclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9XHJcblxyXG4gIGFkZFJvdyA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLmlzQWRkUmVxdWlyZWQpIHtcclxuICAgICAgXHJcbiAgICAgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gICAgICBpZiAoT2JqZWN0LmtleXModGhpcy5jbGFpbXNGb3JtLmNvbnRyb2xzKS5sZW5ndGgpIHtcclxuICAgICAgICByZXR1cm47XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGxldCBjcnVkRm9ybU1vZGVsID0ge307XHJcbiAgICAgIGNydWRGb3JtTW9kZWxbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IFwiXCI7XHJcbiAgICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgJiYgY29sLnZpc2libGUgIT0gZmFsc2UpIHtcclxuICAgICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSA9PT0gdGhpcy51bmlxdWVJZGVudGlmaWVyLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFtjb2wudmFsdWVQcm9wZXJ0eV0gPSAwO1xyXG4gICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKDAsXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFtjb2wubmFtZV0gPSAnJztcclxuICAgICAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFsoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLnZpZXdWYWx1ZV0gPSAnJztcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykub3B0aW9ucy5sZW5ndGggPCAxID8gJycgOiAgKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS5vcHRpb25zWzBdLnZhbHVlLFxyXG4gICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgICAgICBcclxuICAgICAgICAgICAgICBpZigoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLmlzQXBwbHlDaGFuZ2VFdmVudCl7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBjb250cm9sID0gY29sIGFzIElEcm9wZG93blByb3BlcnRpZXM7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBmb3JtQ29udHJvbFVwZGF0ZXIgPSB0aGlzLmZvcm1Db250cm9sVXBkYXRlcjtcclxuICAgICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5nZXQoY29sLm5hbWUpLnZhbHVlQ2hhbmdlcy5zdWJzY3JpYmUoKGRhdGEpID0+IHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgICAgICAgICAgICAgZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoe2FjdGlvbiA6IEVBY3Rpb24uQ0hBTkdFLCBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YSA6IGRhdGEsIGNvbnRyb2w6IGNvbnRyb2wsIGZvcm0gOiB0aGlzLmNsYWltc0Zvcm0gfSk7XHJcbiAgICAgICAgICAgICAgICB9KTtcclxuICAgICAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5jaGVja2JveCl7XHJcbiAgICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgoY29sIGFzIElDaGVja2JveFByb3BlcnRpZXMpLmNoZWNrZWQsXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5jb2RlTG9va3VwIHx8IGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLnVzZXJMb29rdXApe1xyXG4gICAgICAgICAgICAgIGNydWRGb3JtTW9kZWxbY29sLm5hbWVdID0ge307XHJcbiAgICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbChjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcblxyXG4gICAgICAgICAgICAgIGlmKChjb2wgYXMgSUNvZGVMb29rdXBQcm9wZXJ0aWVzKS5pc0FwcGx5Q2hhbmdlRXZlbnQpe1xyXG4gICAgICAgICAgICAgICAgY29uc3QgY29udHJvbCA9IGNvbCBhcyBJQ29kZUxvb2t1cFByb3BlcnRpZXM7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBmb3JtQ29udHJvbFVwZGF0ZXIgPSB0aGlzLmZvcm1Db250cm9sVXBkYXRlcjtcclxuICAgICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5nZXQoY29sLm5hbWUpLnZhbHVlQ2hhbmdlcy5zdWJzY3JpYmUoKGRhdGEpID0+IHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgICAgICAgICAgICAgZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoe2FjdGlvbiA6IEVBY3Rpb24uQ0hBTkdFLCBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YSA6IGRhdGEsIGNvbnRyb2w6IGNvbnRyb2wsIGZvcm0gOiB0aGlzLmNsYWltc0Zvcm0gfSk7XHJcbiAgICAgICAgICAgICAgICB9KTtcclxuICAgICAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKCcnLFxyXG4gICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIHRoaXMucmVnaXN0ZXJGb3JtVmFsdWVDaGFuZ2UodGhpcy5jbGFpbXNGb3JtKTtcclxuICAgICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgICBkYXRhLnVuc2hpZnQoY3J1ZEZvcm1Nb2RlbCk7XHJcblxyXG4gICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IGNydWRGb3JtTW9kZWw7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFdO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZUZvcm1IZWlnaHQodHJ1ZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnNldEZvY3VzKCk7XHJcbiAgfVxyXG4gIFxyXG4gIGRlbGV0ZVJvdyA9IChyb3cpID0+IHtcclxuICAgIGlmKHRoaXMuZGVsZXRlUmVxdWVzdCl7XHJcbiAgICAgIGNvbnN0IG9wdGlvbnMgPSB7XHJcbiAgICAgICAgdGl0bGU6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuZGVsZXRlVGl0bGUsXHJcbiAgICAgICAgbWVzc2FnZTogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtRGVsZXRlTXNnLFxyXG4gICAgICAgIGNhbmNlbFRleHQ6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuY2FuY2VsQnV0dG9uVGV4dCxcclxuICAgICAgICBjb25maXJtVGV4dDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtVGl0bGVcclxuICAgICAgfTtcclxuICAgICAgdGhpcy5jb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLmNvbmZpcm0ob3B0aW9ucyk7XHJcbiAgICAgIHRoaXMuY29uZmlybWF0aW9uRGlhbG9nU2VydmljZS5jb25maXJtZWQoKS5zdWJzY3JpYmUoY29uZmlybWVkID0+IHtcclxuICAgICAgICBpZiAoY29uZmlybWVkKSB7XHJcbiAgICAgICAgICB0aGlzLmhlbHBlci5kZWxldGVEYXRhKHRoaXMuZGVsZXRlUmVxdWVzdCwgdGhpcy51bmlxdWVJZGVudGlmaWVyLCByb3cpLnN1YnNjcmliZSgocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgICAgaWYocmVzcG9uc2UgPT0gdHJ1ZSl7XHJcbiAgICAgICAgICAgICAgdGhpcy5yZW1vdmVSb3dGcm9tRGF0YVNvdXJjZShyb3cpO1xyXG4gICAgICAgICAgICAgIHRoaXMuZGF0YSA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgICAgICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5TdWNjZXNzKHRoaXMucmVzb3VyY2UuZGVsZXRlU3VjY2Vzcyk7XHJcbiAgICAgICAgICAgICAgdGhpcy5zZXRGb2N1cygnc2VhcmNoSW5wdXQnKTtcclxuICAgICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihyZXNwb25zZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgdGhpcy5yZW1vdmVSb3dGcm9tRGF0YVNvdXJjZShyb3cpO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgLy8gQWZ0ZXIgRGVsZXRlIEV2ZW50IEVtaXR0ZXJcclxuICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5ERUxFVEUsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhIDogcm93fSk7XHJcbiAgICAgIHRoaXMuc2V0Rm9jdXMoJ3NlYXJjaElucHV0Jyk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHJlbW92ZVJvd0Zyb21EYXRhU291cmNlID0gKHJvdykgPT4ge1xyXG4gICAgY29uc3QgaW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZGF0YS5pbmRleE9mKHJvdyk7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZShlOkV2ZW50LCB2YWx1ZTphbnkpeyAgfVxyXG5cclxuICByb3dzYXZlID0gKHJvdykgPT4ge1xyXG4gICAgaWYgKHRoaXMuY2xhaW1zRm9ybS5pbnZhbGlkKSB7XHJcbiAgICAgIE9iamVjdC52YWx1ZXModGhpcy5jbGFpbXNGb3JtLmNvbnRyb2xzKS5mb3JFYWNoKGNvbnRyb2wgPT4ge1xyXG4gICAgICAgIGlmKGNvbnRyb2wuZXJyb3JzICYmIGNvbnRyb2wuZXJyb3JzLnJlcXVpcmVkKVxyXG4gICAgICAgICAgY29udHJvbC5tYXJrQXNUb3VjaGVkKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICAvLyBCZWZvciBTYXZlIEV2ZW50IEVtaXR0ZXJcclxuICAgIGxldCBvYmpEYXRhVG9FbWl0IDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdCAgPSB7XHJcbiAgICAgIGFjdGlvbiA6IEVBY3Rpb24uQkVGT1JFU0FWRSwgXHJcbiAgICAgIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBcclxuICAgICAgZGF0YSA6IHRoaXMuY2xhaW1zRm9ybS5nZXRSYXdWYWx1ZSgpLCBcclxuICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzpcIlwifSxcclxuICAgICAgZm9ybSA6dGhpcy5jbGFpbXNGb3JtLFxyXG4gICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlRmllbGRzLmdldCgwKVxyXG4gICAgfTsgXHJcblxyXG4gICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgIGlmKCFvYmpEYXRhVG9FbWl0LmVycm9yLmlzRXJyb3Ipe1xyXG4gICAgICBpZighdGhpcy5pc0VkaXRGb3JtKXtcclxuICAgICAgICBjb25zdCBtaW5VbmlxdWVJZGVudGlmaWVyID0gTWF0aC5taW4uYXBwbHkobnVsbCwgdGhpcy5kYXRhU291cmNlLmRhdGEubWFwKChkYXRhKT0+IGRhdGFbdGhpcy51bmlxdWVJZGVudGlmaWVyXSkpO1xyXG4gICAgICAgIGlmKG1pblVuaXF1ZUlkZW50aWZpZXIgPCAwKXtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPSBtaW5VbmlxdWVJZGVudGlmaWVyIC0gMTtcclxuICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPSAtMTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9uJyAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpICE9IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpICYmIGNvbC52aXNpYmxlICE9IGZhbHNlKSB7XHJcbiAgICAgICAgICBsZXQgcm93ID0gdGhpcy5jbGFpbXNGb3JtLmdldFJhd1ZhbHVlKCk7XHJcbiAgICAgICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5kcm9wZG93bikge1xyXG4gICAgICAgICAgICBsZXQgZHJvcGRvd25GaWVsZFByb3AgPSAoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpO1xyXG4gICAgICAgICAgICBsZXQgZmlsdGVyZWRSZWNvcmQgPSAoZHJvcGRvd25GaWVsZFByb3Aub3B0aW9ucyBhcyBBcnJheTx7IGxhYmVsOiAnJywgdmFsdWU6ICcnLCBpY29uU3JjOiAnJyB9PikuZmlsdGVyKG9wdGlvbiA9PiB7IHJldHVybiBvcHRpb24udmFsdWUgPT0gcm93W2Ryb3Bkb3duRmllbGRQcm9wLm5hbWVdIH0pO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtkcm9wZG93bkZpZWxkUHJvcC52aWV3VmFsdWVdID0gZmlsdGVyZWRSZWNvcmQubGVuZ3RoID4gMCA/IGZpbHRlcmVkUmVjb3JkWzBdLmxhYmVsIDogJyc7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2Ryb3Bkb3duRmllbGRQcm9wLnZhbHVlUHJvcGVydHldID0gcm93W2Ryb3Bkb3duRmllbGRQcm9wLnZhbHVlUHJvcGVydHldO1xyXG4gICAgICAgICAgfWVsc2UgaWYoY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5jb2RlTG9va3VwKXtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gcm93W2NvbC5uYW1lXTtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLmxhYmVsXSA9IHJvd1tjb2wubmFtZV0uc2hvcnRDb2RlICsgXCIgXCIgKyByb3dbY29sLm5hbWVdLmRlc2M7XHJcbiAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLnVzZXJMb29rdXApe1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdID0gcm93W2NvbC5uYW1lXS5uYW1lO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wudmFsdWVQcm9wZXJ0eV0gPSByb3dbY29sLm5hbWVdLmlkO1xyXG4gICAgICAgICAgfWVsc2UgaWYoY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5keGNEYXRlKXtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gdGhpcy5kYXRlSGVscGVyLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHJvd1tjb2wubmFtZV0sIChjb2wgYXMgSURhdGVQcm9wZXJ0aWVzKS5mb3JtYXQpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgXHJcbiAgICAgIHRoaXMuY3VzdG9tQ29sdW1uUmVuZGVyZXIuZW1pdCh0aGlzLmV4cGFuZGVkRWxlbWVudCk7XHJcbiAgICAgIGxldCBzZXJ2ZXJSZXF1ZXN0OiBJUmVxdWVzdCA9IHVuZGVmaW5lZDtcclxuICAgICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgICBpZiAodGhpcy5zZWxlY3RlZFJvd0luZGV4ID4gLTEpIHtcclxuICAgICAgICBzZXJ2ZXJSZXF1ZXN0ID0gdGhpcy5lZGl0UmVxdWVzdDtcclxuICAgICAgICBkYXRhW3RoaXMuc2VsZWN0ZWRSb3dJbmRleF0gPSB0aGlzLmV4cGFuZGVkRWxlbWVudDtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICBzZXJ2ZXJSZXF1ZXN0ID0gdGhpcy5jcmVhdGVSZXF1ZXN0O1xyXG4gICAgICB9XHJcblxyXG4gICAgICBpZiAoc2VydmVyUmVxdWVzdCAhPSBudWxsICYmIHRoaXMuZXhwYW5kZWRFbGVtZW50KSB7XHJcbiAgICAgICAgbGV0IHNlbGVjdGVkUm93SW5kZXggPSB0aGlzLnNlbGVjdGVkUm93SW5kZXg7IFxyXG4gICAgICAgIHRoaXMuaGVscGVyLnNhdmVEYXRhKHNlcnZlclJlcXVlc3QsIHRoaXMuZXhwYW5kZWRFbGVtZW50KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgICAgICBpZiAocmVzcG9uc2UgPT0gdHJ1ZSkge1xyXG4gICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0ubWFya0FzUHJpc3RpbmUoKTtcclxuICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLm1hcmtBc1VudG91Y2hlZCgpO1xyXG5cclxuICAgICAgICAgICAgaWYgKHNlbGVjdGVkUm93SW5kZXggPiAtMSlcclxuICAgICAgICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IGRhdGE7XHJcbiAgICAgICAgICAgIGVsc2UgdGhpcy5nZXREYXRhKCk7XHJcblxyXG4gICAgICAgICAgICBzZWxlY3RlZFJvd0luZGV4ID0gLTE7XHJcbiAgICAgICAgICAgIC8vIEFmdGVyIHNhdmUgRXZlbnQgRW1pdHRlclxyXG4gICAgICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHthY3Rpb24gOiBFQWN0aW9uLkFERCwgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVGaWVsZHMsIGRhdGEgOiB0aGlzLmV4cGFuZGVkRWxlbWVudH0pO1xyXG4gICAgICAgICAgICB0aGlzLnNldEZvY3VzKCdzZWFyY2hJbnB1dCcpO1xyXG4gICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IocmVzcG9uc2UpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlcihkYXRhKTtcclxuICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IGRhdGE7XHJcbiAgICAgICAgLy8gQWZ0ZXIgc2F2ZSBFdmVudCBFbWl0dGVyXHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5BREQsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhIDogdGhpcy5leHBhbmRlZEVsZW1lbnR9KTtcclxuICAgICAgICB0aGlzLnNldEZvY3VzKCdzZWFyY2hJbnB1dCcpO1xyXG4gICAgICAgIC8vIEZvciBzYXZlIGFuZCBjb250aW51ZSBmdXR1cmUgaW1wbGVtZW50YXRpb25cclxuICAgICAgICAvL3RoaXMuYWRkUm93KCk7XHJcbiAgICAgIH1cclxuICAgICAgLy8gZm9yIFNhdmVcclxuICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gICAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIH1lbHNle1xyXG4gICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKG9iakRhdGFUb0VtaXQuZXJyb3IubXNnKTtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5pc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICAvLyBVSSB0b2FzdCBub3RpZmljYXRpb25zXHJcbiAgVUlfbm90aWZpY2F0aW9ucyhzdGF0dXM6IHN0cmluZywgbWVzc2FnZTogc3RyaW5nKSB7XHJcbiAgICB0aGlzLmNsb3NlRWRpdCgnVUlfbm90aWZpY2F0aW9ucycpO1xyXG4gIH1cclxuXHJcbiAgY2xvc2VFeHBhbmRSb3cgPSAocm93KSA9PiB7XHJcbiAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICghdGhpcy5pc0VkaXRGb3JtKSB7XHJcbiAgICAgIGxldCBkYXRhRGVmID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgY29uc3Qgcm93SWQgPSByb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXTtcclxuICAgICAgbGV0IGluZGV4ID0gLTE7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgZGF0YURlZi5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmIChkYXRhRGVmW2ldW3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPT09IHJvd0lkKSB7XHJcbiAgICAgICAgICBpbmRleCA9IGk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgZGF0YURlZi5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhRGVmXTtcclxuICAgIH1lbHNle1xyXG4gICAgICB0aGlzLmlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodChmYWxzZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcbiAgfVxyXG5cclxuICBleHBhbmRSb3cgPSAoaW5kZXgsIHJvdykgPT4ge1xyXG4gICAgaWYgKE9iamVjdC5rZXlzKHRoaXMuY2xhaW1zRm9ybS5jb250cm9scykubGVuZ3RoKSB7XHJcbiAgICAgIGxldCBkYXRhRGVmID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgZGF0YURlZi5zcGxpY2UoMCwgMSk7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFEZWZdO1xyXG4gICAgfVxyXG4gICAgdGhpcy5pc0VkaXRGb3JtID0gdHJ1ZTtcclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IHRoaXMuZGF0YVNvdXJjZS5maWx0ZXJlZERhdGEuaW5kZXhPZihyb3cpO1xyXG4gICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSB0aGlzLmV4cGFuZGVkRWxlbWVudCA9PT0gcm93ID8gbnVsbCA6IHJvdztcclxuICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgaWYgKCEodGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IG51bGwpKSB7XHJcbiAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKHRoaXMudW5pcXVlSWRlbnRpZmllciwgbmV3IEZvcm1Db250cm9sKHJvd1t0aGlzLnVuaXF1ZUlkZW50aWZpZXJdKSk7XHJcblxyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgICYmIGNvbC52aXNpYmxlICE9IGZhbHNlKSB7XHJcbiAgICAgICAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgPT09IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC52YWx1ZVByb3BlcnR5XSA9IDA7XHJcbiAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2wodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdLFxyXG4gICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGlmKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNvZGVMb29rdXAgJiYgISh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gaW5zdGFuY2VvZiBPYmplY3QpKXtcclxuICAgICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB7IGlkOiBwYXJzZUludCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0pLCBzaG9ydENvZGU6IFwiXCIsIGRlc2M6IHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0sIGNvZGVUYWJsZTogXCJcIiwgcmVsYXRlZFNob3J0Q29kZTogXCJcIiB9IDtcclxuICAgICAgICAgICAgfWVsc2VcclxuICAgICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV07XHJcblxyXG4gICAgICAgICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuZHJvcGRvd24pIHtcclxuICAgICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFsoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLnZpZXdWYWx1ZV0gPSB0aGlzLmV4cGFuZGVkRWxlbWVudFsoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLnZpZXdWYWx1ZV07XHJcbiAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIGlmKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmR4Y0RhdGUpe1xyXG4gICAgICAgICAgICAgIGxldCBkYXRlID0gdGhpcy5kYXRlSGVscGVyLmNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0KG5ldyBEYXRlKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSkpO1xyXG4gICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woZGF0ZSwoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgIH1lbHNle1xyXG4gICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2wodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdLFxyXG4gICAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVGb3JtSGVpZ2h0KHRydWUsIHRoaXMudGFibGVIZWlnaHQpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5yZWdpc3RlckZvcm1WYWx1ZUNoYW5nZSh0aGlzLmNsYWltc0Zvcm0pO1xyXG4gICAgLy8gRWRpdCBFdmVudCBkaXNwYXRjaGVyXHJcbiAgICBsZXQgb2JqRGF0YVRvRW1pdCA6IElGb3JtVXBkYXRlRXZlbnRGb3JtYXQgID0ge1xyXG4gICAgICBhY3Rpb24gOiBFQWN0aW9uLkVESVQsIFxyXG4gICAgICBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgXHJcbiAgICAgIGRhdGEgOiB0aGlzLmV4cGFuZGVkRWxlbWVudCwgXHJcbiAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6XCJcIn0sXHJcbiAgICAgIGZvcm0gOnRoaXMuY2xhaW1zRm9ybSxcclxuICAgICAgY29udHJvbDogdGhpcy5lZGl0YWJsZUZpZWxkcy5nZXQoMClcclxuICAgIH07IFxyXG4gICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgIHRoaXMuc2V0Rm9jdXMoKTtcclxuICB9XHJcblxyXG4gIGJpbmRPcHRpb25zID0gKCkgPT4ge1xyXG4gICAgdGhpcy5kaXNwbGF5ZWRDb2x1bW5zID0gdGhpcy5jb2x1bW5zO1xyXG4gICAgLy90aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5lZGl0YWJsZUNvbHVtbnM7XHJcbiAgICBcclxuICAgIHRoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmZpZWxkT3B0aW9ucy5tYXAob2JqID0+ICh7Li4ub2JqfSkpO1xyXG4gICAgdGhpcy5lZGl0YWJsZUNvbHVtbnMgPSB0aGlzLmZpZWxkT3B0aW9ucy5tYXAob2JqID0+ICh7Li4ub2JqfSkpO1xyXG4gICAgdGhpcy5jbGFpbXNGb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcblxyXG4gICAgaWYgKHRoaXMuc291cmNlUmVxdWVzdCkge1xyXG4gICAgICB0aGlzLmdldERhdGEoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLnRoaXMuZGF0YV07XHJcbiAgICAgIHRoaXMucGFnaW5hdGlvbk9wdGlvbnMgPSB0aGlzLnBhZ2VTaXplT3B0aW9uczsgLy8gcGFnZSBzaXplIG9wdGlvbnNcclxuICAgICAgdGhpcy5kYXRhU291cmNlLnBhZ2luYXRvciA9IHRoaXMucGFnaW5hdG9yOyAvLyBwYWdpbmF0aW9uXHJcbiAgICAgIHRoaXMubG9hZGVkID0gdHJ1ZTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKHRoaXMuZGlzcGxheWVkQ29sdW1ucy5sZW5ndGggPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICAgIGlmICh0aGlzLmVkaXRhYmxlRmllbGRzLmNvdW50KCkgPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmhlbHBlci5nZXREYXRhKHRoaXMuc291cmNlUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLmRhdGFOb2RlTmFtZV07XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZGF0YSkgPT4geyB9XHJcblxyXG4gIHJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKGZvcm1Hcm91cDogRm9ybUdyb3VwKXtcclxuICAgICAgZm9ybUdyb3VwLnZhbHVlQ2hhbmdlcy5zdWJzY3JpYmUoKCkgPT4ge1xyXG4gICAgICAgIGxldCBvYmpEYXRhVG9FbWl0IDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdCAgPSB7XHJcbiAgICAgICAgICBhY3Rpb24gOiBFQWN0aW9uLkZPUk1ESVJUWSwgXHJcbiAgICAgICAgICBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgXHJcbiAgICAgICAgICBkYXRhIDogdGhpcy5jbGFpbXNGb3JtLmdldFJhd1ZhbHVlKCksIFxyXG4gICAgICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzpcIlwifSxcclxuICAgICAgICAgIGZvcm0gOnRoaXMuY2xhaW1zRm9ybSxcclxuICAgICAgICAgIGNvbnRyb2w6IHRoaXMuZWRpdGFibGVGaWVsZHMuZ2V0KDApXHJcbiAgICAgICAgfTsgXHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICB9KTtcclxuICB9XHJcblxyXG4gIGlzVG9TaG93Um93ID0gKGluZGV4OiBudW1iZXIsIHJvdzogYW55KSA9PiB7XHJcbiAgICBpZighKHJvd1t0aGlzLnVuaXF1ZUNvbHVtbl0pKXtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHRydWU7XHJcbiAgfVxyXG5cclxuICBzZXRGb2N1cyA9IChpZDpzdHJpbmcgPSBcInNhdmVCdG5cIiApID0+IHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICBsZXQgZWxlbWVudCA9IHRoaXMuZWxSZWYubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCcjJytpZCk7XHJcbiAgICAgIGlmKGVsZW1lbnQpXHJcbiAgICAgICAgdGhpcy5lbFJlZi5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJyMnK2lkKS5mb2N1cygpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=