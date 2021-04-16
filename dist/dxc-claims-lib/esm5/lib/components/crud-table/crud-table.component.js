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
        var _this = this;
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
                    this.expandedElement[col.name] = { id: parseInt(this.expandedElement[col.name]), shortCode: "", desc: this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                }
                else
                    this.expandedElement[col.name] = this.expandedElement[col.name];
                if (col.fieldType == this.fieldsType.dropdown) {
                    this.expandedElement[((/** @type {?} */ (col))).viewValue] = this.expandedElement[((/** @type {?} */ (col))).viewValue];
                    this.claimsForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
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
                else if (col.fieldType == this.fieldsType.orghLookup) {
                    crudFormModel[col.name] = {};
                    this.claimsForm.addControl(col.name, new FormControl(crudFormModel[col.name], (col.required && col.required == true) ? Validators.required : null));
                    if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                        /** @type {?} */
                        var control_4 = (/** @type {?} */ (col));
                        /** @type {?} */
                        var formControlUpdater_4 = this.formControlUpdater;
                        this.claimsForm.get(col.name).valueChanges.subscribe((/**
                         * @param {?} data
                         * @return {?}
                         */
                        function (data) {
                            _this.parentForm.markAsDirty();
                            formControlUpdater_4.emit({ action: EAction.CHANGE, columns: _this.editableFields, data: data, control: control_4, form: _this.claimsForm });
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
                    template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input *ngIf=\"isSearchable\" class=\"col-md-8\" matInput #search id=\"searchInput\" (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n  <div class=\"col-md-1 float-right\"> \r\n    <div id=\"addRowDv\" class=\"example-flex-container display-flex-d float-right\" *ngIf=\"isAddRequired\">\r\n      <div class=\"example-button-container mr-2\">\r\n        <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n        </dxc-claims-button>\r\n      </div>\r\n      <div class=\"example-button-container\">\r\n        <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n        </dxc-claims-button>\r\n      </div>\r\n    </div>\r\n  </div>\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<div class=\"crud-scroll\" [style.max-height]=\"tableHeight\">\r\n  <table mat-table [dataSource]=\"dataSource\" class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n    <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last; let first = first;\">\r\n      <th tabindex=\"0\" mat-header-cell *matHeaderCellDef class=\"pr-3 px-2 gridHeaderClr\">\r\n        <p [ngClass]=\"{'cellContentPostion': first}\" *ngIf=\"(column && column.toLowerCase() !=='action')\">{{resource[column]}}</p>      \r\n      </th>\r\n      <td mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position cell-focus pr-3 px-2\">\r\n        <button aria-label=\"true\" class=\"cellIcon\"\r\n          *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'true'\">\r\n          <mat-icon class=\"green-icon\">check</mat-icon>\r\n        </button>\r\n        <button tabindex=\"0\" aria-label=\"false\" class=\"cellIcon\"\r\n          *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'false'\">\r\n          <mat-icon class=\"red-icon\">close</mat-icon>\r\n        </button>\r\n        <div class=\"row gridBtnPostion\" *ngIf=\"first\" >\r\n            <span  class=\"iconPostion\">\r\n              <span class=\"material-icons iconProp\" *ngIf=\"isEditRequired && element[uniqueIdentifier] != '' && (!isEditForm || !showPopup)\" (click)=\"expandRow(j, element)\" >mode_edit</span>\r\n              <span class=\"material-icons iconProp\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier] != '' && !isEditForm\"\r\n                 (click)=\"deleteRow(element)\"\r\n                >delete</span>\r\n            </span>\r\n          </div>\r\n          <p tabindex=\"0\" [ngClass]=\"{'cellContentPostion': first}\" *ngIf=\"(column && column.toLowerCase() !=='action' && element[column] && element[column].toLowerCase() != 'false' && element[column].toLowerCase() != 'true')\">\r\n          {{element[column]}} {{j}}\r\n        </p>\r\n      </td>\r\n\r\n    </ng-container>\r\n\r\n    <ng-container matColumnDef=\"expandedDetail\">\r\n      <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\" class=\"pr-3\">\r\n        <div class=\"example-element-detail\" *ngIf=\"element == expandedElement && !isPopupVisible\"\r\n          [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n          <form [formGroup]=\"claimsForm\" #crudForm (ngSubmit)=\"rowsave(element)\"\r\n            class=\"form-width form-height crud-scroll\">\r\n            <div class=\"example-flex-container display-flex-d float-right mt-2\">\r\n              <div class=\"example-button-container mr-2\">\r\n                <dxc-claims-button name=\"saveBtn\" iconname=\"{{saveIconName}}\"\r\n                  [title]=\"saveIconName == 'save' ? globalResource.save : globalResource.okayButtonText\"\r\n                  (onclick)=\"rowsave(element)\" class=\"save-icon-align\">\r\n                </dxc-claims-button>\r\n              </div>\r\n              <div class=\"example-button-container\">\r\n                <dxc-claims-button iconname=\"cancel\" [title]=\"globalResource.closes\" (click)=\"closeExpandRow(element)\">\r\n                </dxc-claims-button>\r\n              </div>\r\n            </div>\r\n            <div *ngIf=\"this.editableFields.viewmode != viewMode\"  class=\"row col-md-12\">\r\n              <ng-container *ngFor=\"let editField of editableFields\">\r\n                <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                        formControlName=\"{{editField.name}}\" [attr.aria-disabled]=\"editField.disabled\"\r\n                        multiline=\"{{editField.multiline}}\" size=\"fillParent\"  [disabled]=\"editField.disabled\"\r\n                        [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                      </dxc-claims-textinput>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\"\r\n                        [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\"  [disabled]=\"editField.disabled\"\r\n                        formControlName=\"{{editField.name}}\" [multiple]=\"editField.multiple\"\r\n                        [className]=\"claimsForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                      </dxc-claims-dropdown>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\"\r\n                        [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\"\r\n                        disableRipple=\"true\" view=\"multi-year\" [iconSrc]=\"editField.iconSrc\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                        [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                        [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                        [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                 <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.supplementalGrid\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                         [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                        [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"editField.supplementalgridstateRequest\"\r\n                        formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.orghLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-orghlookup [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [label]=\"resource[editField.label]\" [lookuptype]=\"editField.lookupType\" [level]=\"editField.level\"\r\n                        [resourcerequest]=\"orghresourceRequest\" [topnode]=\"topNode\" [treerequest]=\"treeSourceRequest\"\r\n                        [gridStateRequest]=\"orghgridStateRequest\" formControlName=\"{{editField.name}}\">\r\n                      </dxc-claims-orghlookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.crudLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-crud-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [addrequired]=\"editField.addrequired\" [autosearchrequired]=\"editField.autosearchrequired\"\r\n                        [minimumColumns]=\"editField.minimumColumns\" [maximumColumns]=\"editField.maximumColumns\"\r\n                        [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                        [lookuptype]=\"lookupType.MULTI\" formControlName=\"{{editField.name}}\"></dxc-claims-crud-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-user-lookup [label]=\"resource[editField.label]\"\r\n                        [userlookupoptions]=\"editField.userLookupOptions\" id=\"{{editField.name}}\"\r\n                        [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                        [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\"\r\n                        [usergridrequest]=\"userGridRequest\" [lookupresourcerequest]=\"lookupResourceRequest\"\r\n                        [usergridstaterequest]=\"userGridStateRequest\" [resourcerequest]=\"resourceRequest\"\r\n                        formControlName=\"{{editField.name}}\">\r\n                      </dxc-claims-user-lookup>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                  <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                    <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                      [id]=\"editField.name\"></dxc-claims-label>\r\n                    <div>\r\n                      <dxc-claims-textarea id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"\r\n                        [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                        maxLength={{editField.maxLength}} autosizeMinRows=\"{{editField.autosizeMinRows}}\"\r\n                        textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                      </dxc-claims-textarea>\r\n                      <show-errors [control]=\"claimsForm.controls[editField.name]\"></show-errors>\r\n                    </div>\r\n                  </div>\r\n                </ng-container>\r\n                <!-- <div class=\"col-md-4\">\r\n\t\t\t          <span *ngIf=\"this.requiredField.includes(editField)\" class=\"mandatory-Field\">*</span>\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"claimsForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"claimsForm.controls[editField]\"></show-errors>\r\n              </div> -->\r\n              </ng-container>\r\n            </div>\r\n\t\t\r\n          </form>\r\n        </div>\r\n      </td>\r\n    </ng-container>\r\n\r\n    <!--  Columns -->\r\n    <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n    <tr mat-header-row *matHeaderRowDef=\"displayedColumns;sticky:true\"></tr>\r\n    <tr mat-row *matRowDef=\"let element; columns: displayedColumns; when:isToShowRow\"\r\n      class=\"container example-element-row\" [class.example-expanded-row]=\"expandedElement === element\">\r\n    </tr>\r\n    <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n    <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n  </table>\r\n</div>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<dxc-claims-dialog #activationdialog arialabelledby=\"lblActivationCode\" *ngIf=\"showPopup\" isCloseVisible=\"true\"\r\n  (onCloseClick)=\"onClosePopup()\">\r\n  <div>\r\n    <div class=\"modal-header pb-2 pt-2\">\r\n\t<h6 class=\"modal-title ml-2\">\r\n      <dxc-claims-label id=\"lblActivationCode\" [text]=\"label\"></dxc-claims-label>\r\n    </h6>\r\n\t</div>\r\n  </div>\r\n  <form [formGroup]=\"suppgridForm\">\r\n    <div class=\"modal-body supp-grid-scroll\">\r\n      <div>\r\n        <div class=\"row float-right mr-1 mb-2\">\r\n\r\n\t\t   <dxc-claims-button id=\"rowsave\" iconname=\"save\" [title]=\"resource['saveButton']\" (onclick)=\"rowsave(suppgridForm)\">\r\n      </dxc-claims-button>\r\n        </div>\r\n      </div>\r\n      <div class=\"\">\r\n        <div  class=\"row float-left mx-2\">\r\n\t\t \r\n      <div *ngIf=\"this.editableFields.viewmode === viewMode\" class=\"row\">\r\n        <ng-container *ngFor=\"let editField1 of editableFields.section \">\r\n      \r\n\t\t\t\t\t  \r\n                    <dxc-claims-sub-heading class=\"col-md-12 px-0\" [heading]=\"editField1.title\">\r\n                    </dxc-claims-sub-heading>\r\n              <ng-container *ngFor=\"let editField of editField1.fields\">\r\n                <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                     <div class=\"col-md-4 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                          formControlName=\"{{editField.name}}\" [attr.aria-disabled]=\"editField.disabled\"\r\n                          multiline=\"{{editField.multiline}}\" size=\"fillParent\"  [disabled]=\"editField.disabled\"\r\n                          [className]=\"suppgridForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                        </dxc-claims-textinput>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-2 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\"\r\n                          [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\"  [disabled]=\"editField.disabled\"\r\n                          formControlName=\"{{editField.name}}\" [multiple]=\"editField.multiple\"\r\n                          [className]=\"suppgridForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                        </dxc-claims-dropdown>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\"\r\n                          [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\"\r\n                          disableRipple=\"true\" view=\"multi-year\" [iconSrc]=\"editField.iconSrc\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-2 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\"\r\n                          [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\" [disabled]=\"editField.disabled\" \r\n                           [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n                          [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                   <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.supplementalGrid\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                           [lookuptype]=\"editField.lookupType\" [sourcerequest]=\"editField.codeRequest\"\r\n\t\t\t\t\t\t    [allowServerFilter]=\"editField.allowServerFilter\"\r\n                          [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"editField.supplementalgridstateRequest\"\r\n                          formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.orghLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-orghlookup [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [label]=\"resource[editField.label]\" [lookuptype]=\"editField.lookupType\" [disabled]=\"editField.disabled\"\r\n                          [resourcerequest]=\"orghresourceRequest\" [topnode]=\"topNode\" [level]=\"editField.level\" [treerequest]=\"treeSourceRequest\"\r\n                          [gridStateRequest]=\"orghgridStateRequest\" formControlName=\"{{editField.name}}\">\r\n                        </dxc-claims-orghlookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.crudLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-crud-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [addrequired]=\"editField.addrequired\" [autosearchrequired]=\"editField.autosearchrequired\"\r\n\t                        [minimumColumns]=\"editField.minimumColumns\" [maximumColumns]=\"editField.maximumColumns\"\t\r\n                          [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\"\r\n                          [lookuptype]=\"lookupType.MULTI\" formControlName=\"{{editField.name}}\"></dxc-claims-crud-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.userLookup\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        id=\"lbl_{{editField.name}}\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-user-lookup [label]=\"resource[editField.label]\"\r\n                          [userlookupoptions]=\"editField.userLookupOptions\" id=\"{{editField.name}}\"\r\n                          [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\"\r\n                          [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\"\r\n                          [usergridrequest]=\"userGridRequest\" [lookupresourcerequest]=\"lookupResourceRequest\"\r\n                          [usergridstaterequest]=\"userGridStateRequest\" [resourcerequest]=\"resourceRequest\"\r\n                          formControlName=\"{{editField.name}}\">\r\n                        </dxc-claims-user-lookup>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                    <div class=\"col-md-4 mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                      <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\"\r\n                        [id]=\"editField.name\"></dxc-claims-label>\r\n                      <div>\r\n                        <dxc-claims-textarea id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"\r\n                          [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                          maxLength={{editField.maxLength}} autosizeMinRows=\"{{editField.autosizeMinRows}}\"\r\n                          textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                        </dxc-claims-textarea>\r\n                        <show-errors [control]=\"suppgridForm.controls[editField.name]\"></show-errors>\r\n                      </div>\r\n                    </div>\r\n                </ng-container>\r\n                 \r\n              </ng-container>\r\n        </ng-container>\r\n            </div>\r\n    </div>\r\n      </div>\r\n    </div>\r\n  </form>\r\n</dxc-claims-dialog>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->",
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
                    styles: ["table{height:50%;width:100%}.material-icons{cursor:pointer}.highlight{background:#f5f5f5}tr.example-detail-row{height:0}tr.example-element-row:not(.example-expanded-row):hover{background:#f5f5f5}tr.example-element-row:not(.example-expanded-row):active{background:#efefef}.example-element-row td{border-bottom-width:0}.example-element-detail{overflow:hidden;display:-webkit-box;display:flex}.example-element-diagram{min-width:80px;border:2px solid #000;padding:8px;font-weight:lighter;margin:8px 0;height:104px}.example-element-symbol{font-weight:700;font-size:40px;line-height:normal}.example-element-description{padding:16px}.example-element-description-attribution{opacity:.5}button{margin:2px}.container{position:relative;width:300px}td{position:relative!important}.container>img{border:1px solid red}.container>td>div{display:block;visibility:hidden;top:0;position:absolute;text-align:center;background:#ffffff26}.cell-focus:focus>div,.container:focus-within>td>div,.container:hover>td>div{visibility:visible}.table-icons{margin-top:-8%}.row-create{float:right;right:1%;position:absolute}.expand-row-class{display:-webkit-box;display:flex;position:absolute;right:4%;float:right}.display-flex-d{display:-webkit-box;display:flex}.button-margin{margin-right:20%}.cell-position{position:relative!important}.form-width{width:100%}.form-height{max-height:400px}.group-button{display:-webkit-inline-box;display:inline-flex;float:right;width:10%}.close-icon{position:absolute;right:0;top:0}.mandatory-Field{color:red;float:left}.save-icon-align{margin-right:-1px}.crud-scroll{overflow:auto;box-shadow:0 5px 5px -3px rgba(0,0,0,.2),0 8px 10px 1px rgba(0,0,0,.14),0 3px 14px 2px rgba(0,0,0,.12)}::-webkit-scrollbar{width:8px;height:8px}.crud-scroll .mat-cell:focus,.crud-scroll .mat-header-cell:focus,.crud-scroll .mat-row:focus{outline:solid 2px;outline-color:#499fea!important}td.mat-cell:last-of-type,td.mat-footer-cell:last-of-type,th.mat-header-cell:last-of-type{padding-right:2%}.cellIcon{border:none;background:0 0}.green-icon{color:green}.red-icon{color:red}.subsection-heading{background:#d9d9d9;top:7px}.link--btn-next:before{top:3px!important;width:30px!important;height:30px!important;left:14px!important}.link--btn-next:after{margin:-1rem 1.3rem;top:27px!important;left:5px!important}.supp-grid-scroll{height:calc(100vh - 150px)!important;overflow-y:auto}.gridBtnPostion{text-align:center;overflow:hidden;width:80px;position:absolute;height:30px;background-color:#f8f8f8;border-left:0;left:-70px;float:left;margin-top:14px}.iconPostion{position:absolute;left:0;width:100%;white-space:nowrap}.cellContentPostion{padding-left:60px;padding-top:14px;float:left}.iconProp{font-size:20px;margin:0 5px;border:1px solid rgba(34,36,38,.15);border-radius:.2rem;color:#776d6d}.example-element-row:hover>td>div{left:9px}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sc0RBQXNELENBQUM7QUFDakcsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0scURBQXFELENBQUM7QUFDaEcsT0FBTyxFQUFFLFNBQVMsRUFBRSxXQUFXLEVBQUUsV0FBVyxFQUFFLFVBQVUsRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUMxSCxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFDMUUsT0FBTyxFQUFZLFdBQVcsRUFBRSxRQUFRLEVBQStELE9BQU8sRUFBRSxPQUFPLEVBQTZGLE1BQU0sNENBQTRDLENBQUM7QUFDdlEsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFVBQVUsRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDakksT0FBTyxFQUFFLFlBQVksRUFBRSxrQkFBa0IsRUFBRSxTQUFTLEVBQW1CLE9BQU8sRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQzFHLE9BQU8sRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxVQUFVLEVBQUUsT0FBTyxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDakYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sOENBQThDLENBQUM7QUFFaEYsT0FBTyxFQUFpQixjQUFjLEVBQUUsaUJBQWlCLEVBQUUsZ0JBQWdCLEVBQUUsYUFBYSxFQUFFLE1BQU0sbUNBQW1DLENBQUM7QUFDdEksT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ2xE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SUFDMUMsOENBQXlCOztJQUN6Qiw0Q0FBa0M7O0lBQ2xDLGtEQUEwQzs7SUFDMUMsaURBQXNCOztJQUN0QixvREFBOEM7O0lBQzlDLHdEQUFzRDs7SUFDdEQsbURBQTRDOztJQUM1Qyx5REFBa0Q7O0lBQ2xELDhDQUFrQjs7SUFDbEIsa0RBQTBCOztJQUMxQiw4Q0FBeUI7O0lBQ3pCLHFEQUF3RTs7SUFDeEUsOENBQW1COztJQUNuQiw2Q0FBa0I7O0lBQ2xCLGlEQUFzQzs7SUFDdEMsZ0RBQWtCOztJQUNsQiwrQ0FBb0I7O0lBQ3BCLGdEQUFxQjs7SUFDckIsZ0RBQXFCOztJQUNyQixtREFBa0M7O0lBQ2xDLHdEQUFzRDs7SUFDdEQscURBQWdEOztJQUNoRCx1REFBb0Q7O0lBQ3BELGdEQUFrQjs7SUFDbEIsdURBQXlCOztJQUN6Qiw0Q0FBaUI7O0lBQ2pCLDJDQVlHOztJQXlFSCwwQ0FFQzs7SUFRRCwyREFFQzs7SUFrSEQsb0RBQStCOztJQUUvQixnREFTQzs7SUFFRCwwQ0FvRUM7O0lBRUQsNkNBcUNDOzs7OztJQUVELDJEQUtDOztJQUlELDJDQThIQzs7SUFPRCxrREFvQkM7O0lBRUQsNkNBMEVDOztJQUVELCtDQXlCQzs7SUFFRCwyQ0F1QkM7O0lBRUQsMENBQXNCOztJQTZDdEIsK0NBS0M7O0lBRUQsNENBTUM7Ozs7O0lBN3BCVyxzQ0FBdUI7O0lBQUUsMENBQXdCOzs7OztJQUMzRCwwQ0FBZ0M7Ozs7O0lBQUUsa0RBQXNDOzs7OztJQUN4RSw2REFBNEQ7Ozs7O0lBQzVELDBDQUF5Qzs7Ozs7SUFBRSw4Q0FBa0M7Ozs7O0lBQzdFLHlDQUF5Qjs7Ozs7SUFBRSw4Q0FBMEI7Ozs7O0lBQUUsd0RBQWlEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlybWF0aW9uRGlhbG9nU2VydmljZSB9IGZyb20gJy4vLi4vY29uZmlybWF0aW9uLWRpYWxvZy9jb25maXJtYXRpb24tZGlhbG9nLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRm9ybUdyb3VwLCBGb3JtQ29udHJvbCwgRm9ybUJ1aWxkZXIsIFZhbGlkYXRvcnMsIENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVGaWVsZHNUeXBlLCBWaWV3TW9kZSwgSURhdGVQcm9wZXJ0aWVzLCBJRmllbGRzQmFzZVByb3BlcnRpZXMsIElEcm9wZG93blByb3BlcnRpZXMsIEVNZXRob2QsIEVBY3Rpb24sIElDaGVja2JveFByb3BlcnRpZXMsIElGb3JtVXBkYXRlRXZlbnRGb3JtYXQsIElPcmdoTG9va3VwUHJvcGVydGllcywgSUNvZGVMb29rdXBQcm9wZXJ0aWVzIH0gZnJvbSAnLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBmb3J3YXJkUmVmLCBBZnRlclZpZXdJbml0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IE1hdFBhZ2luYXRvciwgTWF0VGFibGVEYXRhU291cmNlLCBNYXREaWFsb2csIE1BVF9ESUFMT0dfREFUQSwgTWF0U29ydCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuaW1wb3J0IHsgYW5pbWF0ZSwgc3RhdGUsIHN0eWxlLCB0cmFuc2l0aW9uLCB0cmlnZ2VyIH0gZnJvbSAnQGFuZ3VsYXIvYW5pbWF0aW9ucyc7XHJcbmltcG9ydCB7IENydWRUYWJsZVNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9jcnVkLXRhYmxlL2NydWQtdGFibGUuc2VydmljZSc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBiYXNlQ29kZXNQYXRoLCBTZXJ2aWNlUmVxdWVzdCwgYmFzZUdyaWRTdGF0ZVBhdGgsIGJhc2VSZXNvdXJjZVBhdGgsIGJhc2VVc2Vyc1BhdGggfSBmcm9tICcuLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIENvZGUsIEVVc2VyTG9va3VwT3B0aW9ucyB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBDcnVkR3JpZEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9jcnVkLWdyaWQvY3J1ZC1ncmlkLWhlbHBlcic7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9kYXRlL2hlbHBlcic7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcblxyXG5jb25zdCBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcbmNvbnN0IEdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcbmNvbnN0IFVzZXJHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbn07XHJcblxyXG5jb25zdCBVc2VyR3JpZFJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVQsXHJcbn07XHJcblxyXG5jb25zdCBPcmdoUmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbn07XHJcblxyXG5jb25zdCBUcmVlU291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSB7XHJcbiAgdXJsOiAnJyxcclxuICBtZXRob2R0eXBlOiBFTWV0aG9kLkdFVCxcclxuICBwYXJhbXM6IG5ldyBIdHRwUGFyYW1zKClcclxufTtcclxuXHJcbmNvbnN0IE9yZ2hHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbn07XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtY3J1ZC10YWJsZScsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2NydWQtdGFibGUuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2NydWQtdGFibGUuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFtDcnVkVGFibGVTZXJ2aWNlLCB7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IEFzc3VyZUNydWRUYWJsZUNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dLFxyXG4gIGFuaW1hdGlvbnM6IFtcclxuICAgIHRyaWdnZXIoJ2RldGFpbEV4cGFuZCcsIFtcclxuICAgICAgc3RhdGUoJ2NvbGxhcHNlZCcsIHN0eWxlKHsgaGVpZ2h0OiAnMHB4JywgbWluSGVpZ2h0OiAnMCcgfSkpLFxyXG4gICAgICBzdGF0ZSgnZXhwYW5kZWQnLCBzdHlsZSh7IGhlaWdodDogJyonIH0pKSxcclxuICAgICAgdHJhbnNpdGlvbignZXhwYW5kZWQgPD0+IGNvbGxhcHNlZCcsIGFuaW1hdGUoJzIyNW1zIGN1YmljLWJlemllcigwLjQsIDAuMCwgMC4yLCAxKScpKSxcclxuICAgIF0pLFxyXG4gIF0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBc3N1cmVDcnVkVGFibGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBBZnRlclZpZXdJbml0IHtcclxuICBASW5wdXQoKSBkYXRhOiBhbnk7XHJcbiAgQElucHV0KCkgY29sdW1uczogYW55XHJcbiAgQElucHV0KCkgZWRpdGFibGVDb2x1bW5zOiBhbnk7XHJcbiAgQElucHV0KCkgZGF0ZUNvbHVtbnM6IGFueTtcclxuICBASW5wdXQoKSByZXF1aXJlZEZpZWxkOiBzdHJpbmdbXTtcclxuICBASW5wdXQoKSBhbGxvd3BhZ2luYXRpb24gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwYWdlU2l6ZU9wdGlvbnM6IFtzdHJpbmddO1xyXG4gIEBJbnB1dCgpIG5vdGlmaWNhdGlvbjogYW55O1xyXG4gIEBJbnB1dCgpIHNlYXJjaGFibGU6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBJbnB1dCgpIG11bHRpcGxlOiBib29sZWFuO1xyXG5cclxuICBASW5wdXQoKSBtYXhDaGFyOiBudW1iZXI7XHJcbiAgQElucHV0KCkgc291cmNlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZGVsZXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgZWRpdFJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGNyZWF0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGFsbG93c2VydmVyU2lkZVJlcXVlc3QgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0FkZFJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBpc1BvcHVwVmlzaWJsZSA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzRWRpdFJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNEZWxldGVSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHVuaXF1ZUlkZW50aWZpZXIgPSAnJztcclxuICBASW5wdXQoKSByZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBASW5wdXQoKSBkYXRhTm9kZU5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwYXJlbnRGb3JtOiBGb3JtR3JvdXA7XHJcbiAgcHVibGljIHN1cHBncmlkRm9ybTogRm9ybUdyb3VwO1xyXG5cclxuICAvL0NoaWxkIHRvIFBhcmVudFxyXG4gIEBPdXRwdXQoKSBhY3Rpb24gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgY3VzdG9tQ29sdW1uUmVuZGVyZXIgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgZm9ybUNvbnRyb2xVcGRhdGVyID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHN0YXRlQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxDb2RlPigpO1xyXG5cclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgc3RhdGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5kaXN0cmlidXRpb25WYWx1ZTtcclxuICB9XHJcbiAgc2V0IHN0YXRlKHZhbHVlKSB7XHJcbiAgICB0aGlzLmRpc3RyaWJ1dGlvblZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnN0YXRlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQFZpZXdDaGlsZChNYXRQYWdpbmF0b3IsIHsgc3RhdGljOiBmYWxzZSB9KSBwYWdpbmF0b3I6IE1hdFBhZ2luYXRvcjtcclxuICBAVmlld0NoaWxkKE1hdFNvcnQsIHsgc3RhdGljOiBmYWxzZSB9KSBzb3J0OiBNYXRTb3J0O1xyXG5cclxuICBwdWJsaWMgY2xhaW1zRm9ybTogRm9ybUdyb3VwO1xyXG4gIGRpc3BsYXllZENvbHVtbnM6IHN0cmluZ1tdID0gbnVsbDtcclxuICBlZGl0YWJsZUZpZWxkczogYW55O1xyXG4gIGRhdGVGaWVsZHMgPSBbXTtcclxuICBwYWdpbmF0aW9uT3B0aW9ucyA9IFtdO1xyXG4gIGs6IG51bWJlcjtcclxuICByb3dEYXRhOiBhbnk7XHJcbiAgaXNTZWFyY2hhYmxlOiBib29sZWFuO1xyXG4gIHNlbGVjdGVkUm93SW5kZXg6IG51bWJlciA9IC0xO1xyXG4gIG1heENoYXJzSW5Db2x1bW46IG51bWJlcjtcclxuICBtZXNzYWdlOiBzdHJpbmc7XHJcbiAgaXNFbmFibGVkOiBib29sZWFuO1xyXG4gIGV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgbG9hZGVkID0gZmFsc2U7XHJcbiAgZGF0YVNvdXJjZSA9IG5ldyBNYXRUYWJsZURhdGFTb3VyY2UobnVsbCk7XHJcbiAgZmllbGRzVHlwZSA9IEVGaWVsZHNUeXBlO1xyXG4gIHZpZXdNb2RlID0gVmlld01vZGVbVmlld01vZGUuVEFCXTtcclxuICBnbG9iYWxSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBpc1VuU2F2ZWREYXRhID0gZmFsc2U7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSBHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gIHVzZXJHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IFVzZXJHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSBSZXNvdXJjZVJlcXVlc3Q7XHJcbiAgbG9va3VwUmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFJlc291cmNlUmVxdWVzdDtcclxuICBsb29rdXBNb2RlID0gTW9kZTtcclxuICBHcmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZTtcclxuICBkaXN0cmlidXRpb25WYWx1ZTogQ29kZSA9IHsgaWQ6IDAsIGRlc2M6ICcnLCBzaG9ydENvZGU6ICcnLCB0YWJsZTogJycgfTtcclxuICBpc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgc2hvd1BvcHVwID0gZmFsc2U7XHJcbiAgb2JqRGF0YVRvRW1pdDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdDtcclxuICBmaWVsZE9wdGlvbnMgPSBbXTtcclxuICB0YWJsZUhlaWdodDogc3RyaW5nO1xyXG4gIHNhdmVJY29uTmFtZTogc3RyaW5nO1xyXG4gIHVuaXF1ZUNvbHVtbjogc3RyaW5nO1xyXG4gIHVzZXJHcmlkUmVxdWVzdCA9IFVzZXJHcmlkUmVxdWVzdDtcclxuICBvcmdoZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSBPcmdoR3JpZFN0YXRlUmVxdWVzdDtcclxuICB0cmVlU291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSBUcmVlU291cmNlUmVxdWVzdDtcclxuICBvcmdocmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IE9yZ2hSZXNvdXJjZVJlcXVlc3Q7XHJcbiAgY29sdW1uc2FycmF5ID0gW107XHJcbiAgZWRpdGFibGVmaWVsZHNBcnJheSA9IFtdO1xyXG4gIHVzZXJOYW1lOiBzdHJpbmc7XHJcbiAgdG9wTm9kZSA9IFt7XHJcbiAgICBuYW1lOiAnT3JnYW5pemF0aW9uIEhpZXJhcmNoeScsXHJcbiAgICB0ZXh0OiAnT3JnYW5pemF0aW9uIEhpZXJhcmNoeScsXHJcbiAgICBsYXN0bmFtZTogJzMxMDIwMTZfUFQyMScsXHJcbiAgICBpc2NoaWxkOiAnMScsXHJcbiAgICBjaGlsZF9uYW1lOiAnY29tcGFueScsXHJcbiAgICBjb2RlOiAnQycsXHJcbiAgICBpZDogLTIwMDAwLFxyXG4gICAgbGV2ZWw6ICcxJyxcclxuICAgIGNoaWxkcmVuOiBbXSxcclxuICAgIGljb246ICdtYXRlcmlhbC1pY29ucyBtZGkgbWRpLWZpbGUtdHJlZSBpY29udHJlZScsXHJcbiAgICBzdGF0ZTogeyBvcGVuZWQ6IHRydWUsIGRpc2FibGVkOiB0cnVlIH1cclxuICB9XTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBmYjogRm9ybUJ1aWxkZXIsIHB1YmxpYyBkaWFsb2c6IE1hdERpYWxvZyxcclxuICAgIHByaXZhdGUgaGVscGVyOiBDcnVkVGFibGVTZXJ2aWNlLCBwcml2YXRlIG1lc3NhZ2VTZXJ2aWNlOiBNZXNzYWdlU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlybWF0aW9uRGlhbG9nU2VydmljZTogQ29uZmlybWF0aW9uRGlhbG9nU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLCBwcml2YXRlIGNydWRIZWxwZXI6IENydWRHcmlkSGVscGVyLFxyXG4gICAgcHJpdmF0ZSBlbFJlZjogRWxlbWVudFJlZiwgcHJpdmF0ZSBkYXRlSGVscGVyOiBIZWxwZXIsIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UpIHtcclxuICAgIHRoaXMudXNlck5hbWUgPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgndXNlck5hbWUnKTtcclxuXHJcbiAgICBsZXQgdXJsID0gJyc7XHJcbiAgICBsZXQgc2VydmVyID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZUdyaWRTdGF0ZVBhdGgucmVwbGFjZSgne2dyaWRpZH0nLCAnY29kZWxvb2t1cHRleHRuZXcnKTtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJydcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VHcmlkU3RhdGVQYXRoLnJlcGxhY2UoJ3tncmlkaWR9JywgJ3VzZXJsb29rdXB0ZXh0bmV3Jyk7XHJcbiAgICB0aGlzLnVzZXJHcmlkU3RhdGVSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlUmVzb3VyY2VQYXRoLnJlcGxhY2UoJ3twYWdlaWR9JywgJzkxMTInKTtcclxuICAgIHRoaXMucmVzb3VyY2VSZXF1ZXN0LnVybCA9IHVybDtcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlUmVzb3VyY2VQYXRoLnJlcGxhY2UoJ3twYWdlaWR9JywgJzEwMTgnKTtcclxuICAgIHRoaXMub3JnaHJlc291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZUdyaWRTdGF0ZVBhdGgucmVwbGFjZSgne2dyaWRpZH0nLCAnb3JnaGllcmFyY2h5R3JpZE5ldycpO1xyXG4gICAgdGhpcy5vcmdoZ3JpZFN0YXRlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuRU5USVRZU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvb3JnYW5pc2F0aW9uaGllcmFyY2h5JztcclxuICAgIHRoaXMudHJlZVNvdXJjZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIGxldCBwYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpO1xyXG4gICAgcGFyYW1zID0gcGFyYW1zLmFwcGVuZCgnZm9ybWF0JywgJ3V4Jyk7XHJcbiAgICBwYXJhbXMgPSBwYXJhbXMuYXBwZW5kKCdkZWZhdWx0bGV2ZWwnLCAnRFQnKTtcclxuICAgIHBhcmFtcyA9IHBhcmFtcy5hcHBlbmQoJ2lzZnJvbWxvb2t1cCcsICd0cnVlJyk7XHJcbiAgICB0aGlzLnRyZWVTb3VyY2VSZXF1ZXN0LnBhcmFtcyA9IG5ldyBIdHRwUGFyYW1zKCk7XHJcbiAgICB0aGlzLnRyZWVTb3VyY2VSZXF1ZXN0LnBhcmFtcyA9IHBhcmFtcztcclxuXHJcbiAgICB1cmwgPSAnJztcclxuICAgIHNlcnZlciA9IHRoaXMuY29uZmlnLmdldFNlcnZlcihTZXJ2aWNlUmVxdWVzdC5SRVNPVVJDRVNFUlZFUiwgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSk7XHJcbiAgICB1cmwgPSBzZXJ2ZXIgKyAnLycgKyBiYXNlUmVzb3VyY2VQYXRoLnJlcGxhY2UoJ3twYWdlaWR9JywgJzU1OScpO1xyXG4gICAgdGhpcy5sb29rdXBSZXNvdXJjZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VVc2Vyc1BhdGg7XHJcbiAgICB0aGlzLnVzZXJHcmlkUmVxdWVzdC51cmwgPSB1cmw7XHJcbiAgICB0aGlzLnVzZXJHcmlkUmVxdWVzdC5wYXJhbXMgPSBuZXcgSHR0cFBhcmFtcygpXHJcbiAgICAgIC5zZXQoJ3N0YXJ0JywgJzAnKVxyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzU2VhcmNoYWJsZSA9IHRoaXMuc2VhcmNoYWJsZTsgLy8gc2VhcmNoXHJcbiAgICB0aGlzLm1heENoYXJzSW5Db2x1bW4gPSB0aGlzLm1heENoYXI7IC8vIG1heGltdW0gY2hhcmF0Y3RlcnMgaW4gYSBjb2x1bW5cclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gW107XHJcbiAgICB0aGlzLmdsb2JhbFJlc291cmNlID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZTtcclxuICAgIHRoaXMuc2F2ZUljb25OYW1lID0gdGhpcy5jcmVhdGVSZXF1ZXN0ID8gJ3NhdmUnIDogJ2RvbmUnO1xyXG4gICAgdGhpcy51bmlxdWVDb2x1bW4gPSB0aGlzLnVuaXF1ZUlkZW50aWZpZXI7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICB9XHJcblxyXG4gIHJlbG9hZCA9ICgpID0+IHtcclxuICAgIHRoaXMuYmluZE9wdGlvbnMoKTtcclxuICB9XHJcblxyXG4gIC8vIFNlYXJjaFxyXG4gIGFwcGx5RmlsdGVyKGZpbHRlclZhbHVlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuZmlsdGVyUHJlZGljYXRlKCk7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZmlsdGVyID0gZmlsdGVyVmFsdWUudHJpbSgpLnRvTG93ZXJDYXNlKCk7XHJcbiAgfVxyXG5cclxuICBzZXREYXRhU291cmNlQXR0cmlidXRlcyA9ICgpID0+IHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5zb3J0ID0gdGhpcy5zb3J0O1xyXG4gIH1cclxuXHJcbiAgb3BlbkVkaXQocm93RGF0YTogYW55LCBpOiBudW1iZXIpIHtcclxuICAgIHRoaXMuayA9IGk7XHJcbiAgICB0aGlzLmhpZ2hsaWdodChyb3dEYXRhKTtcclxuICB9XHJcblxyXG4gIGNsb3NlRWRpdChyb3dEYXRhOiBhbnkpIHtcclxuICAgIHRoaXMuayA9IC0xO1xyXG4gICAgdGhpcy5zZWxlY3RlZFJvd0luZGV4ID0gLTE7XHJcbiAgfVxyXG5cclxuICBmb3JtYXREYXRlKGRhdGUpIHtcclxuICAgIHZhciBtb250aE5hbWVzID0gW1wiSmFudWFyeVwiLCBcIkZlYnJ1YXJ5XCIsIFwiTWFyY2hcIiwgXCJBcHJpbFwiLCBcIk1heVwiLCBcIkp1bmVcIiwgXCJKdWx5XCIsIFwiQXVndXN0XCIsIFwiU2VwdGVtYmVyXCIsIFwiT2N0b2JlclwiLCBcIk5vdmVtYmVyXCIsIFwiRGVjZW1iZXJcIl07XHJcbiAgICB2YXIgZGF5ID0gZGF0ZS5nZXREYXRlKCk7XHJcbiAgICB2YXIgbW9udGhJbmRleCA9IGRhdGUuZ2V0TW9udGgoKTtcclxuICAgIHZhciB5ZWFyID0gZGF0ZS5nZXRGdWxsWWVhcigpO1xyXG4gICAgcmV0dXJuIHllYXIgKyAnLScgKyBbbW9udGhJbmRleCArIDFdICsgJy0nICsgZGF5O1xyXG4gIH1cclxuXHJcbiAgZG9uZUVkaXQocm93RGF0YTogYW55KSB7XHJcbiAgICBmb3IgKGxldCBwcm9wIGluIHJvd0RhdGEpIHtcclxuICAgICAgaWYgKHJvd0RhdGFbcHJvcF0gaW5zdGFuY2VvZiBEYXRlKSB7XHJcbiAgICAgICAgcm93RGF0YVtwcm9wXSA9IHRoaXMuZm9ybWF0RGF0ZShyb3dEYXRhW3Byb3BdKVxyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByb3dEYXRhW1wib3BlcmF0aW9uXCJdID0gJ3VwZGF0ZWQnO1xyXG4gICAgdGhpcy5hY3Rpb24uZW1pdChyb3dEYXRhKTtcclxuICB9XHJcblxyXG4gIG9wZW5EaWFsb2cocm93RGF0YTogYW55KTogdm9pZCB7XHJcblxyXG4gICAgLy8gY29uc3QgZGlhbG9nUmVmID0gdGhpcy5kaWFsb2cub3BlbihEaWFsb2dDb21wb25lbnQsIHtcclxuICAgIC8vICAgd2lkdGg6IHJvd0RhdGEgPT09ICdhZGQnID8gJzMwMHB4JyA6ICcyNTBweCcsXHJcbiAgICAvLyAgIGRhdGE6IHJvd0RhdGEgPT09ICdhZGQnID8geyAnY29sdW1ucyc6IHRoaXMuY29sdW1ucywgJ2RhdGVGaWVsZHMnOiB0aGlzLmRhdGVDb2x1bW5zIH0gOiByb3dEYXRhXHJcbiAgICAvLyB9KTtcclxuXHJcbiAgICAvLyBkaWFsb2dSZWYuYWZ0ZXJDbG9zZWQoKS5zdWJzY3JpYmUocmVzdWx0ID0+IHtcclxuXHJcbiAgICAvLyAgIGlmIChyZXN1bHQuZGF0YSAmJiByZXN1bHQuZGF0YS5vcGVyYXRpb24gPT09ICdkZWxldGVkJykgeyAvL2RvbmVEZWxldGVcclxuXHJcbiAgICAvLyAgICAgdGhpcy5hY3Rpb24uZW1pdChyZXN1bHQuZGF0YSk7XHJcbiAgICAvLyAgICAgdGhpcy5yZW1vdmVGcm9tQXJyYXkocmVzdWx0LmRhdGEpXHJcblxyXG4gICAgLy8gICAgIGlmICh0aGlzLm5vdGlmaWNhdGlvbiAmJiB0aGlzLm5vdGlmaWNhdGlvbi5sZW5ndGggPiAwKVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKHRoaXMubm90aWZpY2F0aW9uWzBdLCB0aGlzLm5vdGlmaWNhdGlvblsxXSk7XHJcbiAgICAvLyAgICAgZWxzZVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKCcnLCAnRGVsZXRlIGFjdGlvbiBjb21wbGV0ZWQhJyk7Ly8gZGVmYXVsdCBkZWxldGUgbm90aWZpY2F0aW9uXHJcbiAgICAvLyAgIH1cclxuXHJcbiAgICAvLyAgIGlmIChyZXN1bHQuZGF0YSAmJiByZXN1bHQuZGF0YS5vcGVyYXRpb24gPT09ICdhZGRlZCcpIHsgLy9kb25lQWRkXHJcblxyXG4gICAgLy8gICAgIHRoaXMuYWN0aW9uLmVtaXQocmVzdWx0LmRhdGEpO1xyXG5cclxuICAgIC8vICAgICBpZiAodGhpcy5ub3RpZmljYXRpb24gJiYgdGhpcy5ub3RpZmljYXRpb24ubGVuZ3RoID4gMClcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucyh0aGlzLm5vdGlmaWNhdGlvblswXSwgdGhpcy5ub3RpZmljYXRpb25bMV0pO1xyXG4gICAgLy8gICAgIGVsc2VcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucygnJywgJ0FkZCBhY3Rpb24gY29tcGxldGVkIScpOy8vIGRlZmF1bHQgYWRkIG5vdGlmaWNhdGlvblxyXG4gICAgLy8gICB9XHJcbiAgICAvLyB9KTtcclxuICB9XHJcblxyXG4gIHJlbW92ZUZyb21BcnJheShlbGVtZW50VG9CZURlbGV0ZWQ6IHN0cmluZykge1xyXG4gICAgY29uc3QgaW5kZXg6IG51bWJlciA9IHRoaXMuZGF0YS5pbmRleE9mKGVsZW1lbnRUb0JlRGVsZXRlZCk7XHJcbiAgICBpZiAoaW5kZXggIT09IC0xKSB7XHJcbiAgICAgIHRoaXMuZGF0YS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHRoaXMuZGF0YTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIC8vIEhpZ2hsaWdodCByb3cgb24gZWRpdCBjbGlja1xyXG4gIGhpZ2hsaWdodChyb3cpIHtcclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IHJvdy5pZDtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzcGxheWVkQ29sdW1ucyA9IHRoaXMuY29sdW1ucztcclxuICAgIHRoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmVkaXRhYmxlQ29sdW1ucztcclxuICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgdGhpcy5zdXBwZ3JpZEZvcm0gPSB0aGlzLmZiLmdyb3VwKHtcclxuICAgIH0pO1xyXG5cclxuICAgIGlmICh0aGlzLnNvdXJjZVJlcXVlc3QpIHtcclxuICAgICAgdGhpcy5nZXREYXRhKCk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmRhdGEgPSB2YWw7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLnRoaXMuZGF0YV07XHJcbiAgICAgIHRoaXMucGFnaW5hdGlvbk9wdGlvbnMgPSB0aGlzLnBhZ2VTaXplT3B0aW9uczsgLy8gcGFnZSBzaXplIG9wdGlvbnNcclxuICAgICAgdGhpcy5sb2FkZWQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLmVkaXRhYmxlQ29sdW1ucy52aWV3bW9kZSAhPSBcIlRBQlwiKSB7XHJcbiAgICAgIHRoaXMuZmllbGRPcHRpb25zID0gdGhpcy5lZGl0YWJsZUZpZWxkcy5tYXAob2JqID0+ICh7IC4uLm9iaiB9KSk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy5maWVsZE9wdGlvbnMgPSB0aGlzLmVkaXRhYmxlRmllbGRzLnNlY3Rpb24ubWFwKG9iaiA9PiAoeyAuLi5vYmogfSkpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZmlsdGVyUHJlZGljYXRlKCkge1xyXG4gICAgdmFyIGNvbHVtbk5hbWVzID0gdGhpcy5jb2x1bW5zO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmZpbHRlclByZWRpY2F0ZSA9IGZ1bmN0aW9uIChkYXRhOiBhbnksIGZpbHRlcjogc3RyaW5nKTogYm9vbGVhbiB7XHJcbiAgICAgIGNvbnN0IGZpbHRlcmVkQ29sdW1ucyA9IGNvbHVtbk5hbWVzLnJlZHVjZSgob2JqLCBrZXkpID0+IHsgb2JqW2tleV0gPSBkYXRhW2tleV07IHJldHVybiBvYmo7IH0sIHt9KTtcclxuICAgICAgbGV0IGRhdGFMaXN0ID0gKE9iamVjdC52YWx1ZXMoZmlsdGVyZWRDb2x1bW5zKSkuZmlsdGVyKChpdGVtKSA9PiAoaXRlbSAmJiAoaXRlbS50b1N0cmluZygpLnRvTG93ZXJDYXNlKCkuaW5kZXhPZihmaWx0ZXIudG9Mb3dlckNhc2UoKSkgPiAtMSkpKTtcclxuICAgICAgcmV0dXJuIGRhdGFMaXN0Lmxlbmd0aCA+IDAgPyB0cnVlIDogZmFsc2U7XHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHsgfVxyXG5cclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9XHJcblxyXG4gIG9uQ2xvc2VQb3B1cCA9ICgpID0+IHtcclxuXHQgIHRoaXMuc2hvd1BvcHVwID0gIXRoaXMuc2hvd1BvcHVwO1xyXG5cdCAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gICAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuXHQgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG5cdCAgdGhpcy5zdXBwZ3JpZEZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuXHRcclxuXHQgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodChmYWxzZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcblx0ICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHsgYWN0aW9uOiBFQWN0aW9uLk9OQ0xPU0VQT1BVUH0pO1xyXG4gIH1cclxuICBcclxuICBhZGRSb3cgPSAoKSA9PiB7XHJcbiAgICBpZiAodGhpcy5pc1BvcHVwVmlzaWJsZSkge1xyXG4gICAgICB0aGlzLnNob3dQb3B1cCA9IHRydWU7XHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy5pc0FkZFJlcXVpcmVkKSB7XHJcbiAgICAgIGlmIChPYmplY3Qua2V5cyh0aGlzLmNsYWltc0Zvcm0uY29udHJvbHMpLmxlbmd0aCkge1xyXG4gICAgICAgIHJldHVybjtcclxuICAgICAgfVxyXG5cclxuICAgICAgdGhpcy5pc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IC0xO1xyXG4gICAgICBsZXQgY3J1ZEZvcm1Nb2RlbCA9IHt9O1xyXG4gICAgICBjcnVkRm9ybU1vZGVsW3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPSBcIlwiO1xyXG4gICAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgICAgaWYgKHRoaXMuZWRpdGFibGVDb2x1bW5zLnZpZXdtb2RlICE9IFwiVEFCXCIpIHtcclxuICAgICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5hZGRSb3dGaWVsZHMoY29sLCBjcnVkRm9ybU1vZGVsKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLnNlY3Rpb24uZm9yRWFjaCgoY29sMSkgPT4ge1xyXG4gICAgICAgICAgY29sMS5maWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgICAgIHRoaXMuYWRkUm93RmllbGRzKGNvbCwgY3J1ZEZvcm1Nb2RlbCk7XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG4gICAgICB0aGlzLnJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKHRoaXMuY2xhaW1zRm9ybSk7XHJcbiAgICAgIGNvbnN0IGRhdGEgPSBbLi4udGhpcy5kYXRhU291cmNlLmRhdGFdO1xyXG4gICAgICBkYXRhLnVuc2hpZnQoY3J1ZEZvcm1Nb2RlbCk7XHJcblxyXG4gICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IGNydWRGb3JtTW9kZWw7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFdO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZUZvcm1IZWlnaHQodHJ1ZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcbiAgICAgIGxldCBkYXRhVG9FbWl0OiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0O1xyXG5cclxuXHJcbiAgICAgIHRoaXMuY29sdW1uc2FycmF5ID0gW107XHJcbiAgICAgIGlmICh0aGlzLmVkaXRhYmxlQ29sdW1ucy52aWV3bW9kZSA9PT0gXCJUQUJcIikge1xyXG4gICAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuc2VjdGlvbi5mb3JFYWNoKChjb2wxKSA9PiB7XHJcbiAgICAgICAgICBjb2wxLmZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICAgICAgdGhpcy5jb2x1bW5zYXJyYXkucHVzaChjb2wpO1xyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgICAgZGF0YVRvRW1pdCA9IHtcclxuICAgICAgICAgIGFjdGlvbjogRUFjdGlvbi5PTkxPQUQsXHJcbiAgICAgICAgICBjb2x1bW5zOiB0aGlzLmNvbHVtbnNhcnJheSxcclxuICAgICAgICAgIGRhdGE6IHRoaXMuZGF0YVNvdXJjZS5kYXRhLFxyXG4gICAgICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzogXCJcIiB9LFxyXG4gICAgICAgICAgZm9ybTogdGhpcy5jbGFpbXNGb3JtLFxyXG4gICAgICAgICAgY29udHJvbDogdGhpcy5jb2x1bW5zYXJyYXlbMF1cclxuICAgICAgICB9O1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG5cclxuICAgICAgICBkYXRhVG9FbWl0ID0ge1xyXG4gICAgICAgICAgYWN0aW9uOiBFQWN0aW9uLk9OTE9BRCxcclxuICAgICAgICAgIGNvbHVtbnM6IHRoaXMuZWRpdGFibGVGaWVsZHMsXHJcbiAgICAgICAgICBkYXRhOiB0aGlzLmRhdGFTb3VyY2UuZGF0YSxcclxuICAgICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6IFwiXCIgfSxcclxuICAgICAgICAgIGZvcm06IHRoaXMuY2xhaW1zRm9ybSxcclxuICAgICAgICAgIGNvbnRyb2w6IHRoaXMuZWRpdGFibGVGaWVsZHMuZ2V0KDApXHJcbiAgICAgICAgfTtcclxuICAgICAgfVxyXG4gICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KGRhdGFUb0VtaXQpO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuc3VwcGdyaWRGb3JtID0gdGhpcy5jbGFpbXNGb3JtO1xyXG4gICAgdGhpcy5zZXRGb2N1cygpO1xyXG4gIH1cclxuXHJcbiAgZGVsZXRlUm93ID0gKHJvdykgPT4ge1xyXG4gICAgY29uc3Qgb3B0aW9ucyA9IHtcclxuICAgICAgdGl0bGU6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuY29uZmlybWF0aW9uLFxyXG4gICAgICBtZXNzYWdlOiAodGhpcy5wYXJlbnRGb3JtLmRpcnR5ICYmIHRoaXMuZGVsZXRlUmVxdWVzdCkgPyB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNydWRHcmlkRGVsZXRlU2F2ZU1zZyA6IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuUmVzb3VyY2UuY29uZmlybURlbGV0ZU1zZyxcclxuICAgICAgY2FuY2VsVGV4dDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jYW5jZWxCdXR0b25UZXh0LFxyXG4gICAgICBjb25maXJtVGV4dDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jb25maXJtVGl0bGVcclxuICAgIH07XHJcbiAgICB0aGlzLmNvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UuY29uZmlybShvcHRpb25zKTtcclxuICAgIHRoaXMuY29uZmlybWF0aW9uRGlhbG9nU2VydmljZS5jb25maXJtZWQoKS5zdWJzY3JpYmUoY29uZmlybWVkID0+IHtcclxuICAgICAgaWYgKGNvbmZpcm1lZCkge1xyXG4gICAgICAgIGlmICh0aGlzLmRlbGV0ZVJlcXVlc3QpIHtcclxuICAgICAgICAgIHRoaXMuaGVscGVyLmRlbGV0ZURhdGEodGhpcy5kZWxldGVSZXF1ZXN0LCB0aGlzLnVuaXF1ZUlkZW50aWZpZXIsIHJvdykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgICBpZiAocmVzcG9uc2UgPT0gdHJ1ZSkge1xyXG4gICAgICAgICAgICAgIHRoaXMucmVtb3ZlUm93RnJvbURhdGFTb3VyY2Uocm93KTtcclxuICAgICAgICAgICAgICB0aGlzLmRhdGEgPSBbLi4udGhpcy5kYXRhU291cmNlLmRhdGFdO1xyXG4gICAgICAgICAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICAgICAgICAgIGlmICh0aGlzLnBhcmVudEZvcm0uZGlydHkpIHtcclxuICAgICAgICAgICAgICAgIC8vIEFmdGVyIERlbGV0ZSBFdmVudCBFbWl0dGVydlxyXG4gICAgICAgICAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7IGFjdGlvbjogRUFjdGlvbi5ERUxFVEVBTkRTQVZFLCBjb2x1bW5zOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhOiByb3cgfSk7XHJcbiAgICAgICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuU3VjY2Vzcyh0aGlzLnJlc291cmNlLmRlbGV0ZVN1Y2Nlc3MpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB0aGlzLnNldEZvY3VzKCdzZWFyY2hJbnB1dCcpO1xyXG4gICAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IocmVzcG9uc2UpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5yZW1vdmVSb3dGcm9tRGF0YVNvdXJjZShyb3cpO1xyXG4gICAgICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICAgICAgLy8gQWZ0ZXIgRGVsZXRlIEV2ZW50IEVtaXR0ZXJcclxuICAgICAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoeyBhY3Rpb246IEVBY3Rpb24uREVMRVRFLCBjb2x1bW5zOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhOiByb3cgfSk7XHJcbiAgICAgICAgICB0aGlzLnNldEZvY3VzKCdzZWFyY2hJbnB1dCcpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHJlbW92ZVJvd0Zyb21EYXRhU291cmNlID0gKHJvdykgPT4ge1xyXG4gICAgY29uc3QgaW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZGF0YS5pbmRleE9mKHJvdyk7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZShlOiBFdmVudCwgdmFsdWU6IGFueSkgeyB9XHJcblxyXG4gIHJvd3NhdmUgPSAocm93KSA9PiB7XHJcbiAgICBpZiAodGhpcy5jbGFpbXNGb3JtLmludmFsaWQpIHtcclxuICAgICAgT2JqZWN0LnZhbHVlcyh0aGlzLmNsYWltc0Zvcm0uY29udHJvbHMpLmZvckVhY2goY29udHJvbCA9PiB7XHJcbiAgICAgICAgaWYgKGNvbnRyb2wuZXJyb3JzICYmIGNvbnRyb2wuZXJyb3JzLnJlcXVpcmVkKVxyXG4gICAgICAgICAgY29udHJvbC5tYXJrQXNUb3VjaGVkKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICAvLyBCZWZvciBTYXZlIEV2ZW50IEVtaXR0ZXJcclxuICAgIGxldCBvYmpEYXRhVG9FbWl0OiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0O1xyXG5cclxuXHJcbiAgICB0aGlzLmNvbHVtbnNhcnJheSA9IFtdO1xyXG4gICAgaWYgKHRoaXMuZWRpdGFibGVDb2x1bW5zLnZpZXdtb2RlID09PSBcIlRBQlwiKSB7XHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuc2VjdGlvbi5mb3JFYWNoKChjb2wxKSA9PiB7XHJcbiAgICAgICAgY29sMS5maWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLmNvbHVtbnNhcnJheS5wdXNoKGNvbCk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH0pO1xyXG4gICAgICBvYmpEYXRhVG9FbWl0ID0ge1xyXG4gICAgICAgIGFjdGlvbjogRUFjdGlvbi5CRUZPUkVTQVZFLFxyXG4gICAgICAgIGNvbHVtbnM6IHRoaXMuY29sdW1uc2FycmF5LFxyXG4gICAgICAgIGRhdGE6IHRoaXMuY2xhaW1zRm9ybS5nZXRSYXdWYWx1ZSgpLFxyXG4gICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6IFwiXCIgfSxcclxuICAgICAgICBmb3JtOiB0aGlzLmNsYWltc0Zvcm0sXHJcbiAgICAgICAgY29udHJvbDogdGhpcy5jb2x1bW5zYXJyYXlbMF1cclxuICAgICAgfTtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG5cclxuICAgICAgb2JqRGF0YVRvRW1pdCA9IHtcclxuICAgICAgICBhY3Rpb246IEVBY3Rpb24uQkVGT1JFU0FWRSxcclxuICAgICAgICBjb2x1bW5zOiB0aGlzLmVkaXRhYmxlRmllbGRzLFxyXG4gICAgICAgIGRhdGE6IHRoaXMuZGF0YVNvdXJjZS5kYXRhLFxyXG4gICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6IFwiXCIgfSxcclxuICAgICAgICBmb3JtOiB0aGlzLmNsYWltc0Zvcm0sXHJcbiAgICAgICAgY29udHJvbDogdGhpcy5lZGl0YWJsZUZpZWxkcy5nZXQoMClcclxuICAgICAgfTtcclxuICAgIH1cclxuXHJcblxyXG4gICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgIGlmICh0aGlzLmNsYWltc0Zvcm0uaW52YWxpZCkge1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBpZiAoIW9iakRhdGFUb0VtaXQuZXJyb3IuaXNFcnJvcikge1xyXG4gICAgICBpZiAoIXRoaXMuaXNFZGl0Rm9ybSkge1xyXG4gICAgICAgIGNvbnN0IG1pblVuaXF1ZUlkZW50aWZpZXIgPSBNYXRoLm1pbi5hcHBseShudWxsLCB0aGlzLmRhdGFTb3VyY2UuZGF0YS5tYXAoKGRhdGEpID0+IGRhdGFbdGhpcy51bmlxdWVJZGVudGlmaWVyXSkpO1xyXG4gICAgICAgIGlmIChtaW5VbmlxdWVJZGVudGlmaWVyIDwgMCkge1xyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9IG1pblVuaXF1ZUlkZW50aWZpZXIgLSAxO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gLTE7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGlmICh0aGlzLmVkaXRhYmxlQ29sdW1ucy52aWV3bW9kZSAhPSBcIlRBQlwiKSB7XHJcbiAgICAgICAgdGhpcy5lZGl0YWJsZUZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICAgIHRoaXMucm93U2F2ZUZpZWxkcyhjb2wpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuc2VjdGlvbi5mb3JFYWNoKChjb2wxKSA9PiB7XHJcbiAgICAgICAgICBjb2wxLmZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICAgICAgdGhpcy5yb3dTYXZlRmllbGRzKGNvbCk7XHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICB9KTtcclxuICAgICAgfVxyXG5cclxuICAgICAgdGhpcy5jdXN0b21Db2x1bW5SZW5kZXJlci5lbWl0KHRoaXMuZXhwYW5kZWRFbGVtZW50KTtcclxuICAgICAgbGV0IHNlcnZlclJlcXVlc3Q6IElSZXF1ZXN0ID0gdW5kZWZpbmVkO1xyXG4gICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgIGlmICh0aGlzLnNlbGVjdGVkUm93SW5kZXggPiAtMSkge1xyXG4gICAgICAgIHNlcnZlclJlcXVlc3QgPSB0aGlzLmVkaXRSZXF1ZXN0O1xyXG4gICAgICAgIGRhdGFbdGhpcy5zZWxlY3RlZFJvd0luZGV4XSA9IHRoaXMuZXhwYW5kZWRFbGVtZW50O1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHNlcnZlclJlcXVlc3QgPSB0aGlzLmNyZWF0ZVJlcXVlc3Q7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGlmICh0aGlzLmRhdGFOb2RlTmFtZSA9PT0gJ2ZpZWxkbGlzdCcpIHtcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IHNlcnZlclJlcXVlc3QuYm9keTtcclxuICAgICAgfVxyXG5cclxuICAgICAgaWYgKHNlcnZlclJlcXVlc3QgIT0gbnVsbCAmJiB0aGlzLmV4cGFuZGVkRWxlbWVudCkge1xyXG4gICAgICAgIGxldCBzZWxlY3RlZFJvd0luZGV4ID0gdGhpcy5zZWxlY3RlZFJvd0luZGV4O1xyXG4gICAgICAgIHRoaXMuaGVscGVyLnNhdmVEYXRhKHNlcnZlclJlcXVlc3QsIHRoaXMuZXhwYW5kZWRFbGVtZW50KS5zdWJzY3JpYmUoXHJcbiAgICAgICAgICAocmVzcG9uc2UpID0+IHtcclxuICAgICAgICAgICAgaWYgKHJlc3BvbnNlIHx8IHJlc3BvbnNlID09IHRydWUgfHwgcmVzcG9uc2UubXNnU3RhdHVzLm1zZ1N0YXR1c0NkID09PSAnU3VjY2VzcycpIHtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0ubWFya0FzUHJpc3RpbmUoKTtcclxuICAgICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0ubWFya0FzVW50b3VjaGVkKCk7XHJcblxyXG4gICAgICAgICAgICAgIGlmIChzZWxlY3RlZFJvd0luZGV4ID4gLTEpXHJcbiAgICAgICAgICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IGRhdGE7XHJcbiAgICAgICAgICAgICAgZWxzZSB0aGlzLmdldERhdGEoKTtcclxuXHJcbiAgICAgICAgICAgICAgc2VsZWN0ZWRSb3dJbmRleCA9IC0xO1xyXG4gICAgICAgICAgICAgIC8vIEFmdGVyIHNhdmUgRXZlbnQgRW1pdHRlclxyXG4gICAgICAgICAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoeyBhY3Rpb246IEVBY3Rpb24uQURELCBjb2x1bW5zOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhOiB0aGlzLmV4cGFuZGVkRWxlbWVudCB9KTtcclxuICAgICAgICAgICAgICB0aGlzLnNob3dQb3B1cCA9IGZhbHNlO1xyXG4gICAgICAgICAgICAgIHRoaXMuc2V0Rm9jdXMoJ3NlYXJjaElucHV0Jyk7XHJcblxyXG4gICAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IocmVzcG9uc2UpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9LFxyXG4gICAgICAgICAgKGVycikgPT4ge1xyXG4gICAgICAgICAgICB0aGlzLmdldERhdGEoKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICApO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlcihkYXRhKTtcclxuICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IGRhdGE7XHJcbiAgICAgICAgLy8gQWZ0ZXIgc2F2ZSBFdmVudCBFbWl0dGVyXHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7IGFjdGlvbjogRUFjdGlvbi5BREQsIGNvbHVtbnM6IHRoaXMuZWRpdGFibGVGaWVsZHMsIGRhdGE6IHRoaXMuZXhwYW5kZWRFbGVtZW50IH0pO1xyXG4gICAgICAgIHRoaXMuc2V0Rm9jdXMoJ3NlYXJjaElucHV0Jyk7XHJcbiAgICAgICAgLy8gRm9yIHNhdmUgYW5kIGNvbnRpbnVlIGZ1dHVyZSBpbXBsZW1lbnRhdGlvblxyXG4gICAgICAgIC8vdGhpcy5hZGRSb3coKTtcclxuICAgICAgfVxyXG4gICAgICAvLyBmb3IgU2F2ZVxyXG4gICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgICAgIHRoaXMuY2xhaW1zRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihvYmpEYXRhVG9FbWl0LmVycm9yLm1zZyk7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgLy8gVUkgdG9hc3Qgbm90aWZpY2F0aW9uc1xyXG4gIFVJX25vdGlmaWNhdGlvbnMoc3RhdHVzOiBzdHJpbmcsIG1lc3NhZ2U6IHN0cmluZykge1xyXG4gICAgdGhpcy5jbG9zZUVkaXQoJ1VJX25vdGlmaWNhdGlvbnMnKTtcclxuICB9XHJcblxyXG4gIGNsb3NlRXhwYW5kUm93ID0gKHJvdykgPT4ge1xyXG4gICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gICAgdGhpcy5jbGFpbXNGb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICBpZiAoIXRoaXMuaXNFZGl0Rm9ybSkge1xyXG4gICAgICBsZXQgZGF0YURlZiA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgIGNvbnN0IHJvd0lkID0gcm93W3RoaXMudW5pcXVlSWRlbnRpZmllcl07XHJcbiAgICAgIGxldCBpbmRleCA9IC0xO1xyXG4gICAgICBmb3IgKGxldCBpID0gMDsgaSA8IGRhdGFEZWYubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBpZiAoZGF0YURlZltpXVt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID09PSByb3dJZCkge1xyXG4gICAgICAgICAgaW5kZXggPSBpO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGRhdGFEZWYuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YURlZl07XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodChmYWxzZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcbiAgfVxyXG5cclxuICBleHBhbmRSb3cgPSAoaW5kZXgsIHJvdykgPT4ge1xyXG4gICAgaWYgKHRoaXMuaXNQb3B1cFZpc2libGUpIHtcclxuICAgICAgdGhpcy5zaG93UG9wdXAgPSB0cnVlO1xyXG4gICAgfVxyXG5cclxuICAgIGlmIChPYmplY3Qua2V5cyh0aGlzLmNsYWltc0Zvcm0uY29udHJvbHMpLmxlbmd0aCkge1xyXG4gICAgICBsZXQgZGF0YURlZiA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgIGRhdGFEZWYuc3BsaWNlKDAsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhRGVmXTtcclxuICAgIH1cclxuICAgIHRoaXMuaXNFZGl0Rm9ybSA9IHRydWU7XHJcbiAgICBpZiAodGhpcy5kYXRhTm9kZU5hbWUgPT09ICdmaWVsZGxpc3QnKSB7XHJcblxyXG4gICAgICByb3cuc2VsZWN0ZWRmaWVsZFR5cGUgPSByb3cuZmllbGRUeXBlLnZhbHVlO1xyXG4gICAgICByb3cucmVxdWlyZWQgPSByb3cucmVxdWlyZWQgPT0gJ1RydWUnID8gdHJ1ZSA6IGZhbHNlO1xyXG4gICAgICByb3cuZGVsZXRlID0gcm93LmRlbGV0ZSA9PSAnVHJ1ZScgPyB0cnVlIDogZmFsc2U7XHJcbiAgICAgIHJvdy5mYXNSZXBvcnRhYmxlID0gcm93LmZhc1JlcG9ydGFibGUgPT0gJ1RydWUnID8gdHJ1ZSA6IGZhbHNlO1xyXG5cclxuXHJcbiAgICB9XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZmlsdGVyZWREYXRhLmluZGV4T2Yocm93KTtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gdGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IHJvdyA/IG51bGwgOiByb3c7XHJcbiAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICghKHRoaXMuZXhwYW5kZWRFbGVtZW50ID09PSBudWxsKSkge1xyXG4gICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbCh0aGlzLnVuaXF1ZUlkZW50aWZpZXIsIG5ldyBGb3JtQ29udHJvbChyb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXSkpO1xyXG4gICAgICBpZiAodGhpcy5lZGl0YWJsZUNvbHVtbnMudmlld21vZGUgIT0gXCJUQUJcIikge1xyXG4gICAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZFJvd0ZpZWxkcyhjb2wpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuc2VjdGlvbi5mb3JFYWNoKChjb2wxKSA9PiB7XHJcbiAgICAgICAgICBjb2wxLmZpZWxkcy5mb3JFYWNoKChjb2wpID0+IHtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRSb3dGaWVsZHMoY29sKTtcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodCh0cnVlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICAgIH1cclxuICAgIHRoaXMucmVnaXN0ZXJGb3JtVmFsdWVDaGFuZ2UodGhpcy5jbGFpbXNGb3JtKTtcclxuICAgIC8vIEVkaXQgRXZlbnQgZGlzcGF0Y2hlclxyXG4gICAgbGV0IG9iakRhdGFUb0VtaXQ6IElGb3JtVXBkYXRlRXZlbnRGb3JtYXQ7XHJcblxyXG4gICAgdGhpcy5jb2x1bW5zYXJyYXkgPSBbXTtcclxuICAgIGlmICh0aGlzLmVkaXRhYmxlQ29sdW1ucy52aWV3bW9kZSA9PT0gXCJUQUJcIikge1xyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLnNlY3Rpb24uZm9yRWFjaCgoY29sMSkgPT4ge1xyXG4gICAgICAgIGNvbDEuZmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgICAgdGhpcy5jb2x1bW5zYXJyYXkucHVzaChjb2wpO1xyXG4gICAgICAgIH0pO1xyXG4gICAgICB9KTtcclxuICAgICAgb2JqRGF0YVRvRW1pdCA9IHtcclxuICAgICAgICBhY3Rpb246IEVBY3Rpb24uRURJVCxcclxuICAgICAgICBjb2x1bW5zOiB0aGlzLmNvbHVtbnNhcnJheSxcclxuICAgICAgICBkYXRhOiB0aGlzLmV4cGFuZGVkRWxlbWVudCxcclxuICAgICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOiBcIlwiIH0sXHJcbiAgICAgICAgZm9ybTogdGhpcy5jbGFpbXNGb3JtLFxyXG4gICAgICAgIGNvbnRyb2w6IHRoaXMuY29sdW1uc2FycmF5WzBdXHJcbiAgICAgIH07XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuXHJcbiAgICAgIG9iakRhdGFUb0VtaXQgPSB7XHJcbiAgICAgICAgYWN0aW9uOiBFQWN0aW9uLkVESVQsXHJcbiAgICAgICAgY29sdW1uczogdGhpcy5lZGl0YWJsZUZpZWxkcyxcclxuICAgICAgICBkYXRhOiB0aGlzLmV4cGFuZGVkRWxlbWVudCxcclxuICAgICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOiBcIlwiIH0sXHJcbiAgICAgICAgZm9ybTogdGhpcy5jbGFpbXNGb3JtLFxyXG4gICAgICAgIGNvbnRyb2w6IHRoaXMuZWRpdGFibGVGaWVsZHMuZ2V0KDApXHJcbiAgICAgIH07XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgIHRoaXMuc3VwcGdyaWRGb3JtID0gdGhpcy5jbGFpbXNGb3JtO1xyXG4gICAgdGhpcy5zZXRGb2N1cygpO1xyXG4gIH1cclxuXHJcbiAgYmluZE9wdGlvbnMgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmRpc3BsYXllZENvbHVtbnMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICBpZiAodGhpcy5lZGl0YWJsZUZpZWxkcy52aWV3bW9kZSAhPSB0aGlzLnZpZXdNb2RlKSB7XHJcblxyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5maWVsZE9wdGlvbnMubWFwKG9iaiA9PiAoeyAuLi5vYmogfSkpO1xyXG4gICAgICB0aGlzLmVkaXRhYmxlQ29sdW1ucyA9IHRoaXMuZmllbGRPcHRpb25zLm1hcChvYmogPT4gKHsgLi4ub2JqIH0pKTtcclxuXHJcbiAgICB9XHJcbiAgICB0aGlzLmNsYWltc0Zvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuXHJcbiAgICBpZiAodGhpcy5zb3VyY2VSZXF1ZXN0KSB7XHJcbiAgICAgIHRoaXMuZ2V0RGF0YSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4udGhpcy5kYXRhXTtcclxuICAgICAgdGhpcy5wYWdpbmF0aW9uT3B0aW9ucyA9IHRoaXMucGFnZVNpemVPcHRpb25zOyAvLyBwYWdlIHNpemUgb3B0aW9uc1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7IC8vIHBhZ2luYXRpb25cclxuICAgICAgdGhpcy5sb2FkZWQgPSB0cnVlO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAodGhpcy5kaXNwbGF5ZWRDb2x1bW5zLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICAvLy8vIGZ1dHVyZSBJbXBsZW1lbnRhdGlvblxyXG4gICAgfVxyXG5cclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmhlbHBlci5nZXREYXRhKHRoaXMuc291cmNlUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICBpZiAodGhpcy5kYXRhTm9kZU5hbWUgPT09ICdmaWVsZGxpc3QnKSB7XHJcbiAgICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSByZXNwb25zZS5maWVsZExpc3QuX2VtYmVkZGVkLmxpc3Ryb3c7XHJcbiAgICAgICAgdGhpcy5lZGl0YWJsZWZpZWxkc0FycmF5ID0gcmVzcG9uc2UuZmllbGRMaXN0Ll9lbWJlZGRlZC5saXN0cm93O1xyXG4gICAgICAgIHRoaXMuZWRpdGFibGVmaWVsZHNBcnJheS5mb3JFYWNoKChmaWVsZCkgPT4ge1xyXG4gICAgICAgICAgZmllbGQuc2VsZWN0ZWRmaWVsZFR5cGUgPSBmaWVsZC5maWVsZFR5cGUudGV4dDtcclxuICAgICAgICAgIGZpZWxkLlNlbGVjdGVkZmllbGRJZCA9IGZpZWxkLmZpZWxkVHlwZS52YWx1ZTtcclxuICAgICAgICB9KTtcclxuXHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGVsc2UgaWYgKHRoaXMuZGF0YU5vZGVOYW1lID09PSAnaW5kZXhsaXN0Jykge1xyXG4gICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gcmVzcG9uc2UuaW5kZXhMaXN0Ll9lbWJlZGRlZC5saXN0cm93O1xyXG5cclxuICAgICAgfVxyXG5cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSByZXNwb25zZS5fZW1iZWRkZWRbdGhpcy5kYXRhTm9kZU5hbWVdO1xyXG4gICAgICB9XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHsgYWN0aW9uOiBFQWN0aW9uLk9OUkVOREVSLCBkYXRhOiB0aGlzLmRhdGFTb3VyY2UuZGF0YSB9KTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgb25CbHVyID0gKGRhdGEpID0+IHsgfVxyXG5cclxuICByZWdpc3RlckZvcm1WYWx1ZUNoYW5nZShmb3JtR3JvdXA6IEZvcm1Hcm91cCkge1xyXG4gICAgaWYgKHRoaXMuaXNQb3B1cFZpc2libGUgJiYgdGhpcy5lZGl0YWJsZUNvbHVtbnMudmlld21vZGUgPT09IFwiVEFCXCIpIHtcclxuICAgICAgdGhpcy5jb2x1bW5zYXJyYXkgPSBbXTtcclxuXHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuc2VjdGlvbi5mb3JFYWNoKChjb2wxKSA9PiB7XHJcbiAgICAgICAgY29sMS5maWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLmNvbHVtbnNhcnJheS5wdXNoKGNvbCk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH0pO1xyXG4gICAgICBmb3JtR3JvdXAudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoKSA9PiB7XHJcbiAgICAgICAgbGV0IG9iakRhdGFUb0VtaXQ6IElGb3JtVXBkYXRlRXZlbnRGb3JtYXQgPSB7XHJcbiAgICAgICAgICBhY3Rpb246IEVBY3Rpb24uRk9STURJUlRZLFxyXG4gICAgICAgICAgY29sdW1uczogdGhpcy5jb2x1bW5zYXJyYXksXHJcbiAgICAgICAgICBkYXRhOiB0aGlzLnN1cHBncmlkRm9ybS5nZXRSYXdWYWx1ZSgpLFxyXG4gICAgICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzogXCJcIiB9LFxyXG4gICAgICAgICAgZm9ybTogdGhpcy5zdXBwZ3JpZEZvcm0sXHJcbiAgICAgICAgICBjb250cm9sOiB0aGlzLmNvbHVtbnNhcnJheVswXVxyXG4gICAgICAgIH07XHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgICAgICB0aGlzLnBhcmVudEZvcm0ubWFya0FzRGlydHkoKTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcblxyXG5cclxuXHJcbiAgICBlbHNlIHtcclxuXHJcbiAgICAgIGZvcm1Hcm91cC52YWx1ZUNoYW5nZXMuc3Vic2NyaWJlKCgpID0+IHtcclxuICAgICAgICBsZXQgb2JqRGF0YVRvRW1pdDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdCA9IHtcclxuICAgICAgICAgIGFjdGlvbjogRUFjdGlvbi5GT1JNRElSVFksXHJcbiAgICAgICAgICBjb2x1bW5zOiB0aGlzLmVkaXRhYmxlRmllbGRzLFxyXG4gICAgICAgICAgZGF0YTogdGhpcy5jbGFpbXNGb3JtLmdldFJhd1ZhbHVlKCksXHJcbiAgICAgICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOiBcIlwiIH0sXHJcbiAgICAgICAgICBmb3JtOiB0aGlzLmNsYWltc0Zvcm0sXHJcbiAgICAgICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlRmllbGRzLmdldCgwKVxyXG4gICAgICAgIH07XHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgICAgICB0aGlzLnBhcmVudEZvcm0ubWFya0FzRGlydHkoKTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcblxyXG4gIH1cclxuXHJcbiAgaXNUb1Nob3dSb3cgPSAoaW5kZXg6IG51bWJlciwgcm93OiBhbnkpID0+IHtcclxuICAgIGlmICghKHJvd1t0aGlzLnVuaXF1ZUNvbHVtbl0pKSB7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIHJldHVybiB0cnVlO1xyXG4gIH1cclxuXHJcbiAgc2V0Rm9jdXMgPSAoaWQ6IHN0cmluZyA9IFwic2F2ZUJ0blwiKSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgbGV0IGVsZW1lbnQgPSB0aGlzLmVsUmVmLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcignIycgKyBpZCk7XHJcbiAgICAgIGlmIChlbGVtZW50KVxyXG4gICAgICAgIHRoaXMuZWxSZWYubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCcjJyArIGlkKS5mb2N1cygpO1xyXG4gICAgfSwgMCk7XHJcbiAgfVxyXG5cclxuICByb3dTYXZlRmllbGRzKGNvbDogYW55KSB7XHJcbiAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgIT09ICdhY3Rpb24nICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgIT0gdGhpcy51bmlxdWVJZGVudGlmaWVyLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgbGV0IHJvdyA9IHRoaXMuY2xhaW1zRm9ybS5nZXRSYXdWYWx1ZSgpO1xyXG4gICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5kcm9wZG93bikge1xyXG4gICAgICAgIGxldCBkcm9wZG93bkZpZWxkUHJvcCA9IChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcyk7XHJcbiAgICAgICAgbGV0IGZpbHRlcmVkUmVjb3JkID0gKGRyb3Bkb3duRmllbGRQcm9wLm9wdGlvbnMgYXMgQXJyYXk8eyBsYWJlbDogJycsIHZhbHVlOiAnJywgaWNvblNyYzogJycgfT4pLmZpbHRlcihvcHRpb24gPT4geyByZXR1cm4gb3B0aW9uLnZhbHVlID09IHJvd1tkcm9wZG93bkZpZWxkUHJvcC5uYW1lXSB9KTtcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2Ryb3Bkb3duRmllbGRQcm9wLnZpZXdWYWx1ZV0gPSBmaWx0ZXJlZFJlY29yZC5sZW5ndGggPiAwID8gZmlsdGVyZWRSZWNvcmRbMF0ubGFiZWwgOiAnJztcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtkcm9wZG93bkZpZWxkUHJvcC52YWx1ZVByb3BlcnR5XSA9IHJvd1tkcm9wZG93bkZpZWxkUHJvcC52YWx1ZVByb3BlcnR5XTtcclxuICAgICAgfSBlbHNlIGlmIChjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmNvZGVMb29rdXAgfHwgY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5zdXBwbGVtZW50YWxHcmlkKSB7XHJcblxyXG4gICAgICAgIGlmIChyb3cgJiYgQXJyYXkuaXNBcnJheShyb3dbY29sLm5hbWVdKSkge1xyXG5cclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdID0gcm93W2NvbC5uYW1lXS5tYXAoZnVuY3Rpb24gKGEpIHsgcmV0dXJuIGEuc2hvcnRDb2RlICsgXCIgXCIgKyBhLmRlc2MgfSkuam9pbignLCcpO1xyXG4gICAgICAgICAgcm93W2NvbC5uYW1lXS5mb3JFYWNoKGVsZW1lbnQgPT4ge1xyXG5cclxuICAgICAgICAgICAgY29uc3QgZmlsdGVyZWRWYWx1ZSA9IHJvd1tjb2wubmFtZV0uZmlsdGVyKCh4KSA9PiAoeC5pZCA9PT0gZWxlbWVudC5pZCkpO1xyXG4gICAgICAgICAgICBpZiAoIWZpbHRlcmVkVmFsdWUgfHwgZmlsdGVyZWRWYWx1ZS5sZW5ndGggPT09IDApIHtcclxuICAgICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wudmFsdWVQcm9wZXJ0eV0ucHVzaChlbGVtZW50KTtcclxuXHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgICBlbHNlIHtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdID0gcm93W2NvbC5uYW1lXS5zaG9ydENvZGUgKyBcIiBcIiArIHJvd1tjb2wubmFtZV0uZGVzYztcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC52YWx1ZVByb3BlcnR5XSA9IHJvd1tjb2wubmFtZV0uaWQ7XHJcblxyXG4gICAgICAgIH1cclxuXHJcblxyXG5cclxuXHJcbiAgICAgIH1cclxuICAgICAgZWxzZSBpZiAoY29sLmZpZWxkVHlwZSA9PSBFRmllbGRzVHlwZS5vcmdoTG9va3VwKSB7XHJcbiAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gcm93W2NvbC5uYW1lXTtcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdID0gcm93W2NvbC5uYW1lXS5zaG9ydENvZGUgKyBcIiBcIiArIHJvd1tjb2wubmFtZV0uZGVzYztcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wudmFsdWVQcm9wZXJ0eV0gPSByb3dbY29sLm5hbWVdLmlkO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2UgaWYgKGNvbC5maWVsZFR5cGUgPT0gRUZpZWxkc1R5cGUuY3J1ZExvb2t1cCkge1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHJvd1tjb2wubmFtZV07XHJcbiAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLmxhYmVsXSA9IHJvd1tjb2wubmFtZV0ubmFtZTtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIGlmIChjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLnVzZXJMb29rdXApIHtcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0gPSByb3dbY29sLm5hbWVdLm5hbWU7XHJcbiAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLnZhbHVlUHJvcGVydHldID0gcm93W2NvbC5uYW1lXS5pZDtcclxuICAgICAgfSBlbHNlIGlmIChjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmR4Y0RhdGUpIHtcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdOyAvLy8vIHRoaXMuZGF0ZUhlbHBlci5jb252ZXJ0RGF0ZVRvQ29udHJvbEZvcm1hdChyb3dbY29sLm5hbWVdLCAoY29sIGFzIElEYXRlUHJvcGVydGllcykuZm9ybWF0KTtcclxuICAgICAgfVxyXG4gICAgICBlbHNlIHtcclxuICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBleHBhbmRSb3dGaWVsZHMoY29sOiBhbnkpIHtcclxuICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicpIHtcclxuICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpID09PSB0aGlzLnVuaXF1ZUlkZW50aWZpZXIudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC52YWx1ZVByb3BlcnR5XSA9IDA7XHJcbiAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNvZGVMb29rdXAgJiYgISh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gaW5zdGFuY2VvZiBPYmplY3QpKSB7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB7IGlkOiBwYXJzZUludCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0pLCBzaG9ydENvZGU6IFwiXCIsIGRlc2M6IHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0sIGNvZGVUYWJsZTogXCJcIiwgcmVsYXRlZFNob3J0Q29kZTogXCJcIiB9O1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuc3VwcGxlbWVudGFsR3JpZCAmJiAhKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSBpbnN0YW5jZW9mIE9iamVjdCkpIHtcclxuICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHsgaWQ6IHBhcnNlSW50KHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSksIHNob3J0Q29kZTogXCJcIiwgZGVzYzogdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLmxhYmVsXSwgY29kZVRhYmxlOiBcIlwiLCByZWxhdGVkU2hvcnRDb2RlOiBcIlwiIH07XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5vcmdoTG9va3VwICYmICEodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdIGluc3RhbmNlb2YgT2JqZWN0KSkge1xyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0geyBpZDogcGFyc2VJbnQodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdKSwgc2hvcnRDb2RlOiBcIlwiLCBkZXNjOiB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdLCBjb2RlVGFibGU6IFwiXCIsIHJlbGF0ZWRTaG9ydENvZGU6IFwiXCIgfTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNydWRMb29rdXAgJiYgISh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gaW5zdGFuY2VvZiBPYmplY3QpKSB7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB7IGlkOiBwYXJzZUludCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0pLCBzaG9ydENvZGU6IFwiXCIsIGRlc2M6IHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0sIGNvZGVUYWJsZTogXCJcIiwgcmVsYXRlZFNob3J0Q29kZTogXCJcIiB9O1xyXG4gICAgICAgIFxyXG4gICAgICAgIH1cclxuICAgICAgICBlbHNlXHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV07XHJcblxyXG4gICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5kcm9wZG93bikge1xyXG4gICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS52aWV3VmFsdWVdID0gdGhpcy5leHBhbmRlZEVsZW1lbnRbKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS52aWV3VmFsdWVdO1xyXG5cdFx0ICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKCB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuXHRcdCAgXHRcclxuXHRcdFx0XHRcdGlmICgoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLmlzQXBwbHlDaGFuZ2VFdmVudCkge1xyXG4gICAgICAgICAgICBjb25zdCBjb250cm9sID0gY29sIGFzIElEcm9wZG93blByb3BlcnRpZXM7XHJcbiAgICAgICAgICAgIGNvbnN0IGZvcm1Db250cm9sVXBkYXRlciA9IHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyO1xyXG4gICAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uZ2V0KGNvbC5uYW1lKS52YWx1ZUNoYW5nZXMuc3Vic2NyaWJlKChkYXRhKSA9PiB7XHJcbiAgICAgICAgICAgICAgdGhpcy5wYXJlbnRGb3JtLm1hcmtBc0RpcnR5KCk7XHJcbiAgICAgICAgICAgICAgZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoeyBhY3Rpb246IEVBY3Rpb24uQ0hBTkdFLCBjb2x1bW5zOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhOiBkYXRhLCBjb250cm9sOiBjb250cm9sLCBmb3JtOiB0aGlzLmNsYWltc0Zvcm0gfSk7XHJcbiAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmR4Y0RhdGUpIHtcclxuICAgICAgICAgIC8vIC8vIGxldCBkYXRlID0gdGhpcy5kYXRlSGVscGVyLmNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0KG5ldyBEYXRlKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSkpO1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGFkZFJvd0ZpZWxkcyhjb2w6IGFueSwgY3J1ZEZvcm1Nb2RlbDogYW55KSB7XHJcbiAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgIT09ICdhY3Rpb24nKSB7XHJcbiAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSA9PT0gdGhpcy51bmlxdWVJZGVudGlmaWVyLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC52YWx1ZVByb3BlcnR5XSA9IDA7XHJcbiAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgwLFxyXG4gICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIGNydWRGb3JtTW9kZWxbY29sLm5hbWVdID0gJyc7XHJcbiAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICBjcnVkRm9ybU1vZGVsWyhjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykudmlld1ZhbHVlXSA9ICcnO1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLm9wdGlvbnMubGVuZ3RoIDwgMSA/ICcnIDogKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS5vcHRpb25zWzBdLnZhbHVlLFxyXG4gICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcblxyXG4gICAgICAgICAgaWYgKChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykuaXNBcHBseUNoYW5nZUV2ZW50KSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGNvbnRyb2wgPSBjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcztcclxuICAgICAgICAgICAgY29uc3QgZm9ybUNvbnRyb2xVcGRhdGVyID0gdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXI7XHJcbiAgICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5nZXQoY29sLm5hbWUpLnZhbHVlQ2hhbmdlcy5zdWJzY3JpYmUoKGRhdGEpID0+IHtcclxuICAgICAgICAgICAgICB0aGlzLnBhcmVudEZvcm0ubWFya0FzRGlydHkoKTtcclxuICAgICAgICAgICAgICBmb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7IGFjdGlvbjogRUFjdGlvbi5DSEFOR0UsIGNvbHVtbnM6IHRoaXMuZWRpdGFibGVGaWVsZHMsIGRhdGE6IGRhdGEsIGNvbnRyb2w6IGNvbnRyb2wsIGZvcm06IHRoaXMuY2xhaW1zRm9ybSB9KTtcclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgIH0gZWxzZSBpZiAoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuY2hlY2tib3gpIHtcclxuICAgICAgICAgIHRoaXMuY2xhaW1zRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woKGNvbCBhcyBJQ2hlY2tib3hQcm9wZXJ0aWVzKS5jaGVja2VkLFxyXG4gICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2UgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNydWRMb29rdXApIHtcclxuICAgICAgICAgIGNydWRGb3JtTW9kZWxbY29sLm5hbWVdID0ge307XHJcbiAgICAgICAgICB0aGlzLmNsYWltc0Zvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKGNydWRGb3JtTW9kZWxbY29sLm5hbWVdLFxyXG4gICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2UgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNvZGVMb29rdXAgfHwgY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuc3VwcGxlbWVudGFsR3JpZCB8fCBjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS51c2VyTG9va3VwKSB7XHJcbiAgICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSA9IHt9O1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbChjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG5cclxuICAgICAgICAgIGlmICgoY29sIGFzIElDb2RlTG9va3VwUHJvcGVydGllcykuaXNBcHBseUNoYW5nZUV2ZW50KSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGNvbnRyb2wgPSBjb2wgYXMgSUNvZGVMb29rdXBQcm9wZXJ0aWVzO1xyXG4gICAgICAgICAgICBjb25zdCBmb3JtQ29udHJvbFVwZGF0ZXIgPSB0aGlzLmZvcm1Db250cm9sVXBkYXRlcjtcclxuICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmdldChjb2wubmFtZSkudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoZGF0YSkgPT4ge1xyXG4gICAgICAgICAgICAgIHRoaXMucGFyZW50Rm9ybS5tYXJrQXNEaXJ0eSgpO1xyXG4gICAgICAgICAgICAgIGZvcm1Db250cm9sVXBkYXRlci5lbWl0KHsgYWN0aW9uOiBFQWN0aW9uLkNIQU5HRSwgY29sdW1uczogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YTogZGF0YSwgY29udHJvbDogY29udHJvbCwgZm9ybTogdGhpcy5jbGFpbXNGb3JtIH0pO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBlbHNlIGlmIChjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5vcmdoTG9va3VwKSB7XHJcbiAgICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSA9IHt9O1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbChjcnVkRm9ybU1vZGVsW2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG5cclxuICAgICAgICAgIGlmICgoY29sIGFzIElPcmdoTG9va3VwUHJvcGVydGllcykuaXNBcHBseUNoYW5nZUV2ZW50KSB7XHJcbiAgICAgICAgICAgIGNvbnN0IGNvbnRyb2wgPSBjb2wgYXMgSU9yZ2hMb29rdXBQcm9wZXJ0aWVzO1xyXG4gICAgICAgICAgICBjb25zdCBmb3JtQ29udHJvbFVwZGF0ZXIgPSB0aGlzLmZvcm1Db250cm9sVXBkYXRlcjtcclxuICAgICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmdldChjb2wubmFtZSkudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoZGF0YSkgPT4ge1xyXG4gICAgICAgICAgICAgIHRoaXMucGFyZW50Rm9ybS5tYXJrQXNEaXJ0eSgpO1xyXG4gICAgICAgICAgICAgIGZvcm1Db250cm9sVXBkYXRlci5lbWl0KHsgYWN0aW9uOiBFQWN0aW9uLkNIQU5HRSwgY29sdW1uczogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YTogZGF0YSwgY29udHJvbDogY29udHJvbCwgZm9ybTogdGhpcy5jbGFpbXNGb3JtIH0pO1xyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgfVxyXG4gICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5jbGFpbXNGb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgnJyxcclxuICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbn1cclxuIl19