/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { ConfirmationDialogService } from './../confirmation-dialog/confirmation-dialog.service';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { FormGroup, FormControl, FormBuilder, Validators, NG_VALUE_ACCESSOR } from '@angular/forms';
import { MessageService } from './../../services/toaster/message.service';
import { EFieldsType, ViewMode, EMethod, EAction } from './../../models/startup/configuration.model';
import { Component, Input, Output, EventEmitter, ViewChild, ElementRef, forwardRef } from '@angular/core';
import { MatPaginator, MatTableDataSource, MatDialog, MatSort } from '@angular/material';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { CrudTableService } from '../../services/crud-table/crud-table.service';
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
var UserGridStateRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
var UserGridRequest = {
    url: '',
    methodtype: EMethod.GET,
};
/** @type {?} */
var OrghResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
var TreeSourceRequest = {
    url: '',
    methodtype: EMethod.GET,
    params: new HttpParams()
};
/** @type {?} */
var OrghGridStateRequest = {
    url: '',
    methodtype: EMethod.GET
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
        this.isPopupVisible = false;
        this.isEditRequired = false;
        this.isDeleteRequired = false;
        this.uniqueIdentifier = '';
        //Child to Parent
        this.action = new EventEmitter();
        this.customColumnRenderer = new EventEmitter();
        this.formControlUpdater = new EventEmitter();
        this.stateChange = new EventEmitter();
        this.displayedColumns = null;
        this.dateFields = [];
        this.paginationOptions = [];
        this.selectedRowIndex = -1;
        this.expandedElement = null;
        this.loaded = false;
        this.dataSource = new MatTableDataSource(null);
        this.fieldsType = EFieldsType;
        this.viewMode = ViewMode[ViewMode.TAB];
        this.isUnSavedData = false;
        this.gridStateRequest = GridStateRequest;
        this.userGridStateRequest = UserGridStateRequest;
        this.resourceRequest = ResourceRequest;
        this.lookupResourceRequest = ResourceRequest;
        this.lookupMode = Mode;
        this.GridModeValues = GridMode;
        this.lookupType = ELookupType;
        this.distributionValue = { id: 0, desc: '', shortCode: '', table: '' };
        this.isEditForm = false;
        this.showPopup = false;
        this.fieldOptions = [];
        this.userGridRequest = UserGridRequest;
        this.orghgridStateRequest = OrghGridStateRequest;
        this.treeSourceRequest = TreeSourceRequest;
        this.orghresourceRequest = OrghResourceRequest;
        this.columnsarray = [];
        this.editablefieldsArray = [];
        this.topNode = [{
                name: 'Organization Hierarchy',
                text: 'Organization Hierarchy',
                lastname: '3102016_PT21',
                ischild: '1',
                child_name: 'company',
                code: 'C',
                id: -20000,
                level: '1',
                children: [],
                icon: 'material-icons mdi mdi-file-tree icontree',
                state: { opened: true, disabled: true }
            }];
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
        this.onClosePopup = (/**
         * @return {?}
         */
        function () {
            _this.showPopup = !_this.showPopup;
            _this.expandedElement = null;
            _this.claimsForm = _this.fb.group({});
            _this.isEditForm = false;
            _this.suppgridForm = _this.fb.group({});
            _this.tableHeight = _this.crudHelper.calculateFormHeight(false, _this.tableHeight);
            _this.formControlUpdater.emit({ action: EAction.ONCLOSEPOPUP });
        });
        this.addRow = (/**
         * @return {?}
         */
        function () {
            if (_this.isPopupVisible) {
                _this.showPopup = true;
            }
            if (_this.isAddRequired) {
                if (Object.keys(_this.claimsForm.controls).length) {
                    return;
                }
                _this.isEditForm = false;
                _this.selectedRowIndex = -1;
                /** @type {?} */
                var crudFormModel_1 = {};
                crudFormModel_1[_this.uniqueIdentifier] = "";
                _this.claimsForm = _this.fb.group({});
                if (_this.editableColumns.viewmode != "TAB") {
                    _this.editableFields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    function (col) {
                        _this.addRowFields(col, crudFormModel_1);
                    }));
                }
                else {
                    _this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    function (col1) {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        function (col) {
                            _this.addRowFields(col, crudFormModel_1);
                        }));
                    }));
                }
                _this.registerFormValueChange(_this.claimsForm);
                /** @type {?} */
                var data = tslib_1.__spread(_this.dataSource.data);
                data.unshift(crudFormModel_1);
                _this.expandedElement = crudFormModel_1;
                _this.dataSource.data = tslib_1.__spread(data);
                _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
                /** @type {?} */
                var dataToEmit = void 0;
                _this.columnsarray = [];
                if (_this.editableColumns.viewmode === "TAB") {
                    _this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    function (col1) {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        function (col) {
                            _this.columnsarray.push(col);
                        }));
                    }));
                    dataToEmit = {
                        action: EAction.ONLOAD,
                        columns: _this.columnsarray,
                        data: _this.dataSource.data,
                        error: { isError: false, msg: "" },
                        form: _this.claimsForm,
                        control: _this.columnsarray[0]
                    };
                }
                else {
                    dataToEmit = {
                        action: EAction.ONLOAD,
                        columns: _this.editableFields,
                        data: _this.dataSource.data,
                        error: { isError: false, msg: "" },
                        form: _this.claimsForm,
                        control: _this.editableFields.get(0)
                    };
                }
                _this.formControlUpdater.emit(dataToEmit);
            }
            _this.suppgridForm = _this.claimsForm;
            _this.setFocus();
        });
        this.deleteRow = (/**
         * @param {?} row
         * @return {?}
         */
        function (row) {
            /** @type {?} */
            var options = {
                title: _this.config.configservice.Resource.confirmation,
                message: (_this.parentForm.dirty && _this.deleteRequest) ? _this.config.configservice.Resource.crudGridDeleteSaveMsg : _this.config.configservice.Resource.confirmDeleteMsg,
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
                    if (_this.deleteRequest) {
                        _this.helper.deleteData(_this.deleteRequest, _this.uniqueIdentifier, row).subscribe((/**
                         * @param {?} response
                         * @return {?}
                         */
                        function (response) {
                            if (response == true) {
                                _this.removeRowFromDataSource(row);
                                _this.data = tslib_1.__spread(_this.dataSource.data);
                                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                                if (_this.parentForm.dirty) {
                                    // After Delete Event Emitterv
                                    _this.formControlUpdater.emit({ action: EAction.DELETEANDSAVE, columns: _this.editableFields, data: row });
                                }
                                else {
                                    _this.messageService.Success(_this.resource.deleteSuccess);
                                }
                                _this.setFocus('searchInput');
                            }
                            else {
                                _this.messageService.Error(response);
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
                }
            }));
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
            _this.columnsarray = [];
            if (_this.editableColumns.viewmode === "TAB") {
                _this.editableFields.section.forEach((/**
                 * @param {?} col1
                 * @return {?}
                 */
                function (col1) {
                    col1.fields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    function (col) {
                        _this.columnsarray.push(col);
                    }));
                }));
                objDataToEmit = {
                    action: EAction.BEFORESAVE,
                    columns: _this.columnsarray,
                    data: _this.claimsForm.getRawValue(),
                    error: { isError: false, msg: "" },
                    form: _this.claimsForm,
                    control: _this.columnsarray[0]
                };
            }
            else {
                objDataToEmit = {
                    action: EAction.BEFORESAVE,
                    columns: _this.editableFields,
                    data: _this.dataSource.data,
                    error: { isError: false, msg: "" },
                    form: _this.claimsForm,
                    control: _this.editableFields.get(0)
                };
            }
            _this.formControlUpdater.emit(objDataToEmit);
            if (_this.claimsForm.invalid) {
                return false;
            }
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
                if (_this.editableColumns.viewmode != "TAB") {
                    _this.editableFields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    function (col) {
                        _this.rowSaveFields(col);
                    }));
                }
                else {
                    _this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    function (col1) {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        function (col) {
                            _this.rowSaveFields(col);
                        }));
                    }));
                }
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
                if (_this.dataNodeName === 'fieldlist') {
                    _this.expandedElement = serverRequest.body;
                }
                if (serverRequest != null && _this.expandedElement) {
                    /** @type {?} */
                    var selectedRowIndex_1 = _this.selectedRowIndex;
                    _this.helper.saveData(serverRequest, _this.expandedElement).subscribe((/**
                     * @param {?} response
                     * @return {?}
                     */
                    function (response) {
                        if (response || response == true || response.msgStatus.msgStatusCd === 'Success') {
                            _this.claimsForm.markAsPristine();
                            _this.claimsForm.markAsUntouched();
                            if (selectedRowIndex_1 > -1)
                                _this.dataSource.data = data_1;
                            else
                                _this.getData();
                            selectedRowIndex_1 = -1;
                            // After save Event Emitter
                            _this.formControlUpdater.emit({ action: EAction.ADD, columns: _this.editableFields, data: _this.expandedElement });
                            _this.showPopup = false;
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
                        _this.getData();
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
                _this.onChangeRegister(_this.dataSource.data);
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
            if (_this.isPopupVisible) {
                _this.showPopup = true;
            }
            if (Object.keys(_this.claimsForm.controls).length) {
                /** @type {?} */
                var dataDef = tslib_1.__spread(_this.dataSource.data);
                dataDef.splice(0, 1);
                _this.dataSource.data = tslib_1.__spread(dataDef);
            }
            _this.isEditForm = true;
            if (_this.dataNodeName === 'fieldlist') {
                row.selectedfieldType = row.fieldType.value;
                row.required = row.required == 'True' ? true : false;
                row.delete = row.delete == 'True' ? true : false;
                row.fasReportable = row.fasReportable == 'True' ? true : false;
            }
            _this.selectedRowIndex = _this.dataSource.filteredData.indexOf(row);
            _this.expandedElement = _this.expandedElement === row ? null : row;
            _this.claimsForm = _this.fb.group({});
            if (!(_this.expandedElement === null)) {
                _this.claimsForm.addControl(_this.uniqueIdentifier, new FormControl(row[_this.uniqueIdentifier]));
                if (_this.editableColumns.viewmode != "TAB") {
                    _this.editableFields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    function (col) {
                        _this.expandRowFields(col);
                    }));
                }
                else {
                    _this.editableFields.section.forEach((/**
                     * @param {?} col1
                     * @return {?}
                     */
                    function (col1) {
                        col1.fields.forEach((/**
                         * @param {?} col
                         * @return {?}
                         */
                        function (col) {
                            _this.expandRowFields(col);
                        }));
                    }));
                }
                _this.tableHeight = _this.crudHelper.calculateFormHeight(true, _this.tableHeight);
            }
            _this.registerFormValueChange(_this.claimsForm);
            // Edit Event dispatcher
            /** @type {?} */
            var objDataToEmit;
            _this.columnsarray = [];
            if (_this.editableColumns.viewmode === "TAB") {
                _this.editableFields.section.forEach((/**
                 * @param {?} col1
                 * @return {?}
                 */
                function (col1) {
                    col1.fields.forEach((/**
                     * @param {?} col
                     * @return {?}
                     */
                    function (col) {
                        _this.columnsarray.push(col);
                    }));
                }));
                objDataToEmit = {
                    action: EAction.EDIT,
                    columns: _this.columnsarray,
                    data: _this.expandedElement,
                    error: { isError: false, msg: "" },
                    form: _this.claimsForm,
                    control: _this.columnsarray[0]
                };
            }
            else {
                objDataToEmit = {
                    action: EAction.EDIT,
                    columns: _this.editableFields,
                    data: _this.expandedElement,
                    error: { isError: false, msg: "" },
                    form: _this.claimsForm,
                    control: _this.editableFields.get(0)
                };
            }
            _this.formControlUpdater.emit(objDataToEmit);
            _this.suppgridForm = _this.claimsForm;
            _this.setFocus();
        });
        this.bindOptions = (/**
         * @return {?}
         */
        function () {
            _this.displayedColumns = _this.columns;
            if (_this.editableFields.viewmode != _this.viewMode) {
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
            }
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
                if (_this.dataNodeName === 'fieldlist') {
                    _this.dataSource.data = response.fieldList._embedded.listrow;
                    _this.editablefieldsArray = response.fieldList._embedded.listrow;
                    _this.editablefieldsArray.forEach((/**
                     * @param {?} field
                     * @return {?}
                     */
                    function (field) {
                        field.selectedfieldType = field.fieldType.text;
                        field.SelectedfieldId = field.fieldType.value;
                    }));
                }
                else if (_this.dataNodeName === 'indexlist') {
                    _this.dataSource.data = response.indexList._embedded.listrow;
                }
                else {
                    _this.dataSource.data = response._embedded[_this.dataNodeName];
                }
                _this.tableHeight = _this.crudHelper.calculateTableHeight(_this.dataSource.data);
                _this.formControlUpdater.emit({ action: EAction.ONRENDER, data: _this.dataSource.data });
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
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseResourcePath.replace('{pageid}', '1018');
        this.orghresourceRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'orghierarchyGridNew');
        this.orghgridStateRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.ENTITYSERVER, this.config.configservice);
        url = server + '/organisationhierarchy';
        this.treeSourceRequest.url = url;
        /** @type {?} */
        var params = new HttpParams();
        params = params.append('format', 'ux');
        params = params.append('defaultlevel', 'DT');
        params = params.append('isfromlookup', 'true');
        this.treeSourceRequest.params = new HttpParams();
        this.treeSourceRequest.params = params;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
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
        this.filterPredicate();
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
        this.suppgridForm = this.fb.group({});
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
        if (this.editableColumns.viewmode != "TAB") {
            this.fieldOptions = this.editableFields.map((/**
             * @param {?} obj
             * @return {?}
             */
            function (obj) { return (tslib_1.__assign({}, obj)); }));
        }
        else {
            this.fieldOptions = this.editableFields.section.map((/**
             * @param {?} obj
             * @return {?}
             */
            function (obj) { return (tslib_1.__assign({}, obj)); }));
        }
    };
    /**
     * @return {?}
     */
    AssureCrudTableComponent.prototype.filterPredicate = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var columnNames = this.columns;
        this.dataSource.filterPredicate = (/**
         * @param {?} data
         * @param {?} filter
         * @return {?}
         */
        function (data, filter) {
            /** @type {?} */
            var filteredColumns = columnNames.reduce((/**
             * @param {?} obj
             * @param {?} key
             * @return {?}
             */
            function (obj, key) { obj[key] = data[key]; return obj; }), {});
            /** @type {?} */
            var dataList = (Object.values(filteredColumns)).filter((/**
             * @param {?} item
             * @return {?}
             */
            function (item) { return (item && (item.toString().toLowerCase().indexOf(filter.toLowerCase()) > -1)); }));
            return dataList.length > 0 ? true : false;
        });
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
        if (this.isPopupVisible && this.editableColumns.viewmode === "TAB") {
            this.columnsarray = [];
            this.editableFields.section.forEach((/**
             * @param {?} col1
             * @return {?}
             */
            function (col1) {
                col1.fields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                function (col) {
                    _this.columnsarray.push(col);
                }));
            }));
            formGroup.valueChanges.subscribe((/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var objDataToEmit = {
                    action: EAction.FORMDIRTY,
                    columns: _this.columnsarray,
                    data: _this.suppgridForm.getRawValue(),
                    error: { isError: false, msg: "" },
                    form: _this.suppgridForm,
                    control: _this.columnsarray[0]
                };
                _this.formControlUpdater.emit(objDataToEmit);
                _this.parentForm.markAsDirty();
            }));
        }
        else {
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
                _this.parentForm.markAsDirty();
            }));
        }
    };
    /**
     * @param {?} col
     * @return {?}
     */
    AssureCrudTableComponent.prototype.rowSaveFields = /**
     * @param {?} col
     * @return {?}
     */
    function (col) {
        var _this = this;
        if (col && col.name.toLowerCase() !== 'action' && col.name.toLowerCase() != this.uniqueIdentifier.toLowerCase()) {
            /** @type {?} */
            var row_1 = this.claimsForm.getRawValue();
            if (col.fieldType == EFieldsType.dropdown) {
                /** @type {?} */
                var dropdownFieldProp_1 = ((/** @type {?} */ (col)));
                /** @type {?} */
                var filteredRecord = ((/** @type {?} */ (dropdownFieldProp_1.options))).filter((/**
                 * @param {?} option
                 * @return {?}
                 */
                function (option) { return option.value == row_1[dropdownFieldProp_1.name]; }));
                this.expandedElement[col.name] = row_1[col.name];
                this.expandedElement[dropdownFieldProp_1.viewValue] = filteredRecord.length > 0 ? filteredRecord[0].label : '';
                this.expandedElement[dropdownFieldProp_1.valueProperty] = row_1[dropdownFieldProp_1.valueProperty];
            }
            else if (col.fieldType == EFieldsType.codeLookup || col.fieldType == EFieldsType.supplementalGrid) {
                if (row_1 && Array.isArray(row_1[col.name])) {
                    this.expandedElement[col.name] = row_1[col.name];
                    this.expandedElement[col.label] = row_1[col.name].map((/**
                     * @param {?} a
                     * @return {?}
                     */
                    function (a) { return a.shortCode + " " + a.desc; })).join(',');
                    row_1[col.name].forEach((/**
                     * @param {?} element
                     * @return {?}
                     */
                    function (element) {
                        /** @type {?} */
                        var filteredValue = row_1[col.name].filter((/**
                         * @param {?} x
                         * @return {?}
                         */
                        function (x) { return (x.id === element.id); }));
                        if (!filteredValue || filteredValue.length === 0) {
                            _this.expandedElement[col.valueProperty].push(element);
                        }
                    }));
                }
                else {
                    this.expandedElement[col.name] = row_1[col.name];
                    this.expandedElement[col.label] = row_1[col.name].shortCode + " " + row_1[col.name].desc;
                    this.expandedElement[col.valueProperty] = row_1[col.name].id;
                }
            }
            else if (col.fieldType == EFieldsType.orghLookup) {
                this.expandedElement[col.name] = row_1[col.name];
                this.expandedElement[col.label] = row_1[col.name].shortCode + " " + row_1[col.name].desc;
                this.expandedElement[col.valueProperty] = row_1[col.name].id;
            }
            else if (col.fieldType == EFieldsType.crudLookup) {
                this.expandedElement[col.name] = row_1[col.name];
                this.expandedElement[col.label] = row_1[col.name].name;
            }
            else if (col.fieldType == EFieldsType.userLookup) {
                this.expandedElement[col.name] = row_1[col.name];
                this.expandedElement[col.label] = row_1[col.name].name;
                this.expandedElement[col.valueProperty] = row_1[col.name].id;
            }
            else if (col.fieldType == EFieldsType.dxcDate) {
                this.expandedElement[col.name] = row_1[col.name]; //// this.dateHelper.convertDateToControlFormat(row[col.name], (col as IDateProperties).format);
            }
            else {
                this.expandedElement[col.name] = row_1[col.name];
            }
        }
    };
    /**
     * @param {?} col
     * @return {?}
     */
    AssureCrudTableComponent.prototype.expandRowFields = /**
     * @param {?} col
     * @return {?}
     */
    function (col) {
        if (col && col.name.toLowerCase() !== 'action') {
            if (col && col.name.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
                this.expandedElement[col.valueProperty] = 0;
                this.claimsForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
            }
            else {
                if (col.fieldType == this.fieldsType.codeLookup && !(this.expandedElement[col.name] instanceof Object)) {
                    this.expandedElement[col.name] = { id: parseInt(this.expandedElement[col.name]), shortCode: "", desc: this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                }
                if (col.fieldType == this.fieldsType.supplementalGrid && !(this.expandedElement[col.name] instanceof Object)) {
                    this.expandedElement[col.name] = { id: parseInt(this.expandedElement[col.name]), shortCode: "", desc: this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                }
                if (col.fieldType == this.fieldsType.orghLookup && !(this.expandedElement[col.name] instanceof Object)) {
                    this.expandedElement[col.name] = { id: parseInt(this.expandedElement[col.name]), shortCode: "", desc: this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                }
                if (col.fieldType == this.fieldsType.crudLookup && !(this.expandedElement[col.name] instanceof Object)) {
                    this.expandedElement[col.name] = { name: this.expandedElement[col.label] };
                }
                else
                    this.expandedElement[col.name] = this.expandedElement[col.name];
                if (col.fieldType == this.fieldsType.dropdown) {
                    this.expandedElement[((/** @type {?} */ (col))).viewValue] = this.expandedElement[((/** @type {?} */ (col))).viewValue];
                }
                if (col.fieldType == this.fieldsType.dxcDate) {
                    // // let date = this.dateHelper.convertDateToUserFormat(new Date(this.expandedElement[col.name]));
                    this.claimsForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                }
                else {
                    this.claimsForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                }
            }
        }
    };
    /**
     * @param {?} col
     * @param {?} crudFormModel
     * @return {?}
     */
    AssureCrudTableComponent.prototype.addRowFields = /**
     * @param {?} col
     * @param {?} crudFormModel
     * @return {?}
     */
    function (col, crudFormModel) {
        var _this = this;
        if (col && col.name.toLowerCase() !== 'action') {
            if (col && col.name.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
                crudFormModel[col.valueProperty] = 0;
                this.claimsForm.addControl(col.name, new FormControl(0, (col.required && col.required == true) ? Validators.required : null));
            }
            else {
                crudFormModel[col.name] = '';
                if (col.fieldType == this.fieldsType.dropdown) {
                    crudFormModel[((/** @type {?} */ (col))).viewValue] = '';
                    this.claimsForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).options.length < 1 ? '' : ((/** @type {?} */ (col))).options[0].value, (col.required && col.required == true) ? Validators.required : null));
                    if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                        /** @type {?} */
                        var control_1 = (/** @type {?} */ (col));
                        /** @type {?} */
                        var formControlUpdater_1 = this.formControlUpdater;
                        this.claimsForm.get(col.name).valueChanges.subscribe((/**
                         * @param {?} data
                         * @return {?}
                         */
                        function (data) {
                            _this.parentForm.markAsDirty();
                            formControlUpdater_1.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_1, form: _this.claimsForm });
                        }));
                    }
                }
                else if (col.fieldType == this.fieldsType.checkbox) {
                    this.claimsForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).checked, (col.required && col.required == true) ? Validators.required : null));
                }
                else if (col.fieldType == this.fieldsType.crudLookup) {
                    crudFormModel[col.name] = {};
                    this.claimsForm.addControl(col.name, new FormControl(crudFormModel[col.name], (col.required && col.required == true) ? Validators.required : null));
                }
                else if (col.fieldType == this.fieldsType.codeLookup || col.fieldType == this.fieldsType.supplementalGrid || col.fieldType == this.fieldsType.userLookup) {
                    crudFormModel[col.name] = {};
                    this.claimsForm.addControl(col.name, new FormControl(crudFormModel[col.name], (col.required && col.required == true) ? Validators.required : null));
                    if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                        /** @type {?} */
                        var control_2 = (/** @type {?} */ (col));
                        /** @type {?} */
                        var formControlUpdater_2 = this.formControlUpdater;
                        this.claimsForm.get(col.name).valueChanges.subscribe((/**
                         * @param {?} data
                         * @return {?}
                         */
                        function (data) {
                            _this.parentForm.markAsDirty();
                            formControlUpdater_2.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_2, form: _this.claimsForm });
                        }));
                    }
                }
                else if (col.fieldType == this.fieldsType.orghLookup) {
                    crudFormModel[col.name] = {};
                    this.claimsForm.addControl(col.name, new FormControl(crudFormModel[col.name], (col.required && col.required == true) ? Validators.required : null));
                    if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                        /** @type {?} */
                        var control_3 = (/** @type {?} */ (col));
                        /** @type {?} */
                        var formControlUpdater_3 = this.formControlUpdater;
                        this.claimsForm.get(col.name).valueChanges.subscribe((/**
                         * @param {?} data
                         * @return {?}
                         */
                        function (data) {
                            _this.parentForm.markAsDirty();
                            formControlUpdater_3.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_3, form: _this.claimsForm });
                        }));
                    }
                }
                else {
                    this.claimsForm.addControl(col.name, new FormControl('', (col.required && col.required == true) ? Validators.required : null));
                }
            }
        }
    };
    AssureCrudTableComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-crud-table',
                    template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search id=\"searchInput\" (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<div class=\"crud-scroll\" [style.max-height]=\"tableHeight\">\r\n  <table mat-table [dataSource]=\"dataSource\" class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n    <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n      <th tabindex=\"0\" mat-header-cell *matHeaderCellDef class=\"pr-3 px-2 gridHeaderClr\">\r\n        <p *ngIf=\"(column && column.toLowerCase() !=='action')\">{{resource[column]}}</p>\r\n        <div id=\"addRowDv\" class=\"example-flex-container display-flex-d float-right\" *ngIf=\"isAddRequired && last\">\r\n          <div class=\"example-button-container mr-2\">\r\n            <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n            </dxc-claims-button>\r\n          </div>\r\n          <div class=\"example-button-container\">\r\n            <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n            </dxc-claims-button>\r\n          </div>\r\n        </div>\r\n      </th>\r\n      <td mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position cell-focus pr-3 px-2\">\r\n        <p tabindex=\"0\"\r\n          *ngIf=\"(column && column.toLowerCase() !=='action' && element[column] && element[column].toLowerCase() != 'false' && element[column].toLowerCase() != 'true')\">\r\n          {{element[column]}} {{j}}\r\n        </p>\r\n        <button aria-label=\"true\" class=\"cellIcon\"\r\n          *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'true'\">\r\n          <mat-icon class=\"green-icon\">check</mat-icon>\r\n        </button>\r\n        <button tabindex=\"0\" aria-label=\"false\" class=\"cellIcon\"\r\n          *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'false'\">\r\n          <mat-icon class=\"red-icon\">close</mat-icon>\r\n        </button>\r\n        <div class=\"example-button-row float-right cell-position\">\r\n          <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n            <div class=\"example-button-container mr-2\"\r\n              *ngIf=\"isEditRequired && element[uniqueIdentifier] != '' && (!isEditForm || !showPopup)\">\r\n              <dxc-claims-button iconname=\"create\" [title]=\"globalResource.lookupTooltipEdit\"\r\n                (onclick)=\"expandRow(j, element)\"></dxc-claims-button>\r\n            </div>\r\n            <div class=\"example-button-container\"\r\n              *ngIf=\"isDeleteRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n              <dxc-claims-button iconname=\"delete\" [title]=\"globalResource.deleteTitle\" (onclick)=\"deleteRow(element)\">\r\n              </dxc-claims-button>\r\n            </div>\r\n          </div>\r\n        </div>\r\n\r\n      </td>\r\n\r\n    </ng-container>\r\n\r\n    <ng-container matColumnDef=\"expandedDetail\">\r\n      <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\" class=\"pr-3\">\r\n        <div class=\"example-element-detail\" *ngIf=\"element == expandedElement && !isPopupVisible\"\r\n          [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n          <form [formGroup]=\"claimsForm\" #crudForm (ngSubmit)=\"rowsave(element)\"\r\n            class=\"form-width form-height crud-scroll\">\r\n            <div class=\"example-flex-container display-flex-d float-right mt-2\">\r\n              <div class=\"example-button-container mr-2\">\r\n                <dxc-claims-button name=\"saveBtn\" iconname=\"{{saveIconName}}\"\r\n                  [title]=\"saveIconName == 'save' ? globalResource.save : globalResource.okayButtonText\"\r\n                  (onclick)=\"rowsave(element)\" class=\"save-icon-align\">\r\n                </dxc-claims-button>\r\n              </div>\r\n              <div class=\"example-button-container\">\r\n                <dxc-claims-button iconname=\"cancel\" [title]=\"globalResource.closes\" (click)=\"closeExpandRow(element)\">\r\n                </dxc-claims-button>\r\n              </div>\r\n            </div>\r\n            <div *ngIf=\"this.editableFields.viewmode != viewMode\"  class=\"row col-md-12\">\r\n              <ng-container *ngFor=\"let editField of editableFields\">\r\n                <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                        formControlName=\"{{editField.name}}\" [attr.aria-disabled]=\"editField.disabled\"\r\n                        multiline=\"{{editField.multiline}}\" size=\"fillParent\"  [disabled]=\"editField.disabled\"\r\n                        [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                      </dxc-claims-textinput>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\"\r\n                        [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\"  [disabled]=\"editField.disabled\"\r\n                        formControlName=\"{{editField.name}}\" [multiple]=\"editField.multiple\"\r\n                        [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                      </dxc-claims-dropdown>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\"\r\n                        [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\"\r\n                        disableRipple=\"true\" view=\"multi-year\" [iconSrc]=\"editField.iconSrc\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                        [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                        [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                        [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                 <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.supplementalGrid\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                         [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                        [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"editField.supplementalgridstateRequest\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.orghLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-orghlookup [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [lookuptype]=\"editField.lookupType\"\r\n                        [resourcerequest]=\"orghresourceRequest\" [topnode]=\"topNode\" [treerequest]=\"treeSourceRequest\"\r\n                        [gridStateRequest]=\"orghgridStateRequest\" formControlName=\"{{editField.name}}\">\r\n                      </dxc-claims-orghlookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.crudLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-crud-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [addrequired]=\"editField.addrequired\" [autosearchrequired]=\"editField.autosearchrequired\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                        [lookuptype]=\"lookupType.MULTI\" formControlName=\"{{editField.name}}\"></dxc-claims-crud-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-user-lookup [label]=\"resource[editField.label]\"\r\n                        [userlookupoptions]=\"editField.userLookupOptions\" id=\"{{editField.name}}\"\r\n                        [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\"\r\n                        [usergridrequest]=\"userGridRequest\" [lookupresourcerequest]=\"lookupResourceRequest\"\r\n                        [usergridstaterequest]=\"userGridStateRequest\" [resourcerequest]=\"resourceRequest\"\r\n                        formControlName=\"{{editField.name}}\">\r\n                      </dxc-claims-user-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-textarea id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"\r\n                        [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                        maxLength={{editField.maxLength}} autosizeMinRows=\"{{editField.autosizeMinRows}}\"\r\n                        textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                      </dxc-claims-textarea>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                </ng-container>\r\n                <!-- <div class=\"col-md-4\">\r\n\t\t\t          <span *ngIf=\"this.requiredField.includes(editField)\" class=\"mandatory-Field\">*</span>\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"claimsForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"claimsForm.controls[editField]\"></show-errors>\r\n              </div> -->\r\n              </ng-container>\r\n            </div>\r\n\t\t\r\n          </form>\r\n        </div>\r\n      </td>\r\n    </ng-container>\r\n\r\n    <!--  Columns -->\r\n    <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n    <tr mat-header-row *matHeaderRowDef=\"displayedColumns;sticky:true\"></tr>\r\n    <tr mat-row *matRowDef=\"let element; columns: displayedColumns; when:isToShowRow\"\r\n      class=\"container example-element-row\" [class.example-expanded-row]=\"expandedElement === element\">\r\n    </tr>\r\n    <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n    <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n  </table>\r\n</div>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblActivationCode\" *ngIf=\"showPopup\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"onClosePopup()\">\r\n  <div>\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n\t<h6 class=\"modal-title ml-2\">\r\n      <dxc-claims-label id=\"lblActivationCode\" [text]=\"label\"></dxc-claims-label>\r\n    </h6>\r\n\t</div>\r\n  </div>\r\n  <form [formGroup]=\"suppgridForm\">\r\n    <div class=\"modal-body supp-grid-scroll\">\r\n      <div>\r\n        <div class=\"row float-right mr-1 mb-2\">\r\n\r\n\t\t   <dxc-claims-button id=\"rowsave\" iconname=\"save\" [title]=\"resource['saveButton']\" (onclick)=\"rowsave(suppgridForm)\">\r\n      </dxc-claims-button>\r\n        </div>\r\n      </div>\r\n      <div class=\"\">\r\n        <div  class=\"row float-left mx-2\">\r\n\t\t \r\n      <div *ngIf=\"this.editableFields.viewmode === viewMode\" class=\"row\">\r\n        <ng-container *ngFor=\"let editField1 of editableFields.section \">\r\n     \r\n\t\t\t\t\t\r\n\t\t\t\t\t\r\n\t\t\t\t\t <div  class=\"row col-md-12 ml-0 mr-0 mb-2 codrelhdrbg\">\r\n                      <div class=\"ml-4 mt-2 mb-2 link--btn-next\">\r\n                          <h6 class=\"mb-0 font-weight-bold mt-0 ml-3\" tabindex=\"0\" role=\"heading\">{{editField1.title}}\r\n                            </h6>\r\n                      </div>\r\n                    </div>\r\n              <ng-container *ngFor=\"let editField of editField1.fields\">\r\n                <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                     <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                          formControlName=\"{{editField.name}}\" [attr.aria-disabled]=\"editField.disabled\"\r\n                          multiline=\"{{editField.multiline}}\" size=\"fillParent\"  [disabled]=\"editField.disabled\"\r\n                          [className]=\"suppgridForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                        </dxc-claims-textinput>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\"\r\n                          [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\"  [disabled]=\"editField.disabled\"\r\n                          formControlName=\"{{editField.name}}\" [multiple]=\"editField.multiple\"\r\n                          [className]=\"suppgridForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                        </dxc-claims-dropdown>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\"\r\n                          [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\"\r\n                          disableRipple=\"true\" view=\"multi-year\" [iconSrc]=\"editField.iconSrc\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                          [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                           [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                          [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                   <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.supplementalGrid\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                           [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n\t\t\t\t\t\t    [allowServerFilter]=\"editField.allowServerFilter\"\r\n                          [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"editField.supplementalgridstateRequest\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.orghLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-orghlookup [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [lookuptype]=\"editField.lookupType\"\r\n                          [resourcerequest]=\"orghresourceRequest\" [topnode]=\"topNode\" [treerequest]=\"treeSourceRequest\"\r\n                          [gridStateRequest]=\"orghgridStateRequest\" formControlName=\"{{editField.name}}\">\r\n                        </dxc-claims-orghlookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.crudLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-crud-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [addrequired]=\"editField.addrequired\" [autosearchrequired]=\"editField.autosearchrequired\"\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                          [lookuptype]=\"lookupType.MULTI\" formControlName=\"{{editField.name}}\"></dxc-claims-crud-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-user-lookup [label]=\"resource[editField.label]\"\r\n                          [userlookupoptions]=\"editField.userLookupOptions\" id=\"{{editField.name}}\"\r\n                          [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\"\r\n                          [usergridrequest]=\"userGridRequest\" [lookupresourcerequest]=\"lookupResourceRequest\"\r\n                          [usergridstaterequest]=\"userGridStateRequest\" [resourcerequest]=\"resourceRequest\"\r\n                          formControlName=\"{{editField.name}}\">\r\n                        </dxc-claims-user-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-textarea id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"\r\n                          [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                          maxLength={{editField.maxLength}} autosizeMinRows=\"{{editField.autosizeMinRows}}\"\r\n                          textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                        </dxc-claims-textarea>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                </ng-container>\r\n                 \r\n              </ng-container>\r\n        </ng-container>\r\n            </div>\r\n    </div>\r\n      </div>\r\n    </div>\r\n  </form>\r\n</dxc-claims-dialog>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->",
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
                    styles: ["table{height:50%;width:100%}.material-icons{cursor:pointer}.highlight{background:#f5f5f5}tr.example-detail-row{height:0}tr.example-element-row:not(.example-expanded-row):hover{background:#f5f5f5}tr.example-element-row:not(.example-expanded-row):active{background:#efefef}.example-element-row td{border-bottom-width:0}.example-element-detail{overflow:hidden;display:-webkit-box;display:flex}.example-element-diagram{min-width:80px;border:2px solid #000;padding:8px;font-weight:lighter;margin:8px 0;height:104px}.example-element-symbol{font-weight:700;font-size:40px;line-height:normal}.example-element-description{padding:16px}.example-element-description-attribution{opacity:.5}button{margin:2px}.container{position:relative;width:300px}td{position:relative!important}.container>img{border:1px solid red}.container>td>div{display:block;visibility:hidden;top:0;position:absolute;text-align:center;background:#ffffff26}.cell-focus:focus>div,.container:focus-within>td>div,.container:hover>td>div{visibility:visible}.table-icons{margin-top:-8%}.row-create{float:right;right:1%;position:absolute}.expand-row-class{display:-webkit-box;display:flex;position:absolute;right:4%;float:right}.display-flex-d{display:-webkit-box;display:flex}.button-margin{margin-right:20%}.cell-position{position:relative!important}.form-width{width:100%}.form-height{max-height:400px}.group-button{display:-webkit-inline-box;display:inline-flex;float:right;width:10%}.close-icon{position:absolute;right:0;top:0}.mandatory-Field{color:red;float:left}.save-icon-align{margin-right:-1px}.crud-scroll{overflow:auto;box-shadow:0 5px 5px -3px rgba(0,0,0,.2),0 8px 10px 1px rgba(0,0,0,.14),0 3px 14px 2px rgba(0,0,0,.12)}::-webkit-scrollbar{width:8px;height:8px}.crud-scroll .mat-cell:focus,.crud-scroll .mat-header-cell:focus,.crud-scroll .mat-row:focus{outline:solid 2px;outline-color:#499fea!important}td.mat-cell:last-of-type,td.mat-footer-cell:last-of-type,th.mat-header-cell:last-of-type{padding-right:2%}.cellIcon{border:none;background:0 0}.green-icon{color:green}.red-icon{color:red}.subsection-heading{background:#d9d9d9;top:7px}.link--btn-next:before{top:3px!important;width:30px!important;height:30px!important;left:14px!important}.link--btn-next:after{margin:-1rem 1.3rem;top:27px!important;left:5px!important}.supp-grid-scroll{height:calc(100vh - 150px)!important;overflow-y:auto}"]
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
        multiple: [{ type: Input }],
        maxChar: [{ type: Input }],
        sourceRequest: [{ type: Input }],
        deleteRequest: [{ type: Input }],
        editRequest: [{ type: Input }],
        createRequest: [{ type: Input }],
        allowserverSideRequest: [{ type: Input }],
        isAddRequired: [{ type: Input }],
        label: [{ type: Input }],
        isPopupVisible: [{ type: Input }],
        isEditRequired: [{ type: Input }],
        isDeleteRequired: [{ type: Input }],
        uniqueIdentifier: [{ type: Input }],
        resource: [{ type: Input }],
        dataNodeName: [{ type: Input }],
        parentForm: [{ type: Input }],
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
    AssureCrudTableComponent.prototype.multiple;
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
    AssureCrudTableComponent.prototype.label;
    /** @type {?} */
    AssureCrudTableComponent.prototype.isPopupVisible;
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
    AssureCrudTableComponent.prototype.parentForm;
    /** @type {?} */
    AssureCrudTableComponent.prototype.suppgridForm;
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
    AssureCrudTableComponent.prototype.viewMode;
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
    AssureCrudTableComponent.prototype.showPopup;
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
    AssureCrudTableComponent.prototype.orghgridStateRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.treeSourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.orghresourceRequest;
    /** @type {?} */
    AssureCrudTableComponent.prototype.columnsarray;
    /** @type {?} */
    AssureCrudTableComponent.prototype.editablefieldsArray;
    /** @type {?} */
    AssureCrudTableComponent.prototype.userName;
    /** @type {?} */
    AssureCrudTableComponent.prototype.topNode;
    /** @type {?} */
    AssureCrudTableComponent.prototype.reload;
    /** @type {?} */
    AssureCrudTableComponent.prototype.setDataSourceAttributes;
    /** @type {?} */
    AssureCrudTableComponent.prototype.onChangeRegister;
    /** @type {?} */
    AssureCrudTableComponent.prototype.onClosePopup;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sc0RBQXNELENBQUM7QUFDakcsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFNBQVMsRUFBRSxXQUFXLEVBQUUsV0FBVyxFQUFFLFVBQVUsRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUMxSCxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFDMUUsT0FBTyxFQUFZLFdBQVcsRUFBRSxRQUFRLEVBQStELE9BQU8sRUFBRSxPQUFPLEVBQTZGLE1BQU0sNENBQTRDLENBQUM7QUFDdlEsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFVBQVUsRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDakksT0FBTyxFQUFFLFlBQVksRUFBRSxrQkFBa0IsRUFBRSxTQUFTLEVBQW1CLE9BQU8sRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQzFHLE9BQU8sRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxVQUFVLEVBQUUsT0FBTyxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDakYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sOENBQThDLENBQUM7QUFFaEYsT0FBTyxFQUFpQixjQUFjLEVBQUUsaUJBQWlCLEVBQUUsZ0JBQWdCLEVBQUUsYUFBYSxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDdEksT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ2xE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Qiw2Q0FBbUI7O0lBQ25CLG1EQUF1Qjs7SUFDdkIsMENBQWU7O0lBQ2YsOENBQTBDOztJQUMxQyw4Q0FBeUI7O0lBQ3pCLDRDQUFrQzs7SUFDbEMsa0RBQTBDOztJQUMxQyxpREFBc0I7O0lBQ3RCLG9EQUE4Qzs7SUFDOUMsd0RBQXNEOztJQUN0RCxtREFBNEM7O0lBQzVDLHlEQUFrRDs7SUFDbEQsOENBQWtCOztJQUNsQixrREFBMEI7O0lBQzFCLDhDQUF5Qjs7SUFDekIscURBQXdFOztJQUN4RSw4Q0FBbUI7O0lBQ25CLDZDQUFrQjs7SUFDbEIsaURBQXNDOztJQUN0QyxnREFBa0I7O0lBQ2xCLCtDQUFvQjs7SUFDcEIsZ0RBQXFCOztJQUNyQixnREFBcUI7O0lBQ3JCLG1EQUFrQzs7SUFDbEMsd0RBQXNEOztJQUN0RCxxREFBZ0Q7O0lBQ2hELHVEQUFvRDs7SUFDcEQsZ0RBQWtCOztJQUNsQix1REFBeUI7O0lBQ3pCLDRDQUFpQjs7SUFDakIsMkNBWUc7O0lBeUVILDBDQUVDOztJQVFELDJEQUVDOztJQWtIRCxvREFBK0I7O0lBRS9CLGdEQVNDOztJQUVELDBDQW9FQzs7SUFFRCw2Q0FxQ0M7Ozs7O0lBRUQsMkRBS0M7O0lBSUQsMkNBOEhDOztJQU9ELGtEQW9CQzs7SUFFRCw2Q0EwRUM7O0lBRUQsK0NBeUJDOztJQUVELDJDQXVCQzs7SUFFRCwwQ0FBc0I7O0lBNkN0QiwrQ0FLQzs7SUFFRCw0Q0FNQzs7Ozs7SUE3cEJXLHNDQUF1Qjs7SUFBRSwwQ0FBd0I7Ozs7O0lBQzNELDBDQUFnQzs7Ozs7SUFBRSxrREFBc0M7Ozs7O0lBQ3hFLDZEQUE0RDs7Ozs7SUFDNUQsMENBQXlDOzs7OztJQUFFLDhDQUFrQzs7Ozs7SUFDN0UseUNBQXlCOzs7OztJQUFFLDhDQUEwQjs7Ozs7SUFBRSx3REFBaUQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlIH0gZnJvbSAnLi8uLi9jb25maXJtYXRpb24tZGlhbG9nL2NvbmZpcm1hdGlvbi1kaWFsb2cuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBGb3JtR3JvdXAsIEZvcm1Db250cm9sLCBGb3JtQnVpbGRlciwgVmFsaWRhdG9ycywgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRUZpZWxkc1R5cGUsIFZpZXdNb2RlLCBJRGF0ZVByb3BlcnRpZXMsIElGaWVsZHNCYXNlUHJvcGVydGllcywgSURyb3Bkb3duUHJvcGVydGllcywgRU1ldGhvZCwgRUFjdGlvbiwgSUNoZWNrYm94UHJvcGVydGllcywgSUZvcm1VcGRhdGVFdmVudEZvcm1hdCwgSU9yZ2hMb29rdXBQcm9wZXJ0aWVzLCBJQ29kZUxvb2t1cFByb3BlcnRpZXMgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYsIGZvcndhcmRSZWYsIEFmdGVyVmlld0luaXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0UGFnaW5hdG9yLCBNYXRUYWJsZURhdGFTb3VyY2UsIE1hdERpYWxvZywgTUFUX0RJQUxPR19EQVRBLCBNYXRTb3J0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBhbmltYXRlLCBzdGF0ZSwgc3R5bGUsIHRyYW5zaXRpb24sIHRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ3J1ZFRhYmxlU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IGJhc2VDb2Rlc1BhdGgsIFNlcnZpY2VSZXF1ZXN0LCBiYXNlR3JpZFN0YXRlUGF0aCwgYmFzZVJlc291cmNlUGF0aCwgYmFzZVVzZXJzUGF0aCB9IGZyb20gJy4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgQ29kZSwgRVVzZXJMb29rdXBPcHRpb25zIH0gZnJvbSAnLi8uLi8uLi9tb2RlbHMvbG9va3VwL2xvb2t1cCc7XHJcbmltcG9ydCB7IENydWRHcmlkSGVscGVyIH0gZnJvbSAnLi8uLi8uLi9oZWxwZXJzL2NydWQtZ3JpZC9jcnVkLWdyaWQtaGVscGVyJztcclxuaW1wb3J0IHsgSGVscGVyIH0gZnJvbSAnLi8uLi8uLi9oZWxwZXJzL2RhdGUvaGVscGVyJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuXHJcbmNvbnN0IFJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG59O1xyXG5cclxuY29uc3QgR3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVFxyXG59O1xyXG5cclxuY29uc3QgVXNlckdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcbmNvbnN0IFVzZXJHcmlkUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVCxcclxufTtcclxuXHJcbmNvbnN0IE9yZ2hSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcbmNvbnN0IFRyZWVTb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG4gIHBhcmFtczogbmV3IEh0dHBQYXJhbXMoKVxyXG59O1xyXG5cclxuY29uc3QgT3JnaEdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1jcnVkLXRhYmxlJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vY3J1ZC10YWJsZS5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW0NydWRUYWJsZVNlcnZpY2UsIHtcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gQXNzdXJlQ3J1ZFRhYmxlQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV0sXHJcbiAgYW5pbWF0aW9uczogW1xyXG4gICAgdHJpZ2dlcignZGV0YWlsRXhwYW5kJywgW1xyXG4gICAgICBzdGF0ZSgnY29sbGFwc2VkJywgc3R5bGUoeyBoZWlnaHQ6ICcwcHgnLCBtaW5IZWlnaHQ6ICcwJyB9KSksXHJcbiAgICAgIHN0YXRlKCdleHBhbmRlZCcsIHN0eWxlKHsgaGVpZ2h0OiAnKicgfSkpLFxyXG4gICAgICB0cmFuc2l0aW9uKCdleHBhbmRlZCA8PT4gY29sbGFwc2VkJywgYW5pbWF0ZSgnMjI1bXMgY3ViaWMtYmV6aWVyKDAuNCwgMC4wLCAwLjIsIDEpJykpLFxyXG4gICAgXSksXHJcbiAgXSxcclxufSlcclxuZXhwb3J0IGNsYXNzIEFzc3VyZUNydWRUYWJsZUNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3IsIEFmdGVyVmlld0luaXQge1xyXG4gIEBJbnB1dCgpIGRhdGE6IGFueTtcclxuICBASW5wdXQoKSBjb2x1bW5zOiBhbnlcclxuICBASW5wdXQoKSBlZGl0YWJsZUNvbHVtbnM6IGFueTtcclxuICBASW5wdXQoKSBkYXRlQ29sdW1uczogYW55O1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkRmllbGQ6IHN0cmluZ1tdO1xyXG4gIEBJbnB1dCgpIGFsbG93cGFnaW5hdGlvbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHBhZ2VTaXplT3B0aW9uczogW3N0cmluZ107XHJcbiAgQElucHV0KCkgbm90aWZpY2F0aW9uOiBhbnk7XHJcbiAgQElucHV0KCkgc2VhcmNoYWJsZTogYm9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCkgbXVsdGlwbGU6IGJvb2xlYW47XHJcblxyXG4gIEBJbnB1dCgpIG1heENoYXI6IG51bWJlcjtcclxuICBASW5wdXQoKSBzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBkZWxldGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBlZGl0UmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgY3JlYXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgYWxsb3dzZXJ2ZXJTaWRlUmVxdWVzdCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzQWRkUmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGlzUG9wdXBWaXNpYmxlID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNFZGl0UmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0RlbGV0ZVJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgdW5pcXVlSWRlbnRpZmllciA9ICcnO1xyXG4gIEBJbnB1dCgpIHJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIEBJbnB1dCgpIGRhdGFOb2RlTmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHBhcmVudEZvcm06IEZvcm1Hcm91cDtcclxuICBwdWJsaWMgc3VwcGdyaWRGb3JtOiBGb3JtR3JvdXA7XHJcblxyXG4gIC8vQ2hpbGQgdG8gUGFyZW50XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBjdXN0b21Db2x1bW5SZW5kZXJlciA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBmb3JtQ29udHJvbFVwZGF0ZXIgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgc3RhdGVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPENvZGU+KCk7XHJcblxyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBzdGF0ZSgpIHtcclxuICAgIHJldHVybiB0aGlzLmRpc3RyaWJ1dGlvblZhbHVlO1xyXG4gIH1cclxuICBzZXQgc3RhdGUodmFsdWUpIHtcclxuICAgIHRoaXMuZGlzdHJpYnV0aW9uVmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMuc3RhdGVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBAVmlld0NoaWxkKE1hdFBhZ2luYXRvciwgeyBzdGF0aWM6IGZhbHNlIH0pIHBhZ2luYXRvcjogTWF0UGFnaW5hdG9yO1xyXG4gIEBWaWV3Q2hpbGQoTWF0U29ydCwgeyBzdGF0aWM6IGZhbHNlIH0pIHNvcnQ6IE1hdFNvcnQ7XHJcblxyXG4gIHB1YmxpYyBjbGFpbXNGb3JtOiBGb3JtR3JvdXA7XHJcbiAgZGlzcGxheWVkQ29sdW1uczogc3RyaW5nW10gPSBudWxsO1xyXG4gIGVkaXRhYmxlRmllbGRzOiBhbnk7XHJcbiAgZGF0ZUZpZWxkcyA9IFtdO1xyXG4gIHBhZ2luYXRpb25PcHRpb25zID0gW107XHJcbiAgazogbnVtYmVyO1xyXG4gIHJvd0RhdGE6IGFueTtcclxuICBpc1NlYXJjaGFibGU6IGJvb2xlYW47XHJcbiAgc2VsZWN0ZWRSb3dJbmRleDogbnVtYmVyID0gLTE7XHJcbiAgbWF4Q2hhcnNJbkNvbHVtbjogbnVtYmVyO1xyXG4gIG1lc3NhZ2U6IHN0cmluZztcclxuICBpc0VuYWJsZWQ6IGJvb2xlYW47XHJcbiAgZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICBsb2FkZWQgPSBmYWxzZTtcclxuICBkYXRhU291cmNlID0gbmV3IE1hdFRhYmxlRGF0YVNvdXJjZShudWxsKTtcclxuICBmaWVsZHNUeXBlID0gRUZpZWxkc1R5cGU7XHJcbiAgdmlld01vZGUgPSBWaWV3TW9kZVtWaWV3TW9kZS5UQUJdO1xyXG4gIGdsb2JhbFJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIGlzVW5TYXZlZERhdGEgPSBmYWxzZTtcclxuICBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IEdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgdXNlckdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0gVXNlckdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFJlc291cmNlUmVxdWVzdDtcclxuICBsb29rdXBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0gUmVzb3VyY2VSZXF1ZXN0O1xyXG4gIGxvb2t1cE1vZGUgPSBNb2RlO1xyXG4gIEdyaWRNb2RlVmFsdWVzID0gR3JpZE1vZGU7XHJcbiAgbG9va3VwVHlwZSA9IEVMb29rdXBUeXBlO1xyXG4gIGRpc3RyaWJ1dGlvblZhbHVlOiBDb2RlID0geyBpZDogMCwgZGVzYzogJycsIHNob3J0Q29kZTogJycsIHRhYmxlOiAnJyB9O1xyXG4gIGlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICBzaG93UG9wdXAgPSBmYWxzZTtcclxuICBvYmpEYXRhVG9FbWl0OiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0O1xyXG4gIGZpZWxkT3B0aW9ucyA9IFtdO1xyXG4gIHRhYmxlSGVpZ2h0OiBzdHJpbmc7XHJcbiAgc2F2ZUljb25OYW1lOiBzdHJpbmc7XHJcbiAgdW5pcXVlQ29sdW1uOiBzdHJpbmc7XHJcbiAgdXNlckdyaWRSZXF1ZXN0ID0gVXNlckdyaWRSZXF1ZXN0O1xyXG4gIG9yZ2hncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IE9yZ2hHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gIHRyZWVTb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFRyZWVTb3VyY2VSZXF1ZXN0O1xyXG4gIG9yZ2hyZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0gT3JnaFJlc291cmNlUmVxdWVzdDtcclxuICBjb2x1bW5zYXJyYXkgPSBbXTtcclxuICBlZGl0YWJsZWZpZWxkc0FycmF5ID0gW107XHJcbiAgdXNlck5hbWU6IHN0cmluZztcclxuICB0b3BOb2RlID0gW3tcclxuICAgIG5hbWU6ICdPcmdhbml6YXRpb24gSGllcmFyY2h5JyxcclxuICAgIHRleHQ6ICdPcmdhbml6YXRpb24gSGllcmFyY2h5JyxcclxuICAgIGxhc3RuYW1lOiAnMzEwMjAxNl9QVDIxJyxcclxuICAgIGlzY2hpbGQ6ICcxJyxcclxuICAgIGNoaWxkX25hbWU6ICdjb21wYW55JyxcclxuICAgIGNvZGU6ICdDJyxcclxuICAgIGlkOiAtMjAwMDAsXHJcbiAgICBsZXZlbDogJzEnLFxyXG4gICAgY2hpbGRyZW46IFtdLFxyXG4gICAgaWNvbjogJ21hdGVyaWFsLWljb25zIG1kaSBtZGktZmlsZS10cmVlIGljb250cmVlJyxcclxuICAgIHN0YXRlOiB7IG9wZW5lZDogdHJ1ZSwgZGlzYWJsZWQ6IHRydWUgfVxyXG4gIH1dO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGZiOiBGb3JtQnVpbGRlciwgcHVibGljIGRpYWxvZzogTWF0RGlhbG9nLFxyXG4gICAgcHJpdmF0ZSBoZWxwZXI6IENydWRUYWJsZVNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlOiBDb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIHByaXZhdGUgY3J1ZEhlbHBlcjogQ3J1ZEdyaWRIZWxwZXIsXHJcbiAgICBwcml2YXRlIGVsUmVmOiBFbGVtZW50UmVmLCBwcml2YXRlIGRhdGVIZWxwZXI6IEhlbHBlciwgcHJpdmF0ZSBfbG9jYWxTdG9yYWdlU2VydmljZTogTG9jYWxTdG9yYWdlU2VydmljZSkge1xyXG4gICAgdGhpcy51c2VyTmFtZSA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCd1c2VyTmFtZScpO1xyXG5cclxuICAgIGxldCB1cmwgPSAnJztcclxuICAgIGxldCBzZXJ2ZXIgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlR3JpZFN0YXRlUGF0aC5yZXBsYWNlKCd7Z3JpZGlkfScsICdjb2RlbG9va3VwdGV4dG5ldycpO1xyXG4gICAgdGhpcy5ncmlkU3RhdGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJ1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZUdyaWRTdGF0ZVBhdGgucmVwbGFjZSgne2dyaWRpZH0nLCAndXNlcmxvb2t1cHRleHRuZXcnKTtcclxuICAgIHRoaXMudXNlckdyaWRTdGF0ZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VSZXNvdXJjZVBhdGgucmVwbGFjZSgne3BhZ2VpZH0nLCAnOTExMicpO1xyXG4gICAgdGhpcy5yZXNvdXJjZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VSZXNvdXJjZVBhdGgucmVwbGFjZSgne3BhZ2VpZH0nLCAnMTAxOCcpO1xyXG4gICAgdGhpcy5vcmdocmVzb3VyY2VSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlR3JpZFN0YXRlUGF0aC5yZXBsYWNlKCd7Z3JpZGlkfScsICdvcmdoaWVyYXJjaHlHcmlkTmV3Jyk7XHJcbiAgICB0aGlzLm9yZ2hncmlkU3RhdGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5FTlRJVFlTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy9vcmdhbmlzYXRpb25oaWVyYXJjaHknO1xyXG4gICAgdGhpcy50cmVlU291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgbGV0IHBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdmb3JtYXQnLCAndXgnKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2RlZmF1bHRsZXZlbCcsICdEVCcpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnaXNmcm9tbG9va3VwJywgJ3RydWUnKTtcclxuICAgIHRoaXMudHJlZVNvdXJjZVJlcXVlc3QucGFyYW1zID0gbmV3IEh0dHBQYXJhbXMoKTtcclxuICAgIHRoaXMudHJlZVNvdXJjZVJlcXVlc3QucGFyYW1zID0gcGFyYW1zO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VSZXNvdXJjZVBhdGgucmVwbGFjZSgne3BhZ2VpZH0nLCAnNTU5Jyk7XHJcbiAgICB0aGlzLmxvb2t1cFJlc291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZVVzZXJzUGF0aDtcclxuICAgIHRoaXMudXNlckdyaWRSZXF1ZXN0LnVybCA9IHVybDtcclxuICAgIHRoaXMudXNlckdyaWRSZXF1ZXN0LnBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKClcclxuICAgICAgLnNldCgnc3RhcnQnLCAnMCcpXHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaXNTZWFyY2hhYmxlID0gdGhpcy5zZWFyY2hhYmxlOyAvLyBzZWFyY2hcclxuICAgIHRoaXMubWF4Q2hhcnNJbkNvbHVtbiA9IHRoaXMubWF4Q2hhcjsgLy8gbWF4aW11bSBjaGFyYXRjdGVycyBpbiBhIGNvbHVtblxyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbXTtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgdGhpcy5zYXZlSWNvbk5hbWUgPSB0aGlzLmNyZWF0ZVJlcXVlc3QgPyAnc2F2ZScgOiAnZG9uZSc7XHJcbiAgICB0aGlzLnVuaXF1ZUNvbHVtbiA9IHRoaXMudW5pcXVlSWRlbnRpZmllcjtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5wYWdpbmF0b3IgPSB0aGlzLnBhZ2luYXRvcjtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5zb3J0ID0gdGhpcy5zb3J0O1xyXG4gIH1cclxuXHJcbiAgcmVsb2FkID0gKCkgPT4ge1xyXG4gICAgdGhpcy5iaW5kT3B0aW9ucygpO1xyXG4gIH1cclxuXHJcbiAgLy8gU2VhcmNoXHJcbiAgYXBwbHlGaWx0ZXIoZmlsdGVyVmFsdWU6IHN0cmluZykge1xyXG4gICAgdGhpcy5maWx0ZXJQcmVkaWNhdGUoKTtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5maWx0ZXIgPSBmaWx0ZXJWYWx1ZS50cmltKCkudG9Mb3dlckNhc2UoKTtcclxuICB9XHJcblxyXG4gIHNldERhdGFTb3VyY2VBdHRyaWJ1dGVzID0gKCkgPT4ge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLnNvcnQgPSB0aGlzLnNvcnQ7XHJcbiAgfVxyXG5cclxuICBvcGVuRWRpdChyb3dEYXRhOiBhbnksIGk6IG51bWJlcikge1xyXG4gICAgdGhpcy5rID0gaTtcclxuICAgIHRoaXMuaGlnaGxpZ2h0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgY2xvc2VFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgdGhpcy5rID0gLTE7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSAtMTtcclxuICB9XHJcblxyXG4gIGZvcm1hdERhdGUoZGF0ZSkge1xyXG4gICAgdmFyIG1vbnRoTmFtZXMgPSBbXCJKYW51YXJ5XCIsIFwiRmVicnVhcnlcIiwgXCJNYXJjaFwiLCBcIkFwcmlsXCIsIFwiTWF5XCIsIFwiSnVuZVwiLCBcIkp1bHlcIiwgXCJBdWd1c3RcIiwgXCJTZXB0ZW1iZXJcIiwgXCJPY3RvYmVyXCIsIFwiTm92ZW1iZXJcIiwgXCJEZWNlbWJlclwiXTtcclxuICAgIHZhciBkYXkgPSBkYXRlLmdldERhdGUoKTtcclxuICAgIHZhciBtb250aEluZGV4ID0gZGF0ZS5nZXRNb250aCgpO1xyXG4gICAgdmFyIHllYXIgPSBkYXRlLmdldEZ1bGxZZWFyKCk7XHJcbiAgICByZXR1cm4geWVhciArICctJyArIFttb250aEluZGV4ICsgMV0gKyAnLScgKyBkYXk7XHJcbiAgfVxyXG5cclxuICBkb25lRWRpdChyb3dEYXRhOiBhbnkpIHtcclxuICAgIGZvciAobGV0IHByb3AgaW4gcm93RGF0YSkge1xyXG4gICAgICBpZiAocm93RGF0YVtwcm9wXSBpbnN0YW5jZW9mIERhdGUpIHtcclxuICAgICAgICByb3dEYXRhW3Byb3BdID0gdGhpcy5mb3JtYXREYXRlKHJvd0RhdGFbcHJvcF0pXHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJvd0RhdGFbXCJvcGVyYXRpb25cIl0gPSAndXBkYXRlZCc7XHJcbiAgICB0aGlzLmFjdGlvbi5lbWl0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgb3BlbkRpYWxvZyhyb3dEYXRhOiBhbnkpOiB2b2lkIHtcclxuXHJcbiAgICAvLyBjb25zdCBkaWFsb2dSZWYgPSB0aGlzLmRpYWxvZy5vcGVuKERpYWxvZ0NvbXBvbmVudCwge1xyXG4gICAgLy8gICB3aWR0aDogcm93RGF0YSA9PT0gJ2FkZCcgPyAnMzAwcHgnIDogJzI1MHB4JyxcclxuICAgIC8vICAgZGF0YTogcm93RGF0YSA9PT0gJ2FkZCcgPyB7ICdjb2x1bW5zJzogdGhpcy5jb2x1bW5zLCAnZGF0ZUZpZWxkcyc6IHRoaXMuZGF0ZUNvbHVtbnMgfSA6IHJvd0RhdGFcclxuICAgIC8vIH0pO1xyXG5cclxuICAgIC8vIGRpYWxvZ1JlZi5hZnRlckNsb3NlZCgpLnN1YnNjcmliZShyZXN1bHQgPT4ge1xyXG5cclxuICAgIC8vICAgaWYgKHJlc3VsdC5kYXRhICYmIHJlc3VsdC5kYXRhLm9wZXJhdGlvbiA9PT0gJ2RlbGV0ZWQnKSB7IC8vZG9uZURlbGV0ZVxyXG5cclxuICAgIC8vICAgICB0aGlzLmFjdGlvbi5lbWl0KHJlc3VsdC5kYXRhKTtcclxuICAgIC8vICAgICB0aGlzLnJlbW92ZUZyb21BcnJheShyZXN1bHQuZGF0YSlcclxuXHJcbiAgICAvLyAgICAgaWYgKHRoaXMubm90aWZpY2F0aW9uICYmIHRoaXMubm90aWZpY2F0aW9uLmxlbmd0aCA+IDApXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnModGhpcy5ub3RpZmljYXRpb25bMF0sIHRoaXMubm90aWZpY2F0aW9uWzFdKTtcclxuICAgIC8vICAgICBlbHNlXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnMoJycsICdEZWxldGUgYWN0aW9uIGNvbXBsZXRlZCEnKTsvLyBkZWZhdWx0IGRlbGV0ZSBub3RpZmljYXRpb25cclxuICAgIC8vICAgfVxyXG5cclxuICAgIC8vICAgaWYgKHJlc3VsdC5kYXRhICYmIHJlc3VsdC5kYXRhLm9wZXJhdGlvbiA9PT0gJ2FkZGVkJykgeyAvL2RvbmVBZGRcclxuXHJcbiAgICAvLyAgICAgdGhpcy5hY3Rpb24uZW1pdChyZXN1bHQuZGF0YSk7XHJcblxyXG4gICAgLy8gICAgIGlmICh0aGlzLm5vdGlmaWNhdGlvbiAmJiB0aGlzLm5vdGlmaWNhdGlvbi5sZW5ndGggPiAwKVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKHRoaXMubm90aWZpY2F0aW9uWzBdLCB0aGlzLm5vdGlmaWNhdGlvblsxXSk7XHJcbiAgICAvLyAgICAgZWxzZVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKCcnLCAnQWRkIGFjdGlvbiBjb21wbGV0ZWQhJyk7Ly8gZGVmYXVsdCBhZGQgbm90aWZpY2F0aW9uXHJcbiAgICAvLyAgIH1cclxuICAgIC8vIH0pO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlRnJvbUFycmF5KGVsZW1lbnRUb0JlRGVsZXRlZDogc3RyaW5nKSB7XHJcbiAgICBjb25zdCBpbmRleDogbnVtYmVyID0gdGhpcy5kYXRhLmluZGV4T2YoZWxlbWVudFRvQmVEZWxldGVkKTtcclxuICAgIGlmIChpbmRleCAhPT0gLTEpIHtcclxuICAgICAgdGhpcy5kYXRhLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gdGhpcy5kYXRhO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLy8gSGlnaGxpZ2h0IHJvdyBvbiBlZGl0IGNsaWNrXHJcbiAgaGlnaGxpZ2h0KHJvdykge1xyXG4gICAgdGhpcy5zZWxlY3RlZFJvd0luZGV4ID0gcm93LmlkO1xyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNwbGF5ZWRDb2x1bW5zID0gdGhpcy5jb2x1bW5zO1xyXG4gICAgdGhpcy5lZGl0YWJsZUZpZWxkcyA9IHRoaXMuZWRpdGFibGVDb2x1bW5zO1xyXG4gICAgdGhpcy5jbGFpbXNGb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICB0aGlzLnN1cHBncmlkRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe1xyXG4gICAgfSk7XHJcblxyXG4gICAgaWYgKHRoaXMuc291cmNlUmVxdWVzdCkge1xyXG4gICAgICB0aGlzLmdldERhdGEoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZGF0YSA9IHZhbDtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4udGhpcy5kYXRhXTtcclxuICAgICAgdGhpcy5wYWdpbmF0aW9uT3B0aW9ucyA9IHRoaXMucGFnZVNpemVPcHRpb25zOyAvLyBwYWdlIHNpemUgb3B0aW9uc1xyXG4gICAgICB0aGlzLmxvYWRlZCA9IHRydWU7XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMuZWRpdGFibGVDb2x1bW5zLnZpZXdtb2RlICE9IFwiVEFCXCIpIHtcclxuICAgICAgdGhpcy5maWVsZE9wdGlvbnMgPSB0aGlzLmVkaXRhYmxlRmllbGRzLm1hcChvYmogPT4gKHsgLi4ub2JqIH0pKTtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICB0aGlzLmZpZWxkT3B0aW9ucyA9IHRoaXMuZWRpdGFibGVGaWVsZHMuc2VjdGlvbi5tYXAob2JqID0+ICh7IC4uLm9iaiB9KSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBmaWx0ZXJQcmVkaWNhdGUoKSB7XHJcbiAgICB2YXIgY29sdW1uTmFtZXMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZmlsdGVyUHJlZGljYXRlID0gZnVuY3Rpb24gKGRhdGE6IGFueSwgZmlsdGVyOiBzdHJpbmcpOiBib29sZWFuIHtcclxuICAgICAgY29uc3QgZmlsdGVyZWRDb2x1bW5zID0gY29sdW1uTmFtZXMucmVkdWNlKChvYmosIGtleSkgPT4geyBvYmpba2V5XSA9IGRhdGFba2V5XTsgcmV0dXJuIG9iajsgfSwge30pO1xyXG4gICAgICBsZXQgZGF0YUxpc3QgPSAoT2JqZWN0LnZhbHVlcyhmaWx0ZXJlZENvbHVtbnMpKS5maWx0ZXIoKGl0ZW0pID0+IChpdGVtICYmIChpdGVtLnRvU3RyaW5nKCkudG9Mb3dlckNhc2UoKS5pbmRleE9mKGZpbHRlci50b0xvd2VyQ2FzZSgpKSA+IC0xKSkpO1xyXG4gICAgICByZXR1cm4gZGF0YUxpc3QubGVuZ3RoID4gMCA/IHRydWUgOiBmYWxzZTtcclxuICAgIH07XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQgeyB9XHJcblxyXG4gIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7IH1cclxuXHJcbiAgb25DbG9zZVBvcHVwID0gKCkgPT4ge1xyXG5cdCAgdGhpcy5zaG93UG9wdXAgPSAhdGhpcy5zaG93UG9wdXA7XHJcblx0ICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG5cdCAgdGhpcy5pc0VkaXRGb3JtID0gZmFsc2U7XHJcblx0ICB0aGlzLnN1cHBncmlkRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG5cdFxyXG5cdCAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVGb3JtSGVpZ2h0KGZhbHNlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuXHQgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoeyBhY3Rpb246IEVBY3Rpb24uT05DTE9TRVBPUFVQfSk7XHJcbiAgfVxyXG4gIFxyXG4gIGFkZFJvdyA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLmlzUG9wdXBWaXNpYmxlKSB7XHJcbiAgICAgIHRoaXMuc2hvd1BvcHVwID0gdHJ1ZTtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLmlzQWRkUmVxdWlyZWQpIHtcclxuICAgICAgaWYgKE9iamVjdC5rZXlzKHRoaXMuY2xhaW1zRm9ybS5jb250cm9scykubGVuZ3RoKSB7XHJcbiAgICAgICAgcmV0dXJuO1xyXG4gICAgICB9XHJcblxyXG4gICAgICB0aGlzLmlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICAgICAgdGhpcy5zZWxlY3RlZFJvd0luZGV4ID0gLTE7XHJcbiAgICAgIGxldCBjcnVkRm9ybU1vZGVsID0ge307XHJcbiAgICAgIGNydWRGb3JtTW9kZWxbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IFwiXCI7XHJcbiAgICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgICBpZiAodGhpcy5lZGl0YWJsZUNvbHVtbnMudmlld21vZGUgIT0gXCJUQUJcIikge1xyXG4gICAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLmFkZFJvd0ZpZWxkcyhjb2wsIGNydWRGb3JtTW9kZWwpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuc2VjdGlvbi5mb3JFYWNoKChjb2wxKSA9PiB7XHJcbiAgICAgICAgICBjb2wxLmZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICAgICAgdGhpcy5hZGRSb3dGaWVsZHMoY29sLCBjcnVkRm9ybU1vZGVsKTtcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMucmVnaXN0ZXJGb3JtVmFsdWVDaGFuZ2UodGhpcy5jbGFpbXNGb3JtKTtcclxuICAgICAgY29uc3QgZGF0YSA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgIGRhdGEudW5zaGlmdChjcnVkRm9ybU1vZGVsKTtcclxuXHJcbiAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gY3J1ZEZvcm1Nb2RlbDtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodCh0cnVlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICAgICAgbGV0IGRhdGFUb0VtaXQ6IElGb3JtVXBkYXRlRXZlbnRGb3JtYXQ7XHJcblxyXG5cclxuICAgICAgdGhpcy5jb2x1bW5zYXJyYXkgPSBbXTtcclxuICAgICAgaWYgKHRoaXMuZWRpdGFibGVDb2x1bW5zLnZpZXdtb2RlID09PSBcIlRBQlwiKSB7XHJcbiAgICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5zZWN0aW9uLmZvckVhY2goKGNvbDEpID0+IHtcclxuICAgICAgICAgIGNvbDEuZmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgICAgICB0aGlzLmNvbHVtbnNhcnJheS5wdXNoKGNvbCk7XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9KTtcclxuICAgICAgICBkYXRhVG9FbWl0ID0ge1xyXG4gICAgICAgICAgYWN0aW9uOiBFQWN0aW9uLk9OTE9BRCxcclxuICAgICAgICAgIGNvbHVtbnM6IHRoaXMuY29sdW1uc2FycmF5LFxyXG4gICAgICAgICAgZGF0YTogdGhpcy5kYXRhU291cmNlLmRhdGEsXHJcbiAgICAgICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOiBcIlwiIH0sXHJcbiAgICAgICAgICBmb3JtOiB0aGlzLmNsYWltc0Zvcm0sXHJcbiAgICAgICAgICBjb250cm9sOiB0aGlzLmNvbHVtbnNhcnJheVswXVxyXG4gICAgICAgIH07XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcblxyXG4gICAgICAgIGRhdGFUb0VtaXQgPSB7XHJcbiAgICAgICAgICBhY3Rpb246IEVBY3Rpb24uT05MT0FELFxyXG4gICAgICAgICAgY29sdW1uczogdGhpcy5lZGl0YWJsZUZpZWxkcyxcclxuICAgICAgICAgIGRhdGE6IHRoaXMuZGF0YVNvdXJjZS5kYXRhLFxyXG4gICAgICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzogXCJcIiB9LFxyXG4gICAgICAgICAgZm9ybTogdGhpcy5jbGFpbXNGb3JtLFxyXG4gICAgICAgICAgY29udHJvbDogdGhpcy5lZGl0YWJsZUZpZWxkcy5nZXQoMClcclxuICAgICAgICB9O1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoZGF0YVRvRW1pdCk7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5zdXBwZ3JpZEZvcm0gPSB0aGlzLmNsYWltc0Zvcm07XHJcbiAgICB0aGlzLnNldEZvY3VzKCk7XHJcbiAgfVxyXG5cclxuICBkZWxldGVSb3cgPSAocm93KSA9PiB7XHJcbiAgICBjb25zdCBvcHRpb25zID0ge1xyXG4gICAgICB0aXRsZTogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtYXRpb24sXHJcbiAgICAgIG1lc3NhZ2U6ICh0aGlzLnBhcmVudEZvcm0uZGlydHkgJiYgdGhpcy5kZWxldGVSZXF1ZXN0KSA/IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuY3J1ZEdyaWREZWxldGVTYXZlTXNnIDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtRGVsZXRlTXNnLFxyXG4gICAgICBjYW5jZWxUZXh0OiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNhbmNlbEJ1dHRvblRleHQsXHJcbiAgICAgIGNvbmZpcm1UZXh0OiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNvbmZpcm1UaXRsZVxyXG4gICAgfTtcclxuICAgIHRoaXMuY29uZmlybWF0aW9uRGlhbG9nU2VydmljZS5jb25maXJtKG9wdGlvbnMpO1xyXG4gICAgdGhpcy5jb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLmNvbmZpcm1lZCgpLnN1YnNjcmliZShjb25maXJtZWQgPT4ge1xyXG4gICAgICBpZiAoY29uZmlybWVkKSB7XHJcbiAgICAgICAgaWYgKHRoaXMuZGVsZXRlUmVxdWVzdCkge1xyXG4gICAgICAgICAgdGhpcy5oZWxwZXIuZGVsZXRlRGF0YSh0aGlzLmRlbGV0ZVJlcXVlc3QsIHRoaXMudW5pcXVlSWRlbnRpZmllciwgcm93KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgICAgICAgIGlmIChyZXNwb25zZSA9PSB0cnVlKSB7XHJcbiAgICAgICAgICAgICAgdGhpcy5yZW1vdmVSb3dGcm9tRGF0YVNvdXJjZShyb3cpO1xyXG4gICAgICAgICAgICAgIHRoaXMuZGF0YSA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgICAgICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgICAgICAgICAgaWYgKHRoaXMucGFyZW50Rm9ybS5kaXJ0eSkge1xyXG4gICAgICAgICAgICAgICAgLy8gQWZ0ZXIgRGVsZXRlIEV2ZW50IEVtaXR0ZXJ2XHJcbiAgICAgICAgICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHsgYWN0aW9uOiBFQWN0aW9uLkRFTEVURUFORFNBVkUsIGNvbHVtbnM6IHRoaXMuZWRpdGFibGVGaWVsZHMsIGRhdGE6IHJvdyB9KTtcclxuICAgICAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5TdWNjZXNzKHRoaXMucmVzb3VyY2UuZGVsZXRlU3VjY2Vzcyk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIHRoaXMuc2V0Rm9jdXMoJ3NlYXJjaElucHV0Jyk7XHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihyZXNwb25zZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICB0aGlzLnJlbW92ZVJvd0Zyb21EYXRhU291cmNlKHJvdyk7XHJcbiAgICAgICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgICAgICAvLyBBZnRlciBEZWxldGUgRXZlbnQgRW1pdHRlclxyXG4gICAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7IGFjdGlvbjogRUFjdGlvbi5ERUxFVEUsIGNvbHVtbnM6IHRoaXMuZWRpdGFibGVGaWVsZHMsIGRhdGE6IHJvdyB9KTtcclxuICAgICAgICAgIHRoaXMuc2V0Rm9jdXMoJ3NlYXJjaElucHV0Jyk7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgcmVtb3ZlUm93RnJvbURhdGFTb3VyY2UgPSAocm93KSA9PiB7XHJcbiAgICBjb25zdCBpbmRleCA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhLmluZGV4T2Yocm93KTtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhXTtcclxuICB9XHJcblxyXG4gIG9uQ2hhbmdlKGU6IEV2ZW50LCB2YWx1ZTogYW55KSB7IH1cclxuXHJcbiAgcm93c2F2ZSA9IChyb3cpID0+IHtcclxuICAgIGlmICh0aGlzLmNsYWltc0Zvcm0uaW52YWxpZCkge1xyXG4gICAgICBPYmplY3QudmFsdWVzKHRoaXMuY2xhaW1zRm9ybS5jb250cm9scykuZm9yRWFjaChjb250cm9sID0+IHtcclxuICAgICAgICBpZiAoY29udHJvbC5lcnJvcnMgJiYgY29udHJvbC5lcnJvcnMucmVxdWlyZWQpXHJcbiAgICAgICAgICBjb250cm9sLm1hcmtBc1RvdWNoZWQoKTtcclxuICAgICAgfSk7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIC8vIEJlZm9yIFNhdmUgRXZlbnQgRW1pdHRlclxyXG4gICAgbGV0IG9iakRhdGFUb0VtaXQ6IElGb3JtVXBkYXRlRXZlbnRGb3JtYXQ7XHJcblxyXG5cclxuICAgIHRoaXMuY29sdW1uc2FycmF5ID0gW107XHJcbiAgICBpZiAodGhpcy5lZGl0YWJsZUNvbHVtbnMudmlld21vZGUgPT09IFwiVEFCXCIpIHtcclxuICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5zZWN0aW9uLmZvckVhY2goKGNvbDEpID0+IHtcclxuICAgICAgICBjb2wxLmZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICAgIHRoaXMuY29sdW1uc2FycmF5LnB1c2goY29sKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfSk7XHJcbiAgICAgIG9iakRhdGFUb0VtaXQgPSB7XHJcbiAgICAgICAgYWN0aW9uOiBFQWN0aW9uLkJFRk9SRVNBVkUsXHJcbiAgICAgICAgY29sdW1uczogdGhpcy5jb2x1bW5zYXJyYXksXHJcbiAgICAgICAgZGF0YTogdGhpcy5jbGFpbXNGb3JtLmdldFJhd1ZhbHVlKCksXHJcbiAgICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzogXCJcIiB9LFxyXG4gICAgICAgIGZvcm06IHRoaXMuY2xhaW1zRm9ybSxcclxuICAgICAgICBjb250cm9sOiB0aGlzLmNvbHVtbnNhcnJheVswXVxyXG4gICAgICB9O1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcblxyXG4gICAgICBvYmpEYXRhVG9FbWl0ID0ge1xyXG4gICAgICAgIGFjdGlvbjogRUFjdGlvbi5CRUZPUkVTQVZFLFxyXG4gICAgICAgIGNvbHVtbnM6IHRoaXMuZWRpdGFibGVGaWVsZHMsXHJcbiAgICAgICAgZGF0YTogdGhpcy5kYXRhU291cmNlLmRhdGEsXHJcbiAgICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzogXCJcIiB9LFxyXG4gICAgICAgIGZvcm06IHRoaXMuY2xhaW1zRm9ybSxcclxuICAgICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlRmllbGRzLmdldCgwKVxyXG4gICAgICB9O1xyXG4gICAgfVxyXG5cclxuXHJcbiAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KG9iakRhdGFUb0VtaXQpO1xyXG4gICAgaWYgKHRoaXMuY2xhaW1zRm9ybS5pbnZhbGlkKSB7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIGlmICghb2JqRGF0YVRvRW1pdC5lcnJvci5pc0Vycm9yKSB7XHJcbiAgICAgIGlmICghdGhpcy5pc0VkaXRGb3JtKSB7XHJcbiAgICAgICAgY29uc3QgbWluVW5pcXVlSWRlbnRpZmllciA9IE1hdGgubWluLmFwcGx5KG51bGwsIHRoaXMuZGF0YVNvdXJjZS5kYXRhLm1hcCgoZGF0YSkgPT4gZGF0YVt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdKSk7XHJcbiAgICAgICAgaWYgKG1pblVuaXF1ZUlkZW50aWZpZXIgPCAwKSB7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gbWluVW5pcXVlSWRlbnRpZmllciAtIDE7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPSAtMTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgaWYgKHRoaXMuZWRpdGFibGVDb2x1bW5zLnZpZXdtb2RlICE9IFwiVEFCXCIpIHtcclxuICAgICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5yb3dTYXZlRmllbGRzKGNvbCk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5zZWN0aW9uLmZvckVhY2goKGNvbDEpID0+IHtcclxuICAgICAgICAgIGNvbDEuZmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgICAgICB0aGlzLnJvd1NhdmVGaWVsZHMoY29sKTtcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcblxyXG4gICAgICB0aGlzLmN1c3RvbUNvbHVtblJlbmRlcmVyLmVtaXQodGhpcy5leHBhbmRlZEVsZW1lbnQpO1xyXG4gICAgICBsZXQgc2VydmVyUmVxdWVzdDogSVJlcXVlc3QgPSB1bmRlZmluZWQ7XHJcbiAgICAgIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YTtcclxuICAgICAgaWYgKHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA+IC0xKSB7XHJcbiAgICAgICAgc2VydmVyUmVxdWVzdCA9IHRoaXMuZWRpdFJlcXVlc3Q7XHJcbiAgICAgICAgZGF0YVt0aGlzLnNlbGVjdGVkUm93SW5kZXhdID0gdGhpcy5leHBhbmRlZEVsZW1lbnQ7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgc2VydmVyUmVxdWVzdCA9IHRoaXMuY3JlYXRlUmVxdWVzdDtcclxuICAgICAgfVxyXG5cclxuICAgICAgaWYgKHRoaXMuZGF0YU5vZGVOYW1lID09PSAnZmllbGRsaXN0Jykge1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gc2VydmVyUmVxdWVzdC5ib2R5O1xyXG4gICAgICB9XHJcblxyXG4gICAgICBpZiAoc2VydmVyUmVxdWVzdCAhPSBudWxsICYmIHRoaXMuZXhwYW5kZWRFbGVtZW50KSB7XHJcbiAgICAgICAgbGV0IHNlbGVjdGVkUm93SW5kZXggPSB0aGlzLnNlbGVjdGVkUm93SW5kZXg7XHJcbiAgICAgICAgdGhpcy5oZWxwZXIuc2F2ZURhdGEoc2VydmVyUmVxdWVzdCwgdGhpcy5leHBhbmRlZEVsZW1lbnQpLnN1YnNjcmliZShcclxuICAgICAgICAgIChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgICBpZiAocmVzcG9uc2UgfHwgcmVzcG9uc2UgPT0gdHJ1ZSB8fCByZXNwb25zZS5tc2dTdGF0dXMubXNnU3RhdHVzQ2QgPT09ICdTdWNjZXNzJykge1xyXG4gICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5tYXJrQXNQcmlzdGluZSgpO1xyXG4gICAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5tYXJrQXNVbnRvdWNoZWQoKTtcclxuXHJcbiAgICAgICAgICAgICAgaWYgKHNlbGVjdGVkUm93SW5kZXggPiAtMSlcclxuICAgICAgICAgICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gZGF0YTtcclxuICAgICAgICAgICAgICBlbHNlIHRoaXMuZ2V0RGF0YSgpO1xyXG5cclxuICAgICAgICAgICAgICBzZWxlY3RlZFJvd0luZGV4ID0gLTE7XHJcbiAgICAgICAgICAgICAgLy8gQWZ0ZXIgc2F2ZSBFdmVudCBFbWl0dGVyXHJcbiAgICAgICAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7IGFjdGlvbjogRUFjdGlvbi5BREQsIGNvbHVtbnM6IHRoaXMuZWRpdGFibGVGaWVsZHMsIGRhdGE6IHRoaXMuZXhwYW5kZWRFbGVtZW50IH0pO1xyXG4gICAgICAgICAgICAgIHRoaXMuc2hvd1BvcHVwID0gZmFsc2U7XHJcbiAgICAgICAgICAgICAgdGhpcy5zZXRGb2N1cygnc2VhcmNoSW5wdXQnKTtcclxuXHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihyZXNwb25zZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0sXHJcbiAgICAgICAgICAoZXJyKSA9PiB7XHJcbiAgICAgICAgICAgIHRoaXMuZ2V0RGF0YSgpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICk7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKGRhdGEpO1xyXG4gICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gZGF0YTtcclxuICAgICAgICAvLyBBZnRlciBzYXZlIEV2ZW50IEVtaXR0ZXJcclxuICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHsgYWN0aW9uOiBFQWN0aW9uLkFERCwgY29sdW1uczogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YTogdGhpcy5leHBhbmRlZEVsZW1lbnQgfSk7XHJcbiAgICAgICAgdGhpcy5zZXRGb2N1cygnc2VhcmNoSW5wdXQnKTtcclxuICAgICAgICAvLyBGb3Igc2F2ZSBhbmQgY29udGludWUgZnV0dXJlIGltcGxlbWVudGF0aW9uXHJcbiAgICAgICAgLy90aGlzLmFkZFJvdygpO1xyXG4gICAgICB9XHJcbiAgICAgIC8vIGZvciBTYXZlXHJcbiAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICAgICAgdGhpcy5jbGFpbXNGb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLkVycm9yKG9iakRhdGFUb0VtaXQuZXJyb3IubXNnKTtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5pc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgfVxyXG5cclxuICAvLyBVSSB0b2FzdCBub3RpZmljYXRpb25zXHJcbiAgVUlfbm90aWZpY2F0aW9ucyhzdGF0dXM6IHN0cmluZywgbWVzc2FnZTogc3RyaW5nKSB7XHJcbiAgICB0aGlzLmNsb3NlRWRpdCgnVUlfbm90aWZpY2F0aW9ucycpO1xyXG4gIH1cclxuXHJcbiAgY2xvc2VFeHBhbmRSb3cgPSAocm93KSA9PiB7XHJcbiAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICghdGhpcy5pc0VkaXRGb3JtKSB7XHJcbiAgICAgIGxldCBkYXRhRGVmID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgY29uc3Qgcm93SWQgPSByb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXTtcclxuICAgICAgbGV0IGluZGV4ID0gLTE7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgZGF0YURlZi5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmIChkYXRhRGVmW2ldW3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPT09IHJvd0lkKSB7XHJcbiAgICAgICAgICBpbmRleCA9IGk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgZGF0YURlZi5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhRGVmXTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVGb3JtSGVpZ2h0KGZhbHNlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICB9XHJcblxyXG4gIGV4cGFuZFJvdyA9IChpbmRleCwgcm93KSA9PiB7XHJcbiAgICBpZiAodGhpcy5pc1BvcHVwVmlzaWJsZSkge1xyXG4gICAgICB0aGlzLnNob3dQb3B1cCA9IHRydWU7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKE9iamVjdC5rZXlzKHRoaXMuY2xhaW1zRm9ybS5jb250cm9scykubGVuZ3RoKSB7XHJcbiAgICAgIGxldCBkYXRhRGVmID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgZGF0YURlZi5zcGxpY2UoMCwgMSk7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFEZWZdO1xyXG4gICAgfVxyXG4gICAgdGhpcy5pc0VkaXRGb3JtID0gdHJ1ZTtcclxuICAgIGlmICh0aGlzLmRhdGFOb2RlTmFtZSA9PT0gJ2ZpZWxkbGlzdCcpIHtcclxuXHJcbiAgICAgIHJvdy5zZWxlY3RlZGZpZWxkVHlwZSA9IHJvdy5maWVsZFR5cGUudmFsdWU7XHJcbiAgICAgIHJvdy5yZXF1aXJlZCA9IHJvdy5yZXF1aXJlZCA9PSAnVHJ1ZScgPyB0cnVlIDogZmFsc2U7XHJcbiAgICAgIHJvdy5kZWxldGUgPSByb3cuZGVsZXRlID09ICdUcnVlJyA/IHRydWUgOiBmYWxzZTtcclxuICAgICAgcm93LmZhc1JlcG9ydGFibGUgPSByb3cuZmFzUmVwb3J0YWJsZSA9PSAnVHJ1ZScgPyB0cnVlIDogZmFsc2U7XHJcblxyXG5cclxuICAgIH1cclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IHRoaXMuZGF0YVNvdXJjZS5maWx0ZXJlZERhdGEuaW5kZXhPZihyb3cpO1xyXG4gICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSB0aGlzLmV4cGFuZGVkRWxlbWVudCA9PT0gcm93ID8gbnVsbCA6IHJvdztcclxuICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgaWYgKCEodGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IG51bGwpKSB7XHJcbiAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKHRoaXMudW5pcXVlSWRlbnRpZmllciwgbmV3IEZvcm1Db250cm9sKHJvd1t0aGlzLnVuaXF1ZUlkZW50aWZpZXJdKSk7XHJcbiAgICAgIGlmICh0aGlzLmVkaXRhYmxlQ29sdW1ucy52aWV3bW9kZSAhPSBcIlRBQlwiKSB7XHJcbiAgICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kUm93RmllbGRzKGNvbCk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5zZWN0aW9uLmZvckVhY2goKGNvbDEpID0+IHtcclxuICAgICAgICAgIGNvbDEuZmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZFJvd0ZpZWxkcyhjb2wpO1xyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVGb3JtSGVpZ2h0KHRydWUsIHRoaXMudGFibGVIZWlnaHQpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5yZWdpc3RlckZvcm1WYWx1ZUNoYW5nZSh0aGlzLmNsYWltc0Zvcm0pO1xyXG4gICAgLy8gRWRpdCBFdmVudCBkaXNwYXRjaGVyXHJcbiAgICBsZXQgb2JqRGF0YVRvRW1pdDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdDtcclxuXHJcbiAgICB0aGlzLmNvbHVtbnNhcnJheSA9IFtdO1xyXG4gICAgaWYgKHRoaXMuZWRpdGFibGVDb2x1bW5zLnZpZXdtb2RlID09PSBcIlRBQlwiKSB7XHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuc2VjdGlvbi5mb3JFYWNoKChjb2wxKSA9PiB7XHJcbiAgICAgICAgY29sMS5maWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLmNvbHVtbnNhcnJheS5wdXNoKGNvbCk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH0pO1xyXG4gICAgICBvYmpEYXRhVG9FbWl0ID0ge1xyXG4gICAgICAgIGFjdGlvbjogRUFjdGlvbi5FRElULFxyXG4gICAgICAgIGNvbHVtbnM6IHRoaXMuY29sdW1uc2FycmF5LFxyXG4gICAgICAgIGRhdGE6IHRoaXMuZXhwYW5kZWRFbGVtZW50LFxyXG4gICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6IFwiXCIgfSxcclxuICAgICAgICBmb3JtOiB0aGlzLmNsYWltc0Zvcm0sXHJcbiAgICAgICAgY29udHJvbDogdGhpcy5jb2x1bW5zYXJyYXlbMF1cclxuICAgICAgfTtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG5cclxuICAgICAgb2JqRGF0YVRvRW1pdCA9IHtcclxuICAgICAgICBhY3Rpb246IEVBY3Rpb24uRURJVCxcclxuICAgICAgICBjb2x1bW5zOiB0aGlzLmVkaXRhYmxlRmllbGRzLFxyXG4gICAgICAgIGRhdGE6IHRoaXMuZXhwYW5kZWRFbGVtZW50LFxyXG4gICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6IFwiXCIgfSxcclxuICAgICAgICBmb3JtOiB0aGlzLmNsYWltc0Zvcm0sXHJcbiAgICAgICAgY29udHJvbDogdGhpcy5lZGl0YWJsZUZpZWxkcy5nZXQoMClcclxuICAgICAgfTtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KG9iakRhdGFUb0VtaXQpO1xyXG4gICAgdGhpcy5zdXBwZ3JpZEZvcm0gPSB0aGlzLmNsYWltc0Zvcm07XHJcbiAgICB0aGlzLnNldEZvY3VzKCk7XHJcbiAgfVxyXG5cclxuICBiaW5kT3B0aW9ucyA9ICgpID0+IHtcclxuICAgIHRoaXMuZGlzcGxheWVkQ29sdW1ucyA9IHRoaXMuY29sdW1ucztcclxuICAgIGlmICh0aGlzLmVkaXRhYmxlRmllbGRzLnZpZXdtb2RlICE9IHRoaXMudmlld01vZGUpIHtcclxuXHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmZpZWxkT3B0aW9ucy5tYXAob2JqID0+ICh7IC4uLm9iaiB9KSk7XHJcbiAgICAgIHRoaXMuZWRpdGFibGVDb2x1bW5zID0gdGhpcy5maWVsZE9wdGlvbnMubWFwKG9iaiA9PiAoeyAuLi5vYmogfSkpO1xyXG5cclxuICAgIH1cclxuICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG5cclxuICAgIGlmICh0aGlzLnNvdXJjZVJlcXVlc3QpIHtcclxuICAgICAgdGhpcy5nZXREYXRhKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi50aGlzLmRhdGFdO1xyXG4gICAgICB0aGlzLnBhZ2luYXRpb25PcHRpb25zID0gdGhpcy5wYWdlU2l6ZU9wdGlvbnM7IC8vIHBhZ2Ugc2l6ZSBvcHRpb25zXHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5wYWdpbmF0b3IgPSB0aGlzLnBhZ2luYXRvcjsgLy8gcGFnaW5hdGlvblxyXG4gICAgICB0aGlzLmxvYWRlZCA9IHRydWU7XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLmRpc3BsYXllZENvbHVtbnMubGVuZ3RoID09PSAwKSB7XHJcbiAgICAgIC8vLy8gZnV0dXJlIEltcGxlbWVudGF0aW9uXHJcbiAgICB9XHJcblxyXG4gIH1cclxuXHJcbiAgZ2V0RGF0YSA9ICgpID0+IHtcclxuICAgIHRoaXMuaGVscGVyLmdldERhdGEodGhpcy5zb3VyY2VSZXF1ZXN0KS5zdWJzY3JpYmUoKHJlc3BvbnNlKSA9PiB7XHJcbiAgICAgIGlmICh0aGlzLmRhdGFOb2RlTmFtZSA9PT0gJ2ZpZWxkbGlzdCcpIHtcclxuICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHJlc3BvbnNlLmZpZWxkTGlzdC5fZW1iZWRkZWQubGlzdHJvdztcclxuICAgICAgICB0aGlzLmVkaXRhYmxlZmllbGRzQXJyYXkgPSByZXNwb25zZS5maWVsZExpc3QuX2VtYmVkZGVkLmxpc3Ryb3c7XHJcbiAgICAgICAgdGhpcy5lZGl0YWJsZWZpZWxkc0FycmF5LmZvckVhY2goKGZpZWxkKSA9PiB7XHJcbiAgICAgICAgICBmaWVsZC5zZWxlY3RlZGZpZWxkVHlwZSA9IGZpZWxkLmZpZWxkVHlwZS50ZXh0O1xyXG4gICAgICAgICAgZmllbGQuU2VsZWN0ZWRmaWVsZElkID0gZmllbGQuZmllbGRUeXBlLnZhbHVlO1xyXG4gICAgICAgIH0pO1xyXG5cclxuICAgICAgfVxyXG5cclxuICAgICAgZWxzZSBpZiAodGhpcy5kYXRhTm9kZU5hbWUgPT09ICdpbmRleGxpc3QnKSB7XHJcbiAgICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSByZXNwb25zZS5pbmRleExpc3QuX2VtYmVkZGVkLmxpc3Ryb3c7XHJcblxyXG4gICAgICB9XHJcblxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLmRhdGFOb2RlTmFtZV07XHJcbiAgICAgIH1cclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoeyBhY3Rpb246IEVBY3Rpb24uT05SRU5ERVIsIGRhdGE6IHRoaXMuZGF0YVNvdXJjZS5kYXRhIH0pO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZGF0YSkgPT4geyB9XHJcblxyXG4gIHJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKGZvcm1Hcm91cDogRm9ybUdyb3VwKSB7XHJcbiAgICBpZiAodGhpcy5pc1BvcHVwVmlzaWJsZSAmJiB0aGlzLmVkaXRhYmxlQ29sdW1ucy52aWV3bW9kZSA9PT0gXCJUQUJcIikge1xyXG4gICAgICB0aGlzLmNvbHVtbnNhcnJheSA9IFtdO1xyXG5cclxuICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5zZWN0aW9uLmZvckVhY2goKGNvbDEpID0+IHtcclxuICAgICAgICBjb2wxLmZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICAgIHRoaXMuY29sdW1uc2FycmF5LnB1c2goY29sKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfSk7XHJcbiAgICAgIGZvcm1Hcm91cC52YWx1ZUNoYW5nZXMuc3Vic2NyaWJlKCgpID0+IHtcclxuICAgICAgICBsZXQgb2JqRGF0YVRvRW1pdDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdCA9IHtcclxuICAgICAgICAgIGFjdGlvbjogRUFjdGlvbi5GT1JNRElSVFksXHJcbiAgICAgICAgICBjb2x1bW5zOiB0aGlzLmNvbHVtbnNhcnJheSxcclxuICAgICAgICAgIGRhdGE6IHRoaXMuc3VwcGdyaWRGb3JtLmdldFJhd1ZhbHVlKCksXHJcbiAgICAgICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOiBcIlwiIH0sXHJcbiAgICAgICAgICBmb3JtOiB0aGlzLnN1cHBncmlkRm9ybSxcclxuICAgICAgICAgIGNvbnRyb2w6IHRoaXMuY29sdW1uc2FycmF5WzBdXHJcbiAgICAgICAgfTtcclxuICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KG9iakRhdGFUb0VtaXQpO1xyXG4gICAgICAgIHRoaXMucGFyZW50Rm9ybS5tYXJrQXNEaXJ0eSgpO1xyXG4gICAgICB9KTtcclxuICAgIH1cclxuXHJcblxyXG5cclxuICAgIGVsc2Uge1xyXG5cclxuICAgICAgZm9ybUdyb3VwLnZhbHVlQ2hhbmdlcy5zdWJzY3JpYmUoKCkgPT4ge1xyXG4gICAgICAgIGxldCBvYmpEYXRhVG9FbWl0OiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0ID0ge1xyXG4gICAgICAgICAgYWN0aW9uOiBFQWN0aW9uLkZPUk1ESVJUWSxcclxuICAgICAgICAgIGNvbHVtbnM6IHRoaXMuZWRpdGFibGVGaWVsZHMsXHJcbiAgICAgICAgICBkYXRhOiB0aGlzLmNsYWltc0Zvcm0uZ2V0UmF3VmFsdWUoKSxcclxuICAgICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6IFwiXCIgfSxcclxuICAgICAgICAgIGZvcm06IHRoaXMuY2xhaW1zRm9ybSxcclxuICAgICAgICAgIGNvbnRyb2w6IHRoaXMuZWRpdGFibGVGaWVsZHMuZ2V0KDApXHJcbiAgICAgICAgfTtcclxuICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KG9iakRhdGFUb0VtaXQpO1xyXG4gICAgICAgIHRoaXMucGFyZW50Rm9ybS5tYXJrQXNEaXJ0eSgpO1xyXG4gICAgICB9KTtcclxuICAgIH1cclxuXHJcbiAgfVxyXG5cclxuICBpc1RvU2hvd1JvdyA9IChpbmRleDogbnVtYmVyLCByb3c6IGFueSkgPT4ge1xyXG4gICAgaWYgKCEocm93W3RoaXMudW5pcXVlQ29sdW1uXSkpIHtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHRydWU7XHJcbiAgfVxyXG5cclxuICBzZXRGb2N1cyA9IChpZDogc3RyaW5nID0gXCJzYXZlQnRuXCIpID0+IHtcclxuICAgIHNldFRpbWVvdXQoKCkgPT4ge1xyXG4gICAgICBsZXQgZWxlbWVudCA9IHRoaXMuZWxSZWYubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCcjJyArIGlkKTtcclxuICAgICAgaWYgKGVsZW1lbnQpXHJcbiAgICAgICAgdGhpcy5lbFJlZi5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJyMnICsgaWQpLmZvY3VzKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG4gIHJvd1NhdmVGaWVsZHMoY29sOiBhbnkpIHtcclxuICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPSB0aGlzLnVuaXF1ZUlkZW50aWZpZXIudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICBsZXQgcm93ID0gdGhpcy5jbGFpbXNGb3JtLmdldFJhd1ZhbHVlKCk7XHJcbiAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgbGV0IGRyb3Bkb3duRmllbGRQcm9wID0gKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKTtcclxuICAgICAgICBsZXQgZmlsdGVyZWRSZWNvcmQgPSAoZHJvcGRvd25GaWVsZFByb3Aub3B0aW9ucyBhcyBBcnJheTx7IGxhYmVsOiAnJywgdmFsdWU6ICcnLCBpY29uU3JjOiAnJyB9PikuZmlsdGVyKG9wdGlvbiA9PiB7IHJldHVybiBvcHRpb24udmFsdWUgPT0gcm93W2Ryb3Bkb3duRmllbGRQcm9wLm5hbWVdIH0pO1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07XHJcbiAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbZHJvcGRvd25GaWVsZFByb3Audmlld1ZhbHVlXSA9IGZpbHRlcmVkUmVjb3JkLmxlbmd0aCA+IDAgPyBmaWx0ZXJlZFJlY29yZFswXS5sYWJlbCA6ICcnO1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2Ryb3Bkb3duRmllbGRQcm9wLnZhbHVlUHJvcGVydHldID0gcm93W2Ryb3Bkb3duRmllbGRQcm9wLnZhbHVlUHJvcGVydHldO1xyXG4gICAgICB9IGVsc2UgaWYgKGNvbC5maWVsZFR5cGUgPT0gRUZpZWxkc1R5cGUuY29kZUxvb2t1cCB8fCBjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLnN1cHBsZW1lbnRhbEdyaWQpIHtcclxuXHJcbiAgICAgICAgaWYgKHJvdyAmJiBBcnJheS5pc0FycmF5KHJvd1tjb2wubmFtZV0pKSB7XHJcblxyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gcm93W2NvbC5uYW1lXTtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0gPSByb3dbY29sLm5hbWVdLm1hcChmdW5jdGlvbiAoYSkgeyByZXR1cm4gYS5zaG9ydENvZGUgKyBcIiBcIiArIGEuZGVzYyB9KS5qb2luKCcsJyk7XHJcbiAgICAgICAgICByb3dbY29sLm5hbWVdLmZvckVhY2goZWxlbWVudCA9PiB7XHJcblxyXG4gICAgICAgICAgICBjb25zdCBmaWx0ZXJlZFZhbHVlID0gcm93W2NvbC5uYW1lXS5maWx0ZXIoKHgpID0+ICh4LmlkID09PSBlbGVtZW50LmlkKSk7XHJcbiAgICAgICAgICAgIGlmICghZmlsdGVyZWRWYWx1ZSB8fCBmaWx0ZXJlZFZhbHVlLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC52YWx1ZVByb3BlcnR5XS5wdXNoKGVsZW1lbnQpO1xyXG5cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gcm93W2NvbC5uYW1lXTtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0gPSByb3dbY29sLm5hbWVdLnNob3J0Q29kZSArIFwiIFwiICsgcm93W2NvbC5uYW1lXS5kZXNjO1xyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLnZhbHVlUHJvcGVydHldID0gcm93W2NvbC5uYW1lXS5pZDtcclxuXHJcbiAgICAgICAgfVxyXG5cclxuXHJcblxyXG5cclxuICAgICAgfVxyXG4gICAgICBlbHNlIGlmIChjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLm9yZ2hMb29rdXApIHtcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0gPSByb3dbY29sLm5hbWVdLnNob3J0Q29kZSArIFwiIFwiICsgcm93W2NvbC5uYW1lXS5kZXNjO1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC52YWx1ZVByb3BlcnR5XSA9IHJvd1tjb2wubmFtZV0uaWQ7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSBpZiAoY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5jcnVkTG9va3VwKSB7XHJcbiAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gcm93W2NvbC5uYW1lXTtcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdID0gcm93W2NvbC5uYW1lXS5uYW1lO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2UgaWYgKGNvbC5maWVsZFR5cGUgPT0gRUZpZWxkc1R5cGUudXNlckxvb2t1cCkge1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07XHJcbiAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLmxhYmVsXSA9IHJvd1tjb2wubmFtZV0ubmFtZTtcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wudmFsdWVQcm9wZXJ0eV0gPSByb3dbY29sLm5hbWVdLmlkO1xyXG4gICAgICB9IGVsc2UgaWYgKGNvbC5maWVsZFR5cGUgPT0gRUZpZWxkc1R5cGUuZHhjRGF0ZSkge1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07IC8vLy8gdGhpcy5kYXRlSGVscGVyLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHJvd1tjb2wubmFtZV0sIChjb2wgYXMgSURhdGVQcm9wZXJ0aWVzKS5mb3JtYXQpO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGV4cGFuZFJvd0ZpZWxkcyhjb2w6IGFueSkge1xyXG4gICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9uJykge1xyXG4gICAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgPT09IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLnZhbHVlUHJvcGVydHldID0gMDtcclxuICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSxcclxuICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuY29kZUxvb2t1cCAmJiAhKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSBpbnN0YW5jZW9mIE9iamVjdCkpIHtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHsgaWQ6IHBhcnNlSW50KHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSksIHNob3J0Q29kZTogXCJcIiwgZGVzYzogdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLmxhYmVsXSwgY29kZVRhYmxlOiBcIlwiLCByZWxhdGVkU2hvcnRDb2RlOiBcIlwiIH07XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5zdXBwbGVtZW50YWxHcmlkICYmICEodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdIGluc3RhbmNlb2YgT2JqZWN0KSkge1xyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0geyBpZDogcGFyc2VJbnQodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdKSwgc2hvcnRDb2RlOiBcIlwiLCBkZXNjOiB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdLCBjb2RlVGFibGU6IFwiXCIsIHJlbGF0ZWRTaG9ydENvZGU6IFwiXCIgfTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLm9yZ2hMb29rdXAgJiYgISh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gaW5zdGFuY2VvZiBPYmplY3QpKSB7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB7IGlkOiBwYXJzZUludCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0pLCBzaG9ydENvZGU6IFwiXCIsIGRlc2M6IHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0sIGNvZGVUYWJsZTogXCJcIiwgcmVsYXRlZFNob3J0Q29kZTogXCJcIiB9O1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuY3J1ZExvb2t1cCAmJiAhKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSBpbnN0YW5jZW9mIE9iamVjdCkpIHtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHsgbmFtZTogdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLmxhYmVsXSB9O1xyXG4gICAgICAgIH1cclxuICAgICAgICBlbHNlXHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV07XHJcblxyXG4gICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5kcm9wZG93bikge1xyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS52aWV3VmFsdWVdID0gdGhpcy5leHBhbmRlZEVsZW1lbnRbKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS52aWV3VmFsdWVdO1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmR4Y0RhdGUpIHtcclxuICAgICAgICAgIC8vIC8vIGxldCBkYXRlID0gdGhpcy5kYXRlSGVscGVyLmNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0KG5ldyBEYXRlKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSkpO1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGFkZFJvd0ZpZWxkcyhjb2w6IGFueSwgY3J1ZEZvcm1Nb2RlbDogYW55KSB7XHJcbiAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgIT09ICdhY3Rpb24nKSB7XHJcbiAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSA9PT0gdGhpcy51bmlxdWVJZGVudGlmaWVyLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC52YWx1ZVByb3BlcnR5XSA9IDA7XHJcbiAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgwLFxyXG4gICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIGNydWRGb3JtTW9kZWxbY29sLm5hbWVdID0gJyc7XHJcbiAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICBjcnVkRm9ybU1vZGVsWyhjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykudmlld1ZhbHVlXSA9ICcnO1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLm9wdGlvbnMubGVuZ3RoIDwgMSA/ICcnIDogKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS5vcHRpb25zWzBdLnZhbHVlLFxyXG4gICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcblxyXG4gICAgICAgICAgaWYgKChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykuaXNBcHBseUNoYW5nZUV2ZW50KSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGNvbnRyb2wgPSBjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcztcclxuICAgICAgICAgICAgY29uc3QgZm9ybUNvbnRyb2xVcGRhdGVyID0gdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXI7XHJcbiAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5nZXQoY29sLm5hbWUpLnZhbHVlQ2hhbmdlcy5zdWJzY3JpYmUoKGRhdGEpID0+IHtcclxuICAgICAgICAgICAgICB0aGlzLnBhcmVudEZvcm0ubWFya0FzRGlydHkoKTtcclxuICAgICAgICAgICAgICBmb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7IGFjdGlvbjogRUFjdGlvbi5DSEFOR0UsIGNvbHVtbnM6IHRoaXMuZWRpdGFibGVGaWVsZHMsIGRhdGE6IGRhdGEsIGNvbnRyb2w6IGNvbnRyb2wsIGZvcm06IHRoaXMuY2xhaW1zRm9ybSB9KTtcclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH0gZWxzZSBpZiAoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuY2hlY2tib3gpIHtcclxuICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woKGNvbCBhcyBJQ2hlY2tib3hQcm9wZXJ0aWVzKS5jaGVja2VkLFxyXG4gICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2UgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNydWRMb29rdXApIHtcclxuICAgICAgICAgIGNydWRGb3JtTW9kZWxbY29sLm5hbWVdID0ge307XHJcbiAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKGNydWRGb3JtTW9kZWxbY29sLm5hbWVdLFxyXG4gICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2UgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNvZGVMb29rdXAgfHwgY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuc3VwcGxlbWVudGFsR3JpZCB8fCBjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS51c2VyTG9va3VwKSB7XHJcbiAgICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSA9IHt9O1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbChjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG5cclxuICAgICAgICAgIGlmICgoY29sIGFzIElDb2RlTG9va3VwUHJvcGVydGllcykuaXNBcHBseUNoYW5nZUV2ZW50KSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGNvbnRyb2wgPSBjb2wgYXMgSUNvZGVMb29rdXBQcm9wZXJ0aWVzO1xyXG4gICAgICAgICAgICBjb25zdCBmb3JtQ29udHJvbFVwZGF0ZXIgPSB0aGlzLmZvcm1Db250cm9sVXBkYXRlcjtcclxuICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmdldChjb2wubmFtZSkudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoZGF0YSkgPT4ge1xyXG4gICAgICAgICAgICAgIHRoaXMucGFyZW50Rm9ybS5tYXJrQXNEaXJ0eSgpO1xyXG4gICAgICAgICAgICAgIGZvcm1Db250cm9sVXBkYXRlci5lbWl0KHsgYWN0aW9uOiBFQWN0aW9uLkNIQU5HRSwgY29sdW1uczogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YTogZGF0YSwgY29udHJvbDogY29udHJvbCwgZm9ybTogdGhpcy5jbGFpbXNGb3JtIH0pO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBlbHNlIGlmIChjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5vcmdoTG9va3VwKSB7XHJcbiAgICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSA9IHt9O1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbChjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG5cclxuICAgICAgICAgIGlmICgoY29sIGFzIElPcmdoTG9va3VwUHJvcGVydGllcykuaXNBcHBseUNoYW5nZUV2ZW50KSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGNvbnRyb2wgPSBjb2wgYXMgSU9yZ2hMb29rdXBQcm9wZXJ0aWVzO1xyXG4gICAgICAgICAgICBjb25zdCBmb3JtQ29udHJvbFVwZGF0ZXIgPSB0aGlzLmZvcm1Db250cm9sVXBkYXRlcjtcclxuICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmdldChjb2wubmFtZSkudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoZGF0YSkgPT4ge1xyXG4gICAgICAgICAgICAgIHRoaXMucGFyZW50Rm9ybS5tYXJrQXNEaXJ0eSgpO1xyXG4gICAgICAgICAgICAgIGZvcm1Db250cm9sVXBkYXRlci5lbWl0KHsgYWN0aW9uOiBFQWN0aW9uLkNIQU5HRSwgY29sdW1uczogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YTogZGF0YSwgY29udHJvbDogY29udHJvbCwgZm9ybTogdGhpcy5jbGFpbXNGb3JtIH0pO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgnJyxcclxuICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbn1cclxuIl19