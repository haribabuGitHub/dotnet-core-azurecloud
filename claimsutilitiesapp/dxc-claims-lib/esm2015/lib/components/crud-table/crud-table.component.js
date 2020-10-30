/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/crud-table/crud-table.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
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
import { ServiceRequest, baseGridStatePath, baseResourcePath } from './../../service-resource.constant';
import { HttpParams } from '@angular/common/http';
import { ELookupType, Mode, GridMode } from './../../models/lookup/lookup';
import { CrudGridHelper } from './../../helpers/crud-grid/crud-grid-helper';
import { Helper } from './../../helpers/date/helper';
/** @type {?} */
const ResourceRequest = {
    url: '',
    methodtype: EMethod.GET
};
/** @type {?} */
const GridStateRequest = {
    url: '',
    methodtype: EMethod.GET,
    params: new HttpParams().set('gridId', 'codelookuptext1').set('start', '0')
};
export class AssureCrudTableComponent {
    /**
     * @param {?} fb
     * @param {?} dialog
     * @param {?} helper
     * @param {?} messageService
     * @param {?} confirmationDialogService
     * @param {?} config
     * @param {?} crudHelper
     * @param {?} elRef
     * @param {?} dateHelper
     */
    constructor(fb, dialog, helper, messageService, confirmationDialogService, config, crudHelper, elRef, dateHelper) {
        this.fb = fb;
        this.dialog = dialog;
        this.helper = helper;
        this.messageService = messageService;
        this.confirmationDialogService = confirmationDialogService;
        this.config = config;
        this.crudHelper = crudHelper;
        this.elRef = elRef;
        this.dateHelper = dateHelper;
        this.allowpagination = false;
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
        this.resourceRequest = ResourceRequest;
        this.lookupMode = Mode;
        this.GridModeValues = GridMode;
        this.lookupType = ELookupType;
        this.distributionValue = { id: 0, desc: '', shortCode: '', table: '' };
        this.isEditForm = false;
        this.fieldOptions = List();
        this.reload = (/**
         * @return {?}
         */
        () => {
            this.bindOptions();
        });
        this.setDataSourceAttributes = (/**
         * @return {?}
         */
        () => {
            this.dataSource.sort = this.sort;
        });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.addRow = (/**
         * @return {?}
         */
        () => {
            if (this.isAddRequired) {
                this.isEditForm = false;
                if (Object.keys(this.crudOpertaionForm.controls).length) {
                    return;
                }
                /** @type {?} */
                let crudFormModel = {};
                crudFormModel[this.uniqueIdentifier] = "";
                this.crudOpertaionForm = this.fb.group({});
                this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                (col) => {
                    if (col && col.name.toLowerCase() !== 'action' && col.visible != false) {
                        if (col && col.name.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
                            crudFormModel[col.valueProperty] = 0;
                            this.crudOpertaionForm.addControl(col.name, new FormControl(0, (col.required && col.required == true) ? Validators.required : null));
                        }
                        else {
                            crudFormModel[col.name] = '';
                            if (col.fieldType == this.fieldsType.dropdown) {
                                crudFormModel[((/** @type {?} */ (col))).viewValue] = '';
                                this.crudOpertaionForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).options.length < 1 ? '' : ((/** @type {?} */ (col))).options[0].value, (col.required && col.required == true) ? Validators.required : null));
                                if (((/** @type {?} */ (col))).isApplyChangeEvent) {
                                    /** @type {?} */
                                    const control = (/** @type {?} */ (col));
                                    /** @type {?} */
                                    const formControlUpdater = this.formControlUpdater;
                                    this.crudOpertaionForm.get(col.name).valueChanges.subscribe((/**
                                     * @param {?} data
                                     * @return {?}
                                     */
                                    (data) => {
                                        this.onChangeRegister(this.dataSource.data);
                                        formControlUpdater.emit({ action: EAction.CHANGE, columns: this.editableFields, data: data, control: control, form: this.crudOpertaionForm });
                                    }));
                                }
                            }
                            else if (col.fieldType == this.fieldsType.checkbox) {
                                this.crudOpertaionForm.addControl(col.name, new FormControl(((/** @type {?} */ (col))).checked, (col.required && col.required == true) ? Validators.required : null));
                            }
                            else if (col.fieldType == this.fieldsType.codeLookup) {
                                crudFormModel[col.name] = {};
                                this.crudOpertaionForm.addControl(col.name, new FormControl(crudFormModel[col.name], (col.required && col.required == true) ? Validators.required : null));
                            }
                            else {
                                this.crudOpertaionForm.addControl(col.name, new FormControl('', (col.required && col.required == true) ? Validators.required : null));
                            }
                        }
                    }
                }));
                this.registerFormValueChange(this.crudOpertaionForm);
                /** @type {?} */
                const data = this.dataSource.data;
                data.unshift(crudFormModel);
                this.expandedElement = crudFormModel;
                this.dataSource.data = [...data];
                this.tableHeight = this.crudHelper.calculateFormHeight(true, this.tableHeight);
            }
            this.setFocus();
        });
        this.deleteRow = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            if (this.deleteRequest) {
                /** @type {?} */
                const options = {
                    title: this.config.configservice.Resource.deleteTitle,
                    message: this.config.configservice.Resource.confirmDeleteMsg,
                    cancelText: this.config.configservice.Resource.cancelButtonText,
                    confirmText: this.config.configservice.Resource.confirmTitle
                };
                this.confirmationDialogService.confirm(options);
                this.confirmationDialogService.confirmed().subscribe((/**
                 * @param {?} confirmed
                 * @return {?}
                 */
                confirmed => {
                    if (confirmed) {
                        this.helper.deleteData(this.deleteRequest, this.uniqueIdentifier, row).subscribe((/**
                         * @param {?} response
                         * @return {?}
                         */
                        (response) => {
                            if (response == true) {
                                this.removeRowFromDataSource(row);
                                this.data = [...this.dataSource.data];
                                this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
                                this.messageService.Success(this.resource.deleteSuccess);
                            }
                            else {
                                this.messageService.Error(response);
                            }
                        }));
                    }
                }));
            }
            else {
                this.removeRowFromDataSource(row);
                this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
                this.onChangeRegister(this.dataSource.data);
                // After Delete Event Emitter
                this.formControlUpdater.emit({ action: EAction.DELETE, columns: this.editableFields, data: row });
            }
        });
        this.removeRowFromDataSource = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            /** @type {?} */
            const index = this.dataSource.data.indexOf(row);
            this.dataSource.data.splice(index, 1);
            /** @type {?} */
            const data = this.dataSource.data;
            this.dataSource.data = [...data];
        });
        this.rowsave = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            if (this.crudOpertaionForm.invalid) {
                Object.values(this.crudOpertaionForm.controls).forEach((/**
                 * @param {?} control
                 * @return {?}
                 */
                control => {
                    if (control.errors && control.errors.required)
                        control.markAsTouched();
                }));
                return false;
            }
            // Befor Save Event Emitter
            /** @type {?} */
            let objDataToEmit = {
                action: EAction.BEFORESAVE,
                columns: this.editableFields,
                data: this.crudOpertaionForm.getRawValue(),
                error: { isError: false, msg: "" },
                form: this.crudOpertaionForm,
                control: this.editableFields.get(0)
            };
            this.formControlUpdater.emit(objDataToEmit);
            if (!objDataToEmit.error.isError) {
                if (!this.isEditForm) {
                    /** @type {?} */
                    const minUniqueIdentifier = Math.min.apply(null, this.dataSource.data.map((/**
                     * @param {?} data
                     * @return {?}
                     */
                    (data) => data[this.uniqueIdentifier])));
                    if (minUniqueIdentifier < 0) {
                        this.expandedElement[this.uniqueIdentifier] = minUniqueIdentifier - 1;
                    }
                    else {
                        this.expandedElement[this.uniqueIdentifier] = -1;
                    }
                }
                this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                (col) => {
                    if (col && col.name.toLowerCase() !== 'action' && col.name.toLowerCase() != this.uniqueIdentifier.toLowerCase() && col.visible != false) {
                        /** @type {?} */
                        let row = this.crudOpertaionForm.getRawValue();
                        if (col.fieldType == EFieldsType.dropdown) {
                            /** @type {?} */
                            let dropdownFieldProp = ((/** @type {?} */ (col)));
                            /** @type {?} */
                            let filteredRecord = ((/** @type {?} */ (dropdownFieldProp.options))).filter((/**
                             * @param {?} option
                             * @return {?}
                             */
                            option => { return option.value == row[dropdownFieldProp.name]; }));
                            this.expandedElement[dropdownFieldProp.viewValue] = filteredRecord.length > 0 ? filteredRecord[0].label : '';
                            this.expandedElement[dropdownFieldProp.valueProperty] = row[dropdownFieldProp.valueProperty];
                        }
                        else if (col.fieldType == EFieldsType.codeLookup) {
                            this.expandedElement[col.name] = row[col.name];
                            this.expandedElement[col.label] = row[col.name].shortCode + " " + row[col.name].desc;
                        }
                        else if (col.fieldType == EFieldsType.dxcDate) {
                            this.expandedElement[col.name] = this.dateHelper.convertDateToControlFormat(row[col.name], ((/** @type {?} */ (col))).format);
                        }
                        else {
                            this.expandedElement[col.name] = row[col.name];
                        }
                    }
                }));
                this.customColumnRenderer.emit(this.expandedElement);
                /** @type {?} */
                let serverRequest = undefined;
                /** @type {?} */
                const data = this.dataSource.data;
                if (this.selectedRowIndex > -1) {
                    serverRequest = this.editRequest;
                    data[this.selectedRowIndex] = this.expandedElement;
                }
                else {
                    serverRequest = this.createRequest;
                }
                if (serverRequest != null && this.expandedElement) {
                    /** @type {?} */
                    let selectedRowIndex = this.selectedRowIndex;
                    this.helper.saveData(serverRequest, this.expandedElement).subscribe((/**
                     * @param {?} response
                     * @return {?}
                     */
                    (response) => {
                        if (response == true) {
                            if (selectedRowIndex > -1)
                                this.dataSource.data = data;
                            else
                                this.getData();
                            selectedRowIndex = -1;
                            // After save Event Emitter
                            this.formControlUpdater.emit({ action: EAction.ADD, columns: this.editableFields, data: this.expandedElement });
                            this.messageService.Success(this.resource.saveSuccess);
                        }
                        else {
                            this.messageService.Error(response);
                        }
                    }));
                }
                else {
                    this.dataSource.data = data;
                    // After save Event Emitter
                    this.formControlUpdater.emit({ action: EAction.ADD, columns: this.editableFields, data: this.expandedElement });
                    // For save and continue future implementation
                    //this.addRow();
                }
                // for Save
                this.expandedElement = null;
                this.onChangeRegister(data);
                this.crudOpertaionForm = this.fb.group({});
            }
            else {
                this.messageService.Error(objDataToEmit.error.msg);
                return false;
            }
            this.isEditForm = false;
        });
        this.closeExpandRow = (/**
         * @param {?} row
         * @return {?}
         */
        (row) => {
            this.expandedElement = null;
            this.crudOpertaionForm = this.fb.group({});
            if (!this.isEditForm) {
                /** @type {?} */
                let dataDef = [...this.dataSource.data];
                /** @type {?} */
                const rowId = row[this.uniqueIdentifier];
                /** @type {?} */
                let index = -1;
                for (let i = 0; i < dataDef.length; i++) {
                    if (dataDef[i][this.uniqueIdentifier] === rowId) {
                        index = i;
                        break;
                    }
                }
                dataDef.splice(index, 1);
                this.dataSource.data = [...dataDef];
            }
            else {
                this.isEditForm = false;
            }
            this.tableHeight = this.crudHelper.calculateFormHeight(false, this.tableHeight);
        });
        this.expandRow = (/**
         * @param {?} index
         * @param {?} row
         * @return {?}
         */
        (index, row) => {
            if (Object.keys(this.crudOpertaionForm.controls).length) {
                /** @type {?} */
                let dataDef = [...this.dataSource.data];
                dataDef.splice(0, 1);
                this.dataSource.data = [...dataDef];
            }
            this.isEditForm = true;
            this.selectedRowIndex = this.dataSource.filteredData.indexOf(row);
            this.expandedElement = this.expandedElement === row ? null : row;
            this.crudOpertaionForm = this.fb.group({});
            if (!(this.expandedElement === null)) {
                this.crudOpertaionForm.addControl(this.uniqueIdentifier, new FormControl(row[this.uniqueIdentifier]));
                this.editableFields.forEach((/**
                 * @param {?} col
                 * @return {?}
                 */
                (col) => {
                    if (col && col.name.toLowerCase() !== 'action' && col.visible != false) {
                        if (col && col.name.toLowerCase() === this.uniqueIdentifier.toLowerCase()) {
                            this.expandedElement[col.valueProperty] = 0;
                            this.crudOpertaionForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                        }
                        else {
                            if (col.fieldType == this.fieldsType.codeLookup && !(this.expandedElement[col.name] instanceof Object)) {
                                this.expandedElement[col.name] = { id: parseInt(this.expandedElement[col.name]), shortCode: "", desc: this.expandedElement[col.label], codeTable: "", relatedShortCode: "" };
                            }
                            else
                                this.expandedElement[col.name] = this.expandedElement[col.name];
                            if (col.fieldType == this.fieldsType.dropdown) {
                                this.expandedElement[((/** @type {?} */ (col))).viewValue] = this.expandedElement[((/** @type {?} */ (col))).viewValue];
                            }
                            if (col.fieldType == this.fieldsType.dxcDate) {
                                /** @type {?} */
                                let date = this.dateHelper.convertDateToUserFormat(new Date(this.expandedElement[col.name]));
                                this.crudOpertaionForm.addControl(col.name, new FormControl(date, (col.required && col.required == true) ? Validators.required : null));
                            }
                            else {
                                this.crudOpertaionForm.addControl(col.name, new FormControl(this.expandedElement[col.name], (col.required && col.required == true) ? Validators.required : null));
                            }
                        }
                    }
                }));
                this.tableHeight = this.crudHelper.calculateFormHeight(true, this.tableHeight);
            }
            this.registerFormValueChange(this.crudOpertaionForm);
            // Edit Event dispatcher
            /** @type {?} */
            let objDataToEmit = {
                action: EAction.EDIT,
                columns: this.editableFields,
                data: this.expandedElement,
                error: { isError: false, msg: "" },
                form: this.crudOpertaionForm,
                control: this.editableFields.get(0)
            };
            this.formControlUpdater.emit(objDataToEmit);
            this.setFocus();
        });
        this.bindOptions = (/**
         * @return {?}
         */
        () => {
            this.displayedColumns = this.columns;
            //this.editableFields = this.editableColumns;
            this.editableFields = this.fieldOptions.map((/**
             * @param {?} obj
             * @return {?}
             */
            obj => (Object.assign({}, obj))));
            this.editableColumns = this.fieldOptions.map((/**
             * @param {?} obj
             * @return {?}
             */
            obj => (Object.assign({}, obj))));
            this.crudOpertaionForm = this.fb.group({});
            if (this.sourceRequest) {
                this.getData();
            }
            else {
                this.dataSource.data = [...this.data];
                this.paginationOptions = this.pageSizeOptions; // page size options
                this.dataSource.paginator = this.paginator; // pagination
                this.loaded = true;
                this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
                this.onChangeRegister(this.dataSource.data);
            }
            if (this.displayedColumns.length === 0) {
                //// future Implementation
            }
            if (this.editableFields.count() === 0) {
                //// future Implementation
            }
        });
        this.getData = (/**
         * @return {?}
         */
        () => {
            this.helper.getData(this.sourceRequest).subscribe((/**
             * @param {?} response
             * @return {?}
             */
            (response) => {
                this.dataSource.data = response._embedded[this.dataNodeName];
                this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
            }));
        });
        this.onBlur = (/**
         * @param {?} data
         * @return {?}
         */
        (data) => { });
        this.isToShowRow = (/**
         * @param {?} index
         * @param {?} row
         * @return {?}
         */
        (index, row) => {
            if (!(row[this.uniqueColumn])) {
                return false;
            }
            return true;
        });
        this.setFocus = (/**
         * @return {?}
         */
        () => {
            setTimeout((/**
             * @return {?}
             */
            () => {
                this.elRef.nativeElement.querySelector('#saveBtn').focus();
            }), 0);
        });
        /** @type {?} */
        let url = '';
        /** @type {?} */
        let server = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseGridStatePath.replace('{gridid}', 'codelookuptextnew');
        this.gridStateRequest.url = url;
        url = '';
        server = this.config.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
        url = server + '/' + baseResourcePath.replace('{pageid}', '9112');
        this.resourceRequest.url = url;
    }
    /**
     * @return {?}
     */
    get state() {
        return this.distributionValue;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    set state(value) {
        this.distributionValue = value;
        this.stateChange.emit(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.isSearchable = this.searchable; // search
        this.maxCharsInColumn = this.maxChar; // maximum charatcters in a column
        this.dataSource.data = [];
        this.globalResource = this.config.configservice.Resource;
        this.saveIconName = this.createRequest ? 'save' : 'done';
        this.uniqueColumn = this.uniqueIdentifier;
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
    }
    // Search
    /**
     * @param {?} filterValue
     * @return {?}
     */
    applyFilter(filterValue) {
        this.dataSource.filter = filterValue.trim().toLowerCase();
    }
    /**
     * @param {?} rowData
     * @param {?} i
     * @return {?}
     */
    openEdit(rowData, i) {
        this.k = i;
        this.highlight(rowData);
    }
    /**
     * @param {?} rowData
     * @return {?}
     */
    closeEdit(rowData) {
        this.k = -1;
        this.selectedRowIndex = -1;
    }
    /**
     * @param {?} date
     * @return {?}
     */
    formatDate(date) {
        /** @type {?} */
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        /** @type {?} */
        var day = date.getDate();
        /** @type {?} */
        var monthIndex = date.getMonth();
        /** @type {?} */
        var year = date.getFullYear();
        return year + '-' + [monthIndex + 1] + '-' + day;
    }
    /**
     * @param {?} rowData
     * @return {?}
     */
    doneEdit(rowData) {
        for (let prop in rowData) {
            if (rowData[prop] instanceof Date) {
                rowData[prop] = this.formatDate(rowData[prop]);
            }
        }
        rowData["operation"] = 'updated';
        this.action.emit(rowData);
    }
    /**
     * @param {?} rowData
     * @return {?}
     */
    openDialog(rowData) {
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
    }
    /**
     * @param {?} elementToBeDeleted
     * @return {?}
     */
    removeFromArray(elementToBeDeleted) {
        /** @type {?} */
        const index = this.data.indexOf(elementToBeDeleted);
        if (index !== -1) {
            this.data.splice(index, 1);
            this.dataSource.data = this.data;
        }
    }
    // Highlight row on edit click
    /**
     * @param {?} row
     * @return {?}
     */
    highlight(row) {
        this.selectedRowIndex = row.id;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.displayedColumns = this.columns;
        this.editableFields = this.editableColumns;
        this.crudOpertaionForm = this.fb.group({});
        if (this.sourceRequest) {
            this.getData();
        }
        else {
            this.data = val;
            this.dataSource.data = [...this.data];
            this.paginationOptions = this.pageSizeOptions; // page size options
            this.loaded = true;
            this.tableHeight = this.crudHelper.calculateTableHeight(this.dataSource.data);
        }
        this.fieldOptions = this.editableFields.map((/**
         * @param {?} obj
         * @return {?}
         */
        obj => (Object.assign({}, obj))));
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) { }
    /**
     * @param {?} e
     * @param {?} value
     * @return {?}
     */
    onChange(e, value) { }
    // UI toast notifications
    /**
     * @param {?} status
     * @param {?} message
     * @return {?}
     */
    UI_notifications(status, message) {
        this.closeEdit('UI_notifications');
    }
    /**
     * @param {?} formGroup
     * @return {?}
     */
    registerFormValueChange(formGroup) {
        if (!this.createRequest) {
            formGroup.valueChanges.subscribe((/**
             * @return {?}
             */
            () => {
                /** @type {?} */
                let objDataToEmit = {
                    action: EAction.FORMDIRTY,
                    columns: this.editableFields,
                    data: this.crudOpertaionForm.getRawValue(),
                    error: { isError: false, msg: "" },
                    form: this.crudOpertaionForm,
                    control: this.editableFields.get(0)
                };
                this.formControlUpdater.emit(objDataToEmit);
            }));
        }
    }
}
AssureCrudTableComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-crud-table',
                template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<div class=\"crud-scroll\" [style.max-height]=\"tableHeight\">\r\n<table mat-table [dataSource]=\"dataSource\"  class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n  <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n    <th tabindex=\"0\" mat-header-cell *matHeaderCellDef > \r\n      <p *ngIf=\"(column && column.toLowerCase() !=='action')\">{{resource[column]}}</p>\r\n      <div id=\"addRowDv\" class=\"example-flex-container display-flex-d float-right\" *ngIf=\"isAddRequired && last\">\r\n        <div class=\"example-button-container button-margin\">\r\n          <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n        <div class=\"example-button-container\">\r\n          <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n      </div>\r\n    </th>\r\n    <td  mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position cell-focus\">\r\n      <p tabindex=\"0\" *ngIf=\"(column && column.toLowerCase() !=='action' && element[column] && element[column].toLowerCase() != 'false' && element[column].toLowerCase() != 'true')\">\r\n        {{element[column]}} {{j}}\r\n      </p>\r\n      <button aria-label=\"true\" class=\"cellIcon\" *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'true'\">\r\n        <mat-icon class=\"green-icon\">check</mat-icon>\r\n      </button>\r\n      <button tabindex=\"0\" aria-label=\"false\" class=\"cellIcon\" *ngIf=\"column && column.toLowerCase() !=='action' && element[column].toLowerCase() == 'false'\">\r\n        <mat-icon class=\"red-icon\">close</mat-icon>\r\n      </button>\r\n      <div class=\"example-button-row float-right cell-position\">\r\n        <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n          <div class=\"example-button-container button-margin\" *ngIf=\"isEditRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"create\" [title]=\"globalResource.lookupTooltipEdit\" (onclick)=\"expandRow(j, element)\"></dxc-claims-button>\r\n          </div>\r\n          <div class=\"example-button-container\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"delete\" [title]=\"globalResource.deleteTitle\"\r\n              (onclick)=\"deleteRow(element)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n      </div>\r\n\r\n    </td>\r\n\r\n  </ng-container>\r\n\r\n  <ng-container matColumnDef=\"expandedDetail\" *ngIf=\"editableColumns.count() !== 0\">\r\n    <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\">\r\n      <div class=\"example-element-detail\" *ngIf=\"element == expandedElement\"\r\n        [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n        <form [formGroup]=\"crudOpertaionForm\" (ngSubmit)=\"rowsave(element)\" class=\"form-width form-height crud-scroll\">\r\n          <div class=\"group-button\">\r\n            <div>\r\n              <dxc-claims-button name=\"saveBtn\" iconname=\"{{saveIconName}}\" [title]=\"saveIconName == 'save' ? globalResource.save : globalResource.okayButtonText\" (onclick)=\"rowsave(element)\" class=\"save-icon-align\">\r\n              </dxc-claims-button>\r\n            </div>\r\n            <a role=\"button\" href=\"javascript:void(0);\"  [matTooltip]=\"globalResource.closes\" class=\"tpa-closeicon-border icon-dxc icon-dxc-border icon-primary float-left ml-4\" (click)=\"closeExpandRow(element)\">\r\n              <span class=\"closeIcon ng-star-inserted\">\r\n                <svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\" xmlns=\"http://www.w3.org/2000/svg\">\r\n                  <path d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"></path>\r\n                  <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n                </svg>\r\n              </span>\r\n            </a>\r\n          </div>\r\n          <div class=\"row col-md-12\">\r\n            <ng-container *ngFor=\"let editField of editableFields\">\r\n              <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\" formControlName=\"{{editField.name}}\"  [attr.aria-disabled]=\"editField.disabled\" multiline=\"{{editField.multiline}}\" size=\"fillParent\" [className]=\"crudOpertaionForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-textinput>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\" [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\" formControlName=\"{{editField.name}}\" [className]=\"crudOpertaionForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-dropdown>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\" [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\" disableRipple=\"true\" view=\"multi-year\" \r\n                      [iconSrc]=\"editField.iconSrc\" formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\" [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\" formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\" \r\n                      [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" \r\n                      [sourcerequest]=\"editField.codeRequest\" [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\" \r\n                      formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-textarea  id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"  \r\n                    [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                    autosizeMinRows=\"{{editField.autosizeMinRows}}\" textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                    </dxc-claims-textarea>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n              </ng-container>\r\n              <!-- <div class=\"col-md-4\">\r\n\t\t\t          <span *ngIf=\"this.requiredField.includes(editField)\" class=\"mandatory-Field\">*</span>\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"crudOpertaionForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"crudOpertaionForm.controls[editField]\"></show-errors>\r\n              </div> -->\r\n            </ng-container>\r\n          </div>\r\n\r\n\r\n        </form>\r\n      </div>\r\n    </td>\r\n  </ng-container>\r\n\r\n  <!--  Columns -->\r\n  <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n  <tr mat-header-row *matHeaderRowDef=\"displayedColumns;sticky:true\"></tr>\r\n  <tr mat-row *matRowDef=\"let element; columns: displayedColumns; when:isToShowRow\" class=\"container example-element-row\"\r\n    [class.example-expanded-row]=\"expandedElement === element\">\r\n  </tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n  <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n</table>\r\n</div>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->\r\n",
                providers: [CrudTableService, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => AssureCrudTableComponent)),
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
AssureCrudTableComponent.ctorParameters = () => [
    { type: FormBuilder },
    { type: MatDialog },
    { type: CrudTableService },
    { type: MessageService },
    { type: ConfirmationDialogService },
    { type: ConfigurationsetupService },
    { type: CrudGridHelper },
    { type: ElementRef },
    { type: Helper }
];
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
    AssureCrudTableComponent.prototype.crudOpertaionForm;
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
    AssureCrudTableComponent.prototype.resourceRequest;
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
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxzREFBc0QsQ0FBQztBQUNqRyxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQWEsV0FBVyxFQUFFLFdBQVcsRUFBRSxVQUFVLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDMUgsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBQzFFLE9BQU8sRUFBWSxXQUFXLEVBQStELE9BQU8sRUFBRSxPQUFPLEVBQXNFLE1BQU0sNENBQTRDLENBQUM7QUFDdE8sT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFVBQVUsRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDakksT0FBTyxFQUFFLFlBQVksRUFBRSxrQkFBa0IsRUFBRSxTQUFTLEVBQW1CLE9BQU8sRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQzFHLE9BQU8sRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxVQUFVLEVBQUUsT0FBTyxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDakYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sOENBQThDLENBQUM7QUFDaEYsT0FBTyxFQUFFLElBQUksRUFBRSxNQUFNLFdBQVcsQ0FBQztBQUNqQyxPQUFPLEVBQWlCLGNBQWMsRUFBRSxpQkFBaUIsRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3ZILE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0Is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Q0FBb0U7O0lBQ3BFLHdDQUFxRDs7SUFFckQscURBQW9DOztJQUNwQyxvREFBa0M7O0lBQ2xDLGtEQUFxRDs7SUFDckQsOENBQWdCOztJQUNoQixxREFBdUI7O0lBQ3ZCLHFDQUFVOztJQUNWLDJDQUFhOztJQUNiLGdEQUFzQjs7SUFDdEIsb0RBQThCOztJQUM5QixvREFBeUI7O0lBQ3pCLDJDQUFnQjs7SUFDaEIsNkNBQW1COztJQUNuQixtREFBdUI7O0lBQ3ZCLDBDQUFlOztJQUNmLDhDQUEwQzs7SUFDMUMsOENBQXlCOztJQUN6QixrREFBMEM7O0lBQzFDLGlEQUFzQjs7SUFDdEIsb0RBQThDOztJQUM5QyxtREFBNEM7O0lBQzVDLDhDQUFrQjs7SUFDbEIsa0RBQTBCOztJQUMxQiw4Q0FBeUI7O0lBQ3pCLHFEQUF3RTs7SUFDeEUsOENBQW1COztJQUNuQixpREFBc0M7O0lBQ3RDLGdEQUFtRDs7SUFDbkQsK0NBQW1COztJQUNuQixnREFBb0I7O0lBQ3BCLGdEQUFvQjs7SUFrQ3BCLDBDQUVDOztJQU9ELDJEQUVDOztJQWlHRCxvREFBK0I7O0lBRS9CLDBDQXdEQzs7SUFFRCw2Q0E4QkM7Ozs7O0lBRUQsMkRBS0M7O0lBSUQsMkNBNkZDOztJQU9ELGtEQW1CQzs7SUFFRCw2Q0FxREM7O0lBRUQsK0NBeUJDOztJQUVELDJDQUtDOztJQUVELDBDQUFzQjs7SUFrQnRCLCtDQUtDOztJQUVELDRDQUlDOzs7OztJQWhlVyxzQ0FBdUI7O0lBQUUsMENBQXdCOzs7OztJQUMzRCwwQ0FBZ0M7Ozs7O0lBQUUsa0RBQXNDOzs7OztJQUN4RSw2REFBNEQ7Ozs7O0lBQzVELDBDQUF5Qzs7Ozs7SUFBRSw4Q0FBa0M7Ozs7O0lBQzdFLHlDQUF3Qjs7Ozs7SUFBRSw4Q0FBMkIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlIH0gZnJvbSAnLi8uLi9jb25maXJtYXRpb24tZGlhbG9nL2NvbmZpcm1hdGlvbi1kaWFsb2cuc2VydmljZSc7XHJcbmltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBGb3JtR3JvdXAsIEZvcm1Db250cm9sLCBGb3JtQnVpbGRlciwgVmFsaWRhdG9ycywgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4vLi4vLi4vc2VydmljZXMvdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJUmVxdWVzdCwgRUZpZWxkc1R5cGUsIElEYXRlUHJvcGVydGllcywgSUZpZWxkc0Jhc2VQcm9wZXJ0aWVzLCBJRHJvcGRvd25Qcm9wZXJ0aWVzLCBFTWV0aG9kLCBFQWN0aW9uLCBJQ2hlY2tib3hQcm9wZXJ0aWVzLCBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0LCBJQ29kZUxvb2t1cFByb3BlcnRpZXMgfSBmcm9tICcuLy4uLy4uL21vZGVscy9zdGFydHVwL2NvbmZpZ3VyYXRpb24ubW9kZWwnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYsIGZvcndhcmRSZWYsIEFmdGVyVmlld0luaXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgTWF0UGFnaW5hdG9yLCBNYXRUYWJsZURhdGFTb3VyY2UsIE1hdERpYWxvZywgTUFUX0RJQUxPR19EQVRBLCBNYXRTb3J0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwnO1xyXG5pbXBvcnQgeyBhbmltYXRlLCBzdGF0ZSwgc3R5bGUsIHRyYW5zaXRpb24sIHRyaWdnZXIgfSBmcm9tICdAYW5ndWxhci9hbmltYXRpb25zJztcclxuaW1wb3J0IHsgQ3J1ZFRhYmxlU2VydmljZSB9IGZyb20gJy4uLy4uL3NlcnZpY2VzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTGlzdCB9IGZyb20gJ2ltbXV0YWJsZSc7XHJcbmltcG9ydCB7IGJhc2VDb2Rlc1BhdGgsIFNlcnZpY2VSZXF1ZXN0LCBiYXNlR3JpZFN0YXRlUGF0aCwgYmFzZVJlc291cmNlUGF0aCB9IGZyb20gJy4vLi4vLi4vc2VydmljZS1yZXNvdXJjZS5jb25zdGFudCc7XHJcbmltcG9ydCB7IEh0dHBQYXJhbXMgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IEVMb29rdXBUeXBlLCBNb2RlLCBHcmlkTW9kZSwgQ29kZSB9IGZyb20gJy4vLi4vLi4vbW9kZWxzL2xvb2t1cC9sb29rdXAnO1xyXG5pbXBvcnQgeyBDcnVkR3JpZEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9jcnVkLWdyaWQvY3J1ZC1ncmlkLWhlbHBlcic7XHJcbmltcG9ydCB7IEhlbHBlciB9IGZyb20gJy4vLi4vLi4vaGVscGVycy9kYXRlL2hlbHBlcic7XHJcblxyXG5jb25zdCBSZXNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVRcclxufTtcclxuXHJcbmNvbnN0IEdyaWRTdGF0ZVJlcXVlc3Q6IElSZXF1ZXN0ID0ge1xyXG4gIHVybDogJycsXHJcbiAgbWV0aG9kdHlwZTogRU1ldGhvZC5HRVQsXHJcbiAgcGFyYW1zOiBuZXcgSHR0cFBhcmFtcygpLnNldCgnZ3JpZElkJywgJ2NvZGVsb29rdXB0ZXh0MScpLnNldCgnc3RhcnQnLCAnMCcpXHJcbn07XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtY3J1ZC10YWJsZScsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2NydWQtdGFibGUuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2NydWQtdGFibGUuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFtDcnVkVGFibGVTZXJ2aWNlLCB7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IEFzc3VyZUNydWRUYWJsZUNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dLFxyXG4gIGFuaW1hdGlvbnM6IFtcclxuICAgIHRyaWdnZXIoJ2RldGFpbEV4cGFuZCcsIFtcclxuICAgICAgc3RhdGUoJ2NvbGxhcHNlZCcsIHN0eWxlKHsgaGVpZ2h0OiAnMHB4JywgbWluSGVpZ2h0OiAnMCcgfSkpLFxyXG4gICAgICBzdGF0ZSgnZXhwYW5kZWQnLCBzdHlsZSh7IGhlaWdodDogJyonIH0pKSxcclxuICAgICAgdHJhbnNpdGlvbignZXhwYW5kZWQgPD0+IGNvbGxhcHNlZCcsIGFuaW1hdGUoJzIyNW1zIGN1YmljLWJlemllcigwLjQsIDAuMCwgMC4yLCAxKScpKSxcclxuICAgIF0pLFxyXG4gIF0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBBc3N1cmVDcnVkVGFibGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBBZnRlclZpZXdJbml0IHtcclxuICBASW5wdXQoKSBkYXRhOiBhbnk7XHJcbiAgQElucHV0KCkgY29sdW1uczogYW55XHJcbiAgQElucHV0KCkgZWRpdGFibGVDb2x1bW5zOiBMaXN0PElGaWVsZHNCYXNlUHJvcGVydGllcz47XHJcbiAgQElucHV0KCkgZGF0ZUNvbHVtbnM6IGFueTtcclxuICBASW5wdXQoKSByZXF1aXJlZEZpZWxkOiBzdHJpbmdbXTtcclxuICBASW5wdXQoKSBhbGxvd3BhZ2luYXRpb24gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwYWdlU2l6ZU9wdGlvbnM6IFtzdHJpbmddO1xyXG4gIEBJbnB1dCgpIG5vdGlmaWNhdGlvbjogYW55O1xyXG4gIEBJbnB1dCgpIHNlYXJjaGFibGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgbWF4Q2hhcjogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHNvdXJjZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGRlbGV0ZVJlcXVlc3Q6IElSZXF1ZXN0O1xyXG4gIEBJbnB1dCgpIGVkaXRSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBjcmVhdGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBhbGxvd3NlcnZlclNpZGVSZXF1ZXN0ID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNBZGRSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzRWRpdFJlcXVpcmVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaXNEZWxldGVSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHVuaXF1ZUlkZW50aWZpZXIgPSAnJztcclxuICBASW5wdXQoKSByZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBASW5wdXQoKSBkYXRhTm9kZU5hbWU6IHN0cmluZztcclxuXHJcbiAgLy9DaGlsZCB0byBQYXJlbnRcclxuICBAT3V0cHV0KCkgYWN0aW9uID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIGN1c3RvbUNvbHVtblJlbmRlcmVyID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIGZvcm1Db250cm9sVXBkYXRlciA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBzdGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8Q29kZT4oKTtcclxuICBcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgc3RhdGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5kaXN0cmlidXRpb25WYWx1ZTtcclxuICB9XHJcbiAgc2V0IHN0YXRlKHZhbHVlKSB7XHJcbiAgICB0aGlzLmRpc3RyaWJ1dGlvblZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnN0YXRlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgQFZpZXdDaGlsZChNYXRQYWdpbmF0b3IsIHsgc3RhdGljOiBmYWxzZSB9KSBwYWdpbmF0b3I6IE1hdFBhZ2luYXRvcjtcclxuICBAVmlld0NoaWxkKE1hdFNvcnQsIHsgc3RhdGljOiBmYWxzZSB9KSBzb3J0OiBNYXRTb3J0O1xyXG4gIFxyXG4gIHB1YmxpYyBjcnVkT3BlcnRhaW9uRm9ybTogRm9ybUdyb3VwO1xyXG4gIGRpc3BsYXllZENvbHVtbnM6IHN0cmluZ1tdID0gbnVsbDtcclxuICBlZGl0YWJsZUZpZWxkczogTGlzdDxJRmllbGRzQmFzZVByb3BlcnRpZXM+ID0gTGlzdCgpO1xyXG4gIGRhdGVGaWVsZHMgPSBbXTtcclxuICBwYWdpbmF0aW9uT3B0aW9ucyA9IFtdO1xyXG4gIGs6IG51bWJlcjtcclxuICByb3dEYXRhOiBhbnk7XHJcbiAgaXNTZWFyY2hhYmxlOiBib29sZWFuO1xyXG4gIHNlbGVjdGVkUm93SW5kZXg6IG51bWJlciA9IC0xO1xyXG4gIG1heENoYXJzSW5Db2x1bW46IG51bWJlcjtcclxuICBtZXNzYWdlOiBzdHJpbmc7XHJcbiAgaXNFbmFibGVkOiBib29sZWFuO1xyXG4gIGV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgbG9hZGVkID0gZmFsc2U7XHJcbiAgZGF0YVNvdXJjZSA9IG5ldyBNYXRUYWJsZURhdGFTb3VyY2UobnVsbCk7XHJcbiAgZmllbGRzVHlwZSA9IEVGaWVsZHNUeXBlO1xyXG4gIGdsb2JhbFJlc291cmNlOiB7IFtrZXk6IHN0cmluZ106IHN0cmluZyB9O1xyXG4gIGlzVW5TYXZlZERhdGEgPSBmYWxzZTtcclxuICBncmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IEdyaWRTdGF0ZVJlcXVlc3Q7XHJcbiAgcmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IFJlc291cmNlUmVxdWVzdDtcclxuICBsb29rdXBNb2RlID0gTW9kZTtcclxuICBHcmlkTW9kZVZhbHVlcyA9IEdyaWRNb2RlO1xyXG4gIGxvb2t1cFR5cGUgPSBFTG9va3VwVHlwZTtcclxuICBkaXN0cmlidXRpb25WYWx1ZTogQ29kZSA9IHsgaWQ6IDAsIGRlc2M6ICcnLCBzaG9ydENvZGU6ICcnLCB0YWJsZTogJycgfTtcclxuICBpc0VkaXRGb3JtID0gZmFsc2U7XHJcbiAgb2JqRGF0YVRvRW1pdDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdDtcclxuICBmaWVsZE9wdGlvbnM6IExpc3Q8SUZpZWxkc0Jhc2VQcm9wZXJ0aWVzPiA9IExpc3QoKTtcclxuICB0YWJsZUhlaWdodDpzdHJpbmc7XHJcbiAgc2F2ZUljb25OYW1lOnN0cmluZztcclxuICB1bmlxdWVDb2x1bW46c3RyaW5nO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGZiOiBGb3JtQnVpbGRlciwgcHVibGljIGRpYWxvZzogTWF0RGlhbG9nLFxyXG4gICAgcHJpdmF0ZSBoZWxwZXI6IENydWRUYWJsZVNlcnZpY2UsIHByaXZhdGUgbWVzc2FnZVNlcnZpY2U6IE1lc3NhZ2VTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlOiBDb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsIHByaXZhdGUgY3J1ZEhlbHBlcjogQ3J1ZEdyaWRIZWxwZXIsIFxyXG4gICAgcHJpdmF0ZSBlbFJlZjpFbGVtZW50UmVmLCBwcml2YXRlIGRhdGVIZWxwZXIgOiBIZWxwZXIpIHtcclxuXHJcbiAgICBsZXQgdXJsID0gJyc7XHJcbiAgICBsZXQgc2VydmVyID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZUdyaWRTdGF0ZVBhdGgucmVwbGFjZSgne2dyaWRpZH0nLCAnY29kZWxvb2t1cHRleHRuZXcnKTtcclxuICAgIHRoaXMuZ3JpZFN0YXRlUmVxdWVzdC51cmwgPSB1cmw7XHJcblxyXG4gICAgdXJsID0gJyc7XHJcbiAgICBzZXJ2ZXIgPSB0aGlzLmNvbmZpZy5nZXRTZXJ2ZXIoU2VydmljZVJlcXVlc3QuUkVTT1VSQ0VTRVJWRVIsIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UpO1xyXG4gICAgdXJsID0gc2VydmVyICsgJy8nICsgYmFzZVJlc291cmNlUGF0aC5yZXBsYWNlKCd7cGFnZWlkfScsICc5MTEyJyk7XHJcbiAgICB0aGlzLnJlc291cmNlUmVxdWVzdC51cmwgPSB1cmw7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaXNTZWFyY2hhYmxlID0gdGhpcy5zZWFyY2hhYmxlOyAvLyBzZWFyY2hcclxuICAgIHRoaXMubWF4Q2hhcnNJbkNvbHVtbiA9IHRoaXMubWF4Q2hhcjsgLy8gbWF4aW11bSBjaGFyYXRjdGVycyBpbiBhIGNvbHVtblxyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbXTtcclxuICAgIHRoaXMuZ2xvYmFsUmVzb3VyY2UgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlO1xyXG4gICAgdGhpcy5zYXZlSWNvbk5hbWUgPSB0aGlzLmNyZWF0ZVJlcXVlc3QgPyAnc2F2ZScgOiAnZG9uZSc7XHJcbiAgICB0aGlzLnVuaXF1ZUNvbHVtbiA9IHRoaXMudW5pcXVlSWRlbnRpZmllcjtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5wYWdpbmF0b3IgPSB0aGlzLnBhZ2luYXRvcjtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5zb3J0ID0gdGhpcy5zb3J0O1xyXG4gIH1cclxuXHJcbiAgcmVsb2FkID0gKCkgPT4ge1xyXG4gICAgdGhpcy5iaW5kT3B0aW9ucygpO1xyXG4gIH1cclxuXHJcbiAgLy8gU2VhcmNoXHJcbiAgYXBwbHlGaWx0ZXIoZmlsdGVyVmFsdWU6IHN0cmluZykge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmZpbHRlciA9IGZpbHRlclZhbHVlLnRyaW0oKS50b0xvd2VyQ2FzZSgpO1xyXG4gIH1cclxuXHJcbiAgc2V0RGF0YVNvdXJjZUF0dHJpYnV0ZXMgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICB9XHJcblxyXG4gIG9wZW5FZGl0KHJvd0RhdGE6IGFueSwgaTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLmsgPSBpO1xyXG4gICAgdGhpcy5oaWdobGlnaHQocm93RGF0YSk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUVkaXQocm93RGF0YTogYW55KSB7XHJcbiAgICB0aGlzLmsgPSAtMTtcclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IC0xO1xyXG4gIH1cclxuXHJcbiAgZm9ybWF0RGF0ZShkYXRlKSB7XHJcbiAgICB2YXIgbW9udGhOYW1lcyA9IFtcIkphbnVhcnlcIiwgXCJGZWJydWFyeVwiLCBcIk1hcmNoXCIsIFwiQXByaWxcIiwgXCJNYXlcIiwgXCJKdW5lXCIsIFwiSnVseVwiLCBcIkF1Z3VzdFwiLCBcIlNlcHRlbWJlclwiLCBcIk9jdG9iZXJcIiwgXCJOb3ZlbWJlclwiLCBcIkRlY2VtYmVyXCJdO1xyXG4gICAgdmFyIGRheSA9IGRhdGUuZ2V0RGF0ZSgpO1xyXG4gICAgdmFyIG1vbnRoSW5kZXggPSBkYXRlLmdldE1vbnRoKCk7XHJcbiAgICB2YXIgeWVhciA9IGRhdGUuZ2V0RnVsbFllYXIoKTtcclxuICAgIHJldHVybiB5ZWFyICsgJy0nICsgW21vbnRoSW5kZXggKyAxXSArICctJyArIGRheTtcclxuICB9XHJcblxyXG4gIGRvbmVFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgZm9yIChsZXQgcHJvcCBpbiByb3dEYXRhKSB7XHJcbiAgICAgIGlmIChyb3dEYXRhW3Byb3BdIGluc3RhbmNlb2YgRGF0ZSkge1xyXG4gICAgICAgIHJvd0RhdGFbcHJvcF0gPSB0aGlzLmZvcm1hdERhdGUocm93RGF0YVtwcm9wXSlcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcm93RGF0YVtcIm9wZXJhdGlvblwiXSA9ICd1cGRhdGVkJztcclxuICAgIHRoaXMuYWN0aW9uLmVtaXQocm93RGF0YSk7XHJcbiAgfVxyXG5cclxuICBvcGVuRGlhbG9nKHJvd0RhdGE6IGFueSk6IHZvaWQge1xyXG5cclxuICAgIC8vIGNvbnN0IGRpYWxvZ1JlZiA9IHRoaXMuZGlhbG9nLm9wZW4oRGlhbG9nQ29tcG9uZW50LCB7XHJcbiAgICAvLyAgIHdpZHRoOiByb3dEYXRhID09PSAnYWRkJyA/ICczMDBweCcgOiAnMjUwcHgnLFxyXG4gICAgLy8gICBkYXRhOiByb3dEYXRhID09PSAnYWRkJyA/IHsgJ2NvbHVtbnMnOiB0aGlzLmNvbHVtbnMsICdkYXRlRmllbGRzJzogdGhpcy5kYXRlQ29sdW1ucyB9IDogcm93RGF0YVxyXG4gICAgLy8gfSk7XHJcblxyXG4gICAgLy8gZGlhbG9nUmVmLmFmdGVyQ2xvc2VkKCkuc3Vic2NyaWJlKHJlc3VsdCA9PiB7XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnZGVsZXRlZCcpIHsgLy9kb25lRGVsZXRlXHJcblxyXG4gICAgLy8gICAgIHRoaXMuYWN0aW9uLmVtaXQocmVzdWx0LmRhdGEpO1xyXG4gICAgLy8gICAgIHRoaXMucmVtb3ZlRnJvbUFycmF5KHJlc3VsdC5kYXRhKVxyXG5cclxuICAgIC8vICAgICBpZiAodGhpcy5ub3RpZmljYXRpb24gJiYgdGhpcy5ub3RpZmljYXRpb24ubGVuZ3RoID4gMClcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucyh0aGlzLm5vdGlmaWNhdGlvblswXSwgdGhpcy5ub3RpZmljYXRpb25bMV0pO1xyXG4gICAgLy8gICAgIGVsc2VcclxuICAgIC8vICAgICAgIHRoaXMuVUlfbm90aWZpY2F0aW9ucygnJywgJ0RlbGV0ZSBhY3Rpb24gY29tcGxldGVkIScpOy8vIGRlZmF1bHQgZGVsZXRlIG5vdGlmaWNhdGlvblxyXG4gICAgLy8gICB9XHJcblxyXG4gICAgLy8gICBpZiAocmVzdWx0LmRhdGEgJiYgcmVzdWx0LmRhdGEub3BlcmF0aW9uID09PSAnYWRkZWQnKSB7IC8vZG9uZUFkZFxyXG5cclxuICAgIC8vICAgICB0aGlzLmFjdGlvbi5lbWl0KHJlc3VsdC5kYXRhKTtcclxuXHJcbiAgICAvLyAgICAgaWYgKHRoaXMubm90aWZpY2F0aW9uICYmIHRoaXMubm90aWZpY2F0aW9uLmxlbmd0aCA+IDApXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnModGhpcy5ub3RpZmljYXRpb25bMF0sIHRoaXMubm90aWZpY2F0aW9uWzFdKTtcclxuICAgIC8vICAgICBlbHNlXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnMoJycsICdBZGQgYWN0aW9uIGNvbXBsZXRlZCEnKTsvLyBkZWZhdWx0IGFkZCBub3RpZmljYXRpb25cclxuICAgIC8vICAgfVxyXG4gICAgLy8gfSk7XHJcbiAgfVxyXG5cclxuICByZW1vdmVGcm9tQXJyYXkoZWxlbWVudFRvQmVEZWxldGVkOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IGluZGV4OiBudW1iZXIgPSB0aGlzLmRhdGEuaW5kZXhPZihlbGVtZW50VG9CZURlbGV0ZWQpO1xyXG4gICAgaWYgKGluZGV4ICE9PSAtMSkge1xyXG4gICAgICB0aGlzLmRhdGEuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSB0aGlzLmRhdGE7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAvLyBIaWdobGlnaHQgcm93IG9uIGVkaXQgY2xpY2tcclxuICBoaWdobGlnaHQocm93KSB7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSByb3cuaWQ7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc3BsYXllZENvbHVtbnMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICB0aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5lZGl0YWJsZUNvbHVtbnM7XHJcbiAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICBpZiAodGhpcy5zb3VyY2VSZXF1ZXN0KSB7XHJcbiAgICAgIHRoaXMuZ2V0RGF0YSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5kYXRhID0gdmFsO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi50aGlzLmRhdGFdO1xyXG4gICAgICB0aGlzLnBhZ2luYXRpb25PcHRpb25zID0gdGhpcy5wYWdlU2l6ZU9wdGlvbnM7IC8vIHBhZ2Ugc2l6ZSBvcHRpb25zXHJcbiAgICAgIHRoaXMubG9hZGVkID0gdHJ1ZTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLmZpZWxkT3B0aW9ucyA9IHRoaXMuZWRpdGFibGVGaWVsZHMubWFwKG9iaiA9PiAoey4uLm9ian0pKTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7IH1cclxuXHJcbiAgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHsgfVxyXG5cclxuICBhZGRSb3cgPSAoKSA9PiB7XHJcbiAgICBpZiAodGhpcy5pc0FkZFJlcXVpcmVkKSB7XHJcbiAgICAgIFxyXG4gICAgICB0aGlzLmlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICAgICAgaWYgKE9iamVjdC5rZXlzKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uY29udHJvbHMpLmxlbmd0aCkge1xyXG4gICAgICAgIHJldHVybjtcclxuICAgICAgfVxyXG5cclxuICAgICAgbGV0IGNydWRGb3JtTW9kZWwgPSB7fTtcclxuICAgICAgY3J1ZEZvcm1Nb2RlbFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gXCJcIjtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgJiYgY29sLnZpc2libGUgIT0gZmFsc2UpIHtcclxuICAgICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSA9PT0gdGhpcy51bmlxdWVJZGVudGlmaWVyLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFtjb2wudmFsdWVQcm9wZXJ0eV0gPSAwO1xyXG4gICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgwLFxyXG4gICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGNydWRGb3JtTW9kZWxbY29sLm5hbWVdID0gJyc7XHJcbiAgICAgICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5kcm9wZG93bikge1xyXG4gICAgICAgICAgICAgIGNydWRGb3JtTW9kZWxbKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS52aWV3VmFsdWVdID0gJyc7XHJcbiAgICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS5vcHRpb25zLmxlbmd0aCA8IDEgPyAnJyA6ICAoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLm9wdGlvbnNbMF0udmFsdWUsXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICAgIFxyXG4gICAgICAgICAgICAgIGlmKChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykuaXNBcHBseUNoYW5nZUV2ZW50KXtcclxuICAgICAgICAgICAgICAgIGNvbnN0IGNvbnRyb2wgPSBjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcztcclxuICAgICAgICAgICAgICAgIGNvbnN0IGZvcm1Db250cm9sVXBkYXRlciA9IHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5nZXQoY29sLm5hbWUpLnZhbHVlQ2hhbmdlcy5zdWJzY3JpYmUoKGRhdGEpID0+IHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgICAgICAgICAgICAgZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoe2FjdGlvbiA6IEVBY3Rpb24uQ0hBTkdFLCBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YSA6IGRhdGEsIGNvbnRyb2w6IGNvbnRyb2wsIGZvcm0gOiB0aGlzLmNydWRPcGVydGFpb25Gb3JtIH0pO1xyXG4gICAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgICAgfVxyXG5cclxuICAgICAgICAgICAgfWVsc2UgaWYoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuY2hlY2tib3gpe1xyXG4gICAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKChjb2wgYXMgSUNoZWNrYm94UHJvcGVydGllcykuY2hlY2tlZCxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgIH1lbHNlIGlmKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNvZGVMb29rdXApe1xyXG4gICAgICAgICAgICAgIGNydWRGb3JtTW9kZWxbY29sLm5hbWVdID0ge307XHJcbiAgICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woY3J1ZEZvcm1Nb2RlbFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgnJyxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLnJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0pO1xyXG4gICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgIGRhdGEudW5zaGlmdChjcnVkRm9ybU1vZGVsKTtcclxuXHJcbiAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gY3J1ZEZvcm1Nb2RlbDtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodCh0cnVlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICAgIH1cclxuICAgIHRoaXMuc2V0Rm9jdXMoKTtcclxuICB9XHJcbiAgXHJcbiAgZGVsZXRlUm93ID0gKHJvdykgPT4ge1xyXG4gICAgaWYodGhpcy5kZWxldGVSZXF1ZXN0KXtcclxuICAgICAgY29uc3Qgb3B0aW9ucyA9IHtcclxuICAgICAgICB0aXRsZTogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5kZWxldGVUaXRsZSxcclxuICAgICAgICBtZXNzYWdlOiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNvbmZpcm1EZWxldGVNc2csXHJcbiAgICAgICAgY2FuY2VsVGV4dDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jYW5jZWxCdXR0b25UZXh0LFxyXG4gICAgICAgIGNvbmZpcm1UZXh0OiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNvbmZpcm1UaXRsZVxyXG4gICAgICB9O1xyXG4gICAgICB0aGlzLmNvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UuY29uZmlybShvcHRpb25zKTtcclxuICAgICAgdGhpcy5jb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLmNvbmZpcm1lZCgpLnN1YnNjcmliZShjb25maXJtZWQgPT4ge1xyXG4gICAgICAgIGlmIChjb25maXJtZWQpIHtcclxuICAgICAgICAgIHRoaXMuaGVscGVyLmRlbGV0ZURhdGEodGhpcy5kZWxldGVSZXF1ZXN0LCB0aGlzLnVuaXF1ZUlkZW50aWZpZXIsIHJvdykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgICBpZihyZXNwb25zZSA9PSB0cnVlKXtcclxuICAgICAgICAgICAgICB0aGlzLnJlbW92ZVJvd0Zyb21EYXRhU291cmNlKHJvdyk7XHJcbiAgICAgICAgICAgICAgdGhpcy5kYXRhID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgICAgICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLlN1Y2Nlc3ModGhpcy5yZXNvdXJjZS5kZWxldGVTdWNjZXNzKTtcclxuICAgICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihyZXNwb25zZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgdGhpcy5yZW1vdmVSb3dGcm9tRGF0YVNvdXJjZShyb3cpO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgLy8gQWZ0ZXIgRGVsZXRlIEV2ZW50IEVtaXR0ZXJcclxuICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5ERUxFVEUsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBkYXRhIDogcm93fSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIHJlbW92ZVJvd0Zyb21EYXRhU291cmNlID0gKHJvdykgPT4ge1xyXG4gICAgY29uc3QgaW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZGF0YS5pbmRleE9mKHJvdyk7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YS5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgY29uc3QgZGF0YSA9IHRoaXMuZGF0YVNvdXJjZS5kYXRhO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZShlOkV2ZW50LCB2YWx1ZTphbnkpeyAgfVxyXG5cclxuICByb3dzYXZlID0gKHJvdykgPT4ge1xyXG4gICAgaWYgKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uaW52YWxpZCkge1xyXG4gICAgICBPYmplY3QudmFsdWVzKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uY29udHJvbHMpLmZvckVhY2goY29udHJvbCA9PiB7XHJcbiAgICAgICAgaWYoY29udHJvbC5lcnJvcnMgJiYgY29udHJvbC5lcnJvcnMucmVxdWlyZWQpXHJcbiAgICAgICAgICBjb250cm9sLm1hcmtBc1RvdWNoZWQoKTtcclxuICAgICAgfSk7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIC8vIEJlZm9yIFNhdmUgRXZlbnQgRW1pdHRlclxyXG4gICAgbGV0IG9iakRhdGFUb0VtaXQgOiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0ICA9IHtcclxuICAgICAgYWN0aW9uIDogRUFjdGlvbi5CRUZPUkVTQVZFLCBcclxuICAgICAgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVGaWVsZHMsIFxyXG4gICAgICBkYXRhIDogdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5nZXRSYXdWYWx1ZSgpLCBcclxuICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzpcIlwifSxcclxuICAgICAgZm9ybSA6dGhpcy5jcnVkT3BlcnRhaW9uRm9ybSxcclxuICAgICAgY29udHJvbDogdGhpcy5lZGl0YWJsZUZpZWxkcy5nZXQoMClcclxuICAgIH07IFxyXG5cclxuICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQob2JqRGF0YVRvRW1pdCk7XHJcbiAgICBpZighb2JqRGF0YVRvRW1pdC5lcnJvci5pc0Vycm9yKXtcclxuICAgICAgaWYoIXRoaXMuaXNFZGl0Rm9ybSl7XHJcbiAgICAgICAgY29uc3QgbWluVW5pcXVlSWRlbnRpZmllciA9IE1hdGgubWluLmFwcGx5KG51bGwsIHRoaXMuZGF0YVNvdXJjZS5kYXRhLm1hcCgoZGF0YSk9PiBkYXRhW3RoaXMudW5pcXVlSWRlbnRpZmllcl0pKTtcclxuICAgICAgICBpZihtaW5VbmlxdWVJZGVudGlmaWVyIDwgMCl7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gbWluVW5pcXVlSWRlbnRpZmllciAtIDE7XHJcbiAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gLTE7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPSB0aGlzLnVuaXF1ZUlkZW50aWZpZXIudG9Mb3dlckNhc2UoKSAmJiBjb2wudmlzaWJsZSAhPSBmYWxzZSkge1xyXG4gICAgICAgICAgbGV0IHJvdyA9IHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uZ2V0UmF3VmFsdWUoKTtcclxuICAgICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICAgIGxldCBkcm9wZG93bkZpZWxkUHJvcCA9IChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcyk7XHJcbiAgICAgICAgICAgIGxldCBmaWx0ZXJlZFJlY29yZCA9IChkcm9wZG93bkZpZWxkUHJvcC5vcHRpb25zIGFzIEFycmF5PHsgbGFiZWw6ICcnLCB2YWx1ZTogJycsIGljb25TcmM6ICcnIH0+KS5maWx0ZXIob3B0aW9uID0+IHsgcmV0dXJuIG9wdGlvbi52YWx1ZSA9PSByb3dbZHJvcGRvd25GaWVsZFByb3AubmFtZV0gfSk7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2Ryb3Bkb3duRmllbGRQcm9wLnZpZXdWYWx1ZV0gPSBmaWx0ZXJlZFJlY29yZC5sZW5ndGggPiAwID8gZmlsdGVyZWRSZWNvcmRbMF0ubGFiZWwgOiAnJztcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbZHJvcGRvd25GaWVsZFByb3AudmFsdWVQcm9wZXJ0eV0gPSByb3dbZHJvcGRvd25GaWVsZFByb3AudmFsdWVQcm9wZXJ0eV07XHJcbiAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmNvZGVMb29rdXApe1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdID0gcm93W2NvbC5uYW1lXS5zaG9ydENvZGUgKyBcIiBcIiArIHJvd1tjb2wubmFtZV0uZGVzYztcclxuICAgICAgICAgIH1lbHNlIGlmKGNvbC5maWVsZFR5cGUgPT0gRUZpZWxkc1R5cGUuZHhjRGF0ZSl7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHRoaXMuZGF0ZUhlbHBlci5jb252ZXJ0RGF0ZVRvQ29udHJvbEZvcm1hdChyb3dbY29sLm5hbWVdLCAoY29sIGFzIElEYXRlUHJvcGVydGllcykuZm9ybWF0KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIFxyXG4gICAgICB0aGlzLmN1c3RvbUNvbHVtblJlbmRlcmVyLmVtaXQodGhpcy5leHBhbmRlZEVsZW1lbnQpO1xyXG4gICAgICBsZXQgc2VydmVyUmVxdWVzdDogSVJlcXVlc3QgPSB1bmRlZmluZWQ7XHJcbiAgICAgIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YTtcclxuICAgICAgaWYgKHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA+IC0xKSB7XHJcbiAgICAgICAgc2VydmVyUmVxdWVzdCA9IHRoaXMuZWRpdFJlcXVlc3Q7XHJcbiAgICAgICAgZGF0YVt0aGlzLnNlbGVjdGVkUm93SW5kZXhdID0gdGhpcy5leHBhbmRlZEVsZW1lbnQ7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgc2VydmVyUmVxdWVzdCA9IHRoaXMuY3JlYXRlUmVxdWVzdDtcclxuICAgICAgfVxyXG5cclxuICAgICAgaWYgKHNlcnZlclJlcXVlc3QgIT0gbnVsbCAmJiB0aGlzLmV4cGFuZGVkRWxlbWVudCkge1xyXG4gICAgICAgIGxldCBzZWxlY3RlZFJvd0luZGV4ID0gdGhpcy5zZWxlY3RlZFJvd0luZGV4OyBcclxuICAgICAgICB0aGlzLmhlbHBlci5zYXZlRGF0YShzZXJ2ZXJSZXF1ZXN0LCB0aGlzLmV4cGFuZGVkRWxlbWVudCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgaWYgKHJlc3BvbnNlID09IHRydWUpIHtcclxuICAgICAgICAgICAgaWYgKHNlbGVjdGVkUm93SW5kZXggPiAtMSlcclxuICAgICAgICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IGRhdGE7XHJcbiAgICAgICAgICAgIGVsc2UgdGhpcy5nZXREYXRhKCk7XHJcblxyXG4gICAgICAgICAgICBzZWxlY3RlZFJvd0luZGV4ID0gLTE7XHJcbiAgICAgICAgICAgIC8vIEFmdGVyIHNhdmUgRXZlbnQgRW1pdHRlclxyXG4gICAgICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHthY3Rpb24gOiBFQWN0aW9uLkFERCwgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVGaWVsZHMsIGRhdGEgOiB0aGlzLmV4cGFuZGVkRWxlbWVudH0pO1xyXG4gICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLlN1Y2Nlc3ModGhpcy5yZXNvdXJjZS5zYXZlU3VjY2Vzcyk7XHJcbiAgICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihyZXNwb25zZSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBkYXRhO1xyXG4gICAgICAgIC8vIEFmdGVyIHNhdmUgRXZlbnQgRW1pdHRlclxyXG4gICAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQoe2FjdGlvbiA6IEVBY3Rpb24uQURELCBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUZpZWxkcywgZGF0YSA6IHRoaXMuZXhwYW5kZWRFbGVtZW50fSk7XHJcbiAgICAgICAgLy8gRm9yIHNhdmUgYW5kIGNvbnRpbnVlIGZ1dHVyZSBpbXBsZW1lbnRhdGlvblxyXG4gICAgICAgIC8vdGhpcy5hZGRSb3coKTtcclxuICAgICAgfVxyXG4gICAgICAvLyBmb3IgU2F2ZVxyXG4gICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudCA9IG51bGw7XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlcihkYXRhKTtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgfWVsc2V7XHJcbiAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3Iob2JqRGF0YVRvRW1pdC5lcnJvci5tc2cpO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICB9XHJcblxyXG4gIC8vIFVJIHRvYXN0IG5vdGlmaWNhdGlvbnNcclxuICBVSV9ub3RpZmljYXRpb25zKHN0YXR1czogc3RyaW5nLCBtZXNzYWdlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuY2xvc2VFZGl0KCdVSV9ub3RpZmljYXRpb25zJyk7XHJcbiAgfVxyXG5cclxuICBjbG9zZUV4cGFuZFJvdyA9IChyb3cpID0+IHtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICghdGhpcy5pc0VkaXRGb3JtKSB7XHJcbiAgICAgIGxldCBkYXRhRGVmID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgY29uc3Qgcm93SWQgPSByb3dbdGhpcy51bmlxdWVJZGVudGlmaWVyXTtcclxuICAgICAgbGV0IGluZGV4ID0gLTE7XHJcbiAgICAgIGZvciAobGV0IGkgPSAwOyBpIDwgZGF0YURlZi5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGlmIChkYXRhRGVmW2ldW3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPT09IHJvd0lkKSB7XHJcbiAgICAgICAgICBpbmRleCA9IGk7XHJcbiAgICAgICAgICBicmVhaztcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgZGF0YURlZi5zcGxpY2UoaW5kZXgsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhRGVmXTtcclxuICAgIH1lbHNle1xyXG4gICAgICB0aGlzLmlzRWRpdEZvcm0gPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodChmYWxzZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcbiAgfVxyXG5cclxuICBleHBhbmRSb3cgPSAoaW5kZXgsIHJvdykgPT4ge1xyXG4gICAgaWYgKE9iamVjdC5rZXlzKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uY29udHJvbHMpLmxlbmd0aCkge1xyXG4gICAgICBsZXQgZGF0YURlZiA9IFsuLi50aGlzLmRhdGFTb3VyY2UuZGF0YV07XHJcbiAgICAgIGRhdGFEZWYuc3BsaWNlKDAsIDEpO1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IFsuLi5kYXRhRGVmXTtcclxuICAgIH1cclxuICAgIHRoaXMuaXNFZGl0Rm9ybSA9IHRydWU7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSB0aGlzLmRhdGFTb3VyY2UuZmlsdGVyZWREYXRhLmluZGV4T2Yocm93KTtcclxuICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gdGhpcy5leHBhbmRlZEVsZW1lbnQgPT09IHJvdyA/IG51bGwgOiByb3c7XHJcbiAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICBpZiAoISh0aGlzLmV4cGFuZGVkRWxlbWVudCA9PT0gbnVsbCkpIHtcclxuICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKHRoaXMudW5pcXVlSWRlbnRpZmllciwgbmV3IEZvcm1Db250cm9sKHJvd1t0aGlzLnVuaXF1ZUlkZW50aWZpZXJdKSk7XHJcblxyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgICYmIGNvbC52aXNpYmxlICE9IGZhbHNlKSB7XHJcbiAgICAgICAgICBpZiAoY29sICYmIGNvbC5uYW1lLnRvTG93ZXJDYXNlKCkgPT09IHRoaXMudW5pcXVlSWRlbnRpZmllci50b0xvd2VyQ2FzZSgpKSB7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC52YWx1ZVByb3BlcnR5XSA9IDA7XHJcbiAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICBpZihjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5jb2RlTG9va3VwICYmICEodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdIGluc3RhbmNlb2YgT2JqZWN0KSl7XHJcbiAgICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0geyBpZDogcGFyc2VJbnQodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdKSwgc2hvcnRDb2RlOiBcIlwiLCBkZXNjOiB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdLCBjb2RlVGFibGU6IFwiXCIsIHJlbGF0ZWRTaG9ydENvZGU6IFwiXCIgfSA7XHJcbiAgICAgICAgICAgIH1lbHNlXHJcbiAgICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdID0gdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdO1xyXG5cclxuICAgICAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS52aWV3VmFsdWVdID0gdGhpcy5leHBhbmRlZEVsZW1lbnRbKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS52aWV3VmFsdWVdO1xyXG4gICAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgICBpZihjb2wuZmllbGRUeXBlID09IHRoaXMuZmllbGRzVHlwZS5keGNEYXRlKXtcclxuICAgICAgICAgICAgICBsZXQgZGF0ZSA9IHRoaXMuZGF0ZUhlbHBlci5jb252ZXJ0RGF0ZVRvVXNlckZvcm1hdChuZXcgRGF0ZSh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0pKTtcclxuICAgICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbChkYXRlLChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2wodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdLFxyXG4gICAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVGb3JtSGVpZ2h0KHRydWUsIHRoaXMudGFibGVIZWlnaHQpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5yZWdpc3RlckZvcm1WYWx1ZUNoYW5nZSh0aGlzLmNydWRPcGVydGFpb25Gb3JtKTtcclxuICAgIC8vIEVkaXQgRXZlbnQgZGlzcGF0Y2hlclxyXG4gICAgbGV0IG9iakRhdGFUb0VtaXQgOiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0ICA9IHtcclxuICAgICAgYWN0aW9uIDogRUFjdGlvbi5FRElULCBcclxuICAgICAgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVGaWVsZHMsIFxyXG4gICAgICBkYXRhIDogdGhpcy5leHBhbmRlZEVsZW1lbnQsIFxyXG4gICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOlwiXCJ9LFxyXG4gICAgICBmb3JtIDp0aGlzLmNydWRPcGVydGFpb25Gb3JtLFxyXG4gICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlRmllbGRzLmdldCgwKVxyXG4gICAgfTsgXHJcbiAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KG9iakRhdGFUb0VtaXQpO1xyXG4gICAgdGhpcy5zZXRGb2N1cygpO1xyXG4gIH1cclxuXHJcbiAgYmluZE9wdGlvbnMgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmRpc3BsYXllZENvbHVtbnMgPSB0aGlzLmNvbHVtbnM7XHJcbiAgICAvL3RoaXMuZWRpdGFibGVGaWVsZHMgPSB0aGlzLmVkaXRhYmxlQ29sdW1ucztcclxuICAgIFxyXG4gICAgdGhpcy5lZGl0YWJsZUZpZWxkcyA9IHRoaXMuZmllbGRPcHRpb25zLm1hcChvYmogPT4gKHsuLi5vYmp9KSk7XHJcbiAgICB0aGlzLmVkaXRhYmxlQ29sdW1ucyA9IHRoaXMuZmllbGRPcHRpb25zLm1hcChvYmogPT4gKHsuLi5vYmp9KSk7XHJcbiAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcblxyXG4gICAgaWYgKHRoaXMuc291cmNlUmVxdWVzdCkge1xyXG4gICAgICB0aGlzLmdldERhdGEoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLnRoaXMuZGF0YV07XHJcbiAgICAgIHRoaXMucGFnaW5hdGlvbk9wdGlvbnMgPSB0aGlzLnBhZ2VTaXplT3B0aW9uczsgLy8gcGFnZSBzaXplIG9wdGlvbnNcclxuICAgICAgdGhpcy5kYXRhU291cmNlLnBhZ2luYXRvciA9IHRoaXMucGFnaW5hdG9yOyAvLyBwYWdpbmF0aW9uXHJcbiAgICAgIHRoaXMubG9hZGVkID0gdHJ1ZTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKHRoaXMuZGlzcGxheWVkQ29sdW1ucy5sZW5ndGggPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICAgIGlmICh0aGlzLmVkaXRhYmxlRmllbGRzLmNvdW50KCkgPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmhlbHBlci5nZXREYXRhKHRoaXMuc291cmNlUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLmRhdGFOb2RlTmFtZV07XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZGF0YSkgPT4geyB9XHJcblxyXG4gIHJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKGZvcm1Hcm91cDogRm9ybUdyb3VwKXtcclxuICAgIGlmKCF0aGlzLmNyZWF0ZVJlcXVlc3Qpe1xyXG4gICAgICBmb3JtR3JvdXAudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoKSA9PiB7XHJcbiAgICAgICAgbGV0IG9iakRhdGFUb0VtaXQgOiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0ICA9IHtcclxuICAgICAgICAgIGFjdGlvbiA6IEVBY3Rpb24uRk9STURJUlRZLCBcclxuICAgICAgICAgIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlRmllbGRzLCBcclxuICAgICAgICAgIGRhdGEgOiB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmdldFJhd1ZhbHVlKCksIFxyXG4gICAgICAgICAgZXJyb3I6IHsgaXNFcnJvcjogZmFsc2UsIG1zZzpcIlwifSxcclxuICAgICAgICAgIGZvcm0gOnRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0sXHJcbiAgICAgICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlRmllbGRzLmdldCgwKVxyXG4gICAgICAgIH07IFxyXG4gICAgICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQob2JqRGF0YVRvRW1pdCk7XHJcbiAgICAgIH0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgaXNUb1Nob3dSb3cgPSAoaW5kZXg6IG51bWJlciwgcm93OiBhbnkpID0+IHtcclxuICAgIGlmKCEocm93W3RoaXMudW5pcXVlQ29sdW1uXSkpe1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gdHJ1ZTtcclxuICB9XHJcblxyXG4gIHNldEZvY3VzID0gKCkgPT4ge1xyXG4gICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgIHRoaXMuZWxSZWYubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKCcjc2F2ZUJ0bicpLmZvY3VzKCk7XHJcbiAgICB9LCAwKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==