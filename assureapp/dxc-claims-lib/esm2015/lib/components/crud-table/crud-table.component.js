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
                                        formControlUpdater.emit({ action: EAction.CHANGE, columns: this.editableColumns, data: data, control: control, form: this.crudOpertaionForm });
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
                this.formControlUpdater.emit({ action: EAction.DELETE, columns: this.editableColumns, data: row });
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
                columns: this.editableColumns,
                data: this.crudOpertaionForm.getRawValue(),
                error: { isError: false, msg: "" },
                form: this.crudOpertaionForm,
                control: this.editableColumns.get(0)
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
                            this.formControlUpdater.emit({ action: EAction.ADD, columns: this.editableColumns, data: this.expandedElement });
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
                    this.formControlUpdater.emit({ action: EAction.ADD, columns: this.editableColumns, data: this.expandedElement });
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
                columns: this.editableColumns,
                data: this.expandedElement,
                error: { isError: false, msg: "" },
                form: this.crudOpertaionForm,
                control: this.editableColumns.get(0)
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
            this.editableFields = this.fieldOptions;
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
        this.fieldOptions = this.editableColumns.map((/**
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
                    columns: this.editableColumns,
                    data: this.crudOpertaionForm.getRawValue(),
                    error: { isError: false, msg: "" },
                    form: this.crudOpertaionForm,
                    control: this.editableColumns.get(0)
                };
                this.formControlUpdater.emit(objDataToEmit);
            }));
        }
    }
}
AssureCrudTableComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-crud-table',
                template: "<mat-form-field *ngIf=\"isSearchable\" class=\"col-md-12\">\r\n  <input matInput #search (keyup)=\"applyFilter($event.target.value)\" placeholder=\"Search here....\">\r\n</mat-form-field>\r\n\r\n<!--  Add row -->\r\n\r\n<!-- Table -->\r\n<div class=\"crud-scroll\" [style.max-height]=\"tableHeight\">\r\n<table mat-table [dataSource]=\"dataSource\"  class=\"mat-elevation-z8\" multiTemplateDataRows>\r\n  <ng-container matColumnDef=\"{{column}}\" *ngFor=\"let column of columns;  let i = index; let last = last;\">\r\n    <th tabindex=\"0\" mat-header-cell *matHeaderCellDef > \r\n      <p *ngIf=\"(column && column.toLowerCase() !=='action')\">{{resource[column]}}</p>\r\n      <div id=\"addRowDv\" class=\"example-flex-container display-flex-d float-right\" *ngIf=\"isAddRequired && last\">\r\n        <div class=\"example-button-container button-margin\">\r\n          <dxc-claims-button iconname=\"add\" [title]=\"globalResource.add\" (onclick)=\"addRow()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n        <div class=\"example-button-container\">\r\n          <dxc-claims-button iconname=\"restore\" [title]=\"globalResource.tltrefresh\" (onclick)=\"reload()\">\r\n          </dxc-claims-button>\r\n        </div>\r\n      </div>\r\n    </th>\r\n    <td  mat-cell *matCellDef=\"let element; let j = index\" class=\"cell-position cell-focus\">\r\n      <p tabindex=\"0\" *ngIf=\"(column && column.toLowerCase() !=='action')\">{{element[column]}} {{j}}</p>\r\n      <div class=\"example-button-row float-right cell-position\">\r\n        <div class=\"example-flex-container display-flex-d\" *ngIf=\"last\">\r\n          <div class=\"example-button-container button-margin\" *ngIf=\"isEditRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"create\" [title]=\"globalResource.lookupTooltipEdit\" (onclick)=\"expandRow(j, element)\"></dxc-claims-button>\r\n          </div>\r\n          <div class=\"example-button-container\" *ngIf=\"isDeleteRequired && element[uniqueIdentifier] != '' && !isEditForm\">\r\n            <dxc-claims-button iconname=\"delete\" [title]=\"globalResource.deleteTitle\"\r\n              (onclick)=\"deleteRow(element)\"></dxc-claims-button>\r\n          </div>\r\n        </div>\r\n      </div>\r\n\r\n    </td>\r\n\r\n  </ng-container>\r\n\r\n  <ng-container matColumnDef=\"expandedDetail\" *ngIf=\"editableColumns.count() !== 0\">\r\n    <td mat-cell *matCellDef=\"let element\" [attr.colspan]=\"displayedColumns.length\">\r\n      <div class=\"example-element-detail\" *ngIf=\"element == expandedElement\"\r\n        [@detailExpand]=\"element == expandedElement ? 'expanded' : 'collapsed'\">\r\n        <form [formGroup]=\"crudOpertaionForm\" (ngSubmit)=\"rowsave(element)\" class=\"form-width form-height crud-scroll\">\r\n          <div class=\"group-button\">\r\n            <div>\r\n              <dxc-claims-button name=\"saveBtn\" iconname=\"{{saveIconName}}\" [title]=\"saveIconName == 'save' ? globalResource.save : globalResource.okayButtonText\" (onclick)=\"rowsave(element)\" class=\"save-icon-align\">\r\n              </dxc-claims-button>\r\n            </div>\r\n            <a role=\"button\" href=\"javascript:void(0);\"  [matTooltip]=\"globalResource.close\" class=\"tpa-closeicon-border icon-dxc icon-dxc-border icon-primary float-left ml-4\" (click)=\"closeExpandRow(element)\">\r\n              <span class=\"closeIcon ng-star-inserted\">\r\n                <svg height=\"24\" viewBox=\"0 0 24 24\" width=\"24\" xmlns=\"http://www.w3.org/2000/svg\">\r\n                  <path d=\"M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z\"></path>\r\n                  <path d=\"M0 0h24v24H0z\" fill=\"none\"></path>\r\n                </svg>\r\n              </span>\r\n            </a>\r\n          </div>\r\n          <div class=\"row col-md-12\">\r\n            <ng-container *ngFor=\"let editField of editableFields\">\r\n              <ng-container [ngSwitch]=\"editField.fieldType\" *ngIf=\"editField.visible == true\">\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textInput\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-textinput id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\" formControlName=\"{{editField.name}}\"  [attr.aria-disabled]=\"editField.disabled\" multiline=\"{{editField.multiline}}\" size=\"fillParent\" [className]=\"crudOpertaionForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-textinput>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dropdown\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-dropdown arialabelledby=\"cl_{{editField.name}}\" sizes=\"fitContent\" margin=\"small\" [attr.aria-disabled]=\"editField.disabled\" [options]=\"editField.options\" formControlName=\"{{editField.name}}\" [className]=\"crudOpertaionForm.get(editField.name).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                    </dxc-claims-dropdown>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.dxcDate\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-datepicker arialabelledby=\"cl_{{editField.name}}\" [label]=\"resource[editField.label]\" [format]=\"editField.format\" id=\"{{editField.name}}\" [required]=\"editField.required\" disableRipple=\"true\" view=\"multi-year\" \r\n                      [iconSrc]=\"editField.iconSrc\" formControlName=\"{{editField.name}}\"></dxc-claims-datepicker>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.checkbox\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-checkbox id=\"{{editField.name}}\" arialabelledby=\"cl_{{editField.name}}\" [disabled]=\"editField.disabled\" [checked]=\"editField.checked\" labelPosition=\"after\" formControlName=\"{{editField.name}}\"></dxc-claims-checkbox>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.codeLookup\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-code-lookup [mode]=\"lookupMode.GRID\" [removeiconarialabel]=\"resource[editField.label]\" \r\n                      [label]=\"resource[editField.label]\" [gridmode]=\"GridModeValues.MODAl\" [lookuptype]=\"lookupType.SINGLE\" \r\n                      [sourcerequest]=\"editField.codeRequest\" [resourcerequest]=\"resourceRequest\" [gridstaterequest]=\"gridStateRequest\" \r\n                      formControlName=\"{{editField.name}}\"></dxc-claims-code-lookup>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n                <div class=\"col-md-3 mb-4\" *ngSwitchCase=\"fieldsType.textArea\">\r\n                  <dxc-claims-label [required]=\"editField.required\" [text]=\"resource[editField.label]\" [id]=\"editField.name\"></dxc-claims-label>\r\n                  <div>\r\n                    <dxc-claims-textarea  id=\"{{editField.id}}\" formControlName=\"{{editField.name}}\"  \r\n                    [attr.aria-disabled]=\"editField.disabled\" autosizeMaxRows=\"{{editField.autosizeMaxRows}}\"\r\n                    autosizeMinRows=\"{{editField.autosizeMinRows}}\" textareaAutosize=\"{{editField.textareaAutosize}}\">\r\n                    </dxc-claims-textarea>\r\n                    <show-errors [control]=\"crudOpertaionForm.controls[editField.name]\"></show-errors>\r\n                  </div>\r\n                </div>\r\n              </ng-container>\r\n              <!-- <div class=\"col-md-4\">\r\n\t\t\t          <span *ngIf=\"this.requiredField.includes(editField)\" class=\"mandatory-Field\">*</span>\r\n                <dxc-claims-label [text]=\"resource[editField]\"></dxc-claims-label>\r\n                <dxc-claims-textinput formControlName=\"{{editField}}\" aria-disabled=\"true\" size=\"fillParent\"\r\n                  [className]=\"crudOpertaionForm.get(editField).errors?.required ? 'classinavlid' : 'classvalid'\">\r\n                </dxc-claims-textinput>\r\n                <show-errors [control]=\"crudOpertaionForm.controls[editField]\"></show-errors>\r\n              </div> -->\r\n            </ng-container>\r\n          </div>\r\n\r\n\r\n        </form>\r\n      </div>\r\n    </td>\r\n  </ng-container>\r\n\r\n  <!--  Columns -->\r\n  <!-- <ng-container *ngFor=\"let column of columns; let i = index\" matColumnDef=\"{{column}}\">\r\n\r\n    <td mat-cell *matCellDef=\"let data; let j = index\" (click)=\"openEdit(data, j)\">\r\n\r\n      <p *ngIf=\"j!==k\">{{data[column]}}</p>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Delete row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openDialog(data)\">delete</mat-icon>\r\n      <mat-icon id='edit{{j}}' *ngIf=\"(column && column.toLowerCase()==='actions' && j!==k )\" matTooltip=\"Edit row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"openEdit(data, j)\">editors</mat-icon>\r\n\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Update row\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"doneEdit(data)\">done</mat-icon>\r\n      <mat-icon *ngIf=\"(column && column.toLowerCase()==='actions' && j===k )\" matTooltip=\"Cancel\"\r\n        class=\"material-icons\" color=\"primary\" (click)=\"closeEdit(data)\">clear</mat-icon>\r\n    </td>\r\n\r\n  </ng-container> -->\r\n\r\n\r\n  <tr mat-header-row *matHeaderRowDef=\"displayedColumns;sticky:true\"></tr>\r\n  <tr mat-row *matRowDef=\"let element; columns: displayedColumns; when:isToShowRow\" class=\"container example-element-row\"\r\n    [class.example-expanded-row]=\"expandedElement === element\">\r\n  </tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: ['expandedDetail']\" class=\"example-detail-row\"></tr>\r\n\r\n  <!-- <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>\r\n  <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\" [ngClass]=\"{'highlight': selectedRowIndex == row.id}\">\r\n\r\n  </tr> -->\r\n\r\n</table>\r\n</div>\r\n<mat-paginator [pageSizeOptions]=\"paginationOptions\" showFirstLastButtons *ngIf=\"allowpagination && loaded\">\r\n</mat-paginator>\r\n<!-- <mat-paginator [pageSizeOptions]=\"[5, 10, 25, 100]\"></mat-paginator> -->\r\n",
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
                styles: ["table{height:50%;width:100%}.material-icons{cursor:pointer}.highlight{background:#f5f5f5}tr.example-detail-row{height:0}tr.example-element-row:not(.example-expanded-row):hover{background:#f5f5f5}tr.example-element-row:not(.example-expanded-row):active{background:#efefef}.example-element-row td{border-bottom-width:0}.example-element-detail{overflow:hidden;display:-webkit-box;display:flex}.example-element-diagram{min-width:80px;border:2px solid #000;padding:8px;font-weight:lighter;margin:8px 0;height:104px}.example-element-symbol{font-weight:700;font-size:40px;line-height:normal}.example-element-description{padding:16px}.example-element-description-attribution{opacity:.5}button{margin:2px}.container{position:relative;width:300px}td{position:relative!important}.container>img{border:1px solid red}.container>td>div{display:block;visibility:hidden;top:0;position:absolute;text-align:center;background:#ffffff26}.cell-focus:focus>div,.container:focus-within>td>div,.container:hover>td>div{visibility:visible}.table-icons{margin-top:-8%}.row-create{float:right;right:1%;position:absolute}.expand-row-class{display:-webkit-box;display:flex;position:absolute;right:4%;float:right}.display-flex-d{display:-webkit-box;display:flex}.button-margin{margin-right:20%}.cell-position{position:relative!important}.form-width{width:100%}.form-height{max-height:290px}.group-button{display:-webkit-inline-box;display:inline-flex;float:right;width:10%}.close-icon{position:absolute;right:0;top:0}.mandatory-Field{color:red;float:left}.save-icon-align{margin-right:-1px}.crud-scroll{overflow:auto;box-shadow:0 5px 5px -3px rgba(0,0,0,.2),0 8px 10px 1px rgba(0,0,0,.14),0 3px 14px 2px rgba(0,0,0,.12)}::-webkit-scrollbar{width:5px;height:5px}.crud-scroll .mat-cell:focus,.crud-scroll .mat-header-cell:focus,.crud-scroll .mat-row:focus{outline:solid 2px;outline-color:#499fea!important}td.mat-cell:last-of-type,td.mat-footer-cell:last-of-type,th.mat-header-cell:last-of-type{padding-right:2%}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC10YWJsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2NydWQtdGFibGUvY3J1ZC10YWJsZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxzREFBc0QsQ0FBQztBQUNqRyxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSxxREFBcUQsQ0FBQztBQUNoRyxPQUFPLEVBQWEsV0FBVyxFQUFFLFdBQVcsRUFBRSxVQUFVLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDMUgsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBQzFFLE9BQU8sRUFBWSxXQUFXLEVBQStELE9BQU8sRUFBRSxPQUFPLEVBQXNFLE1BQU0sNENBQTRDLENBQUM7QUFDdE8sT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxTQUFTLEVBQUUsVUFBVSxFQUFFLFVBQVUsRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDakksT0FBTyxFQUFFLFlBQVksRUFBRSxrQkFBa0IsRUFBRSxTQUFTLEVBQW1CLE9BQU8sRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQzFHLE9BQU8sRUFBRSxPQUFPLEVBQUUsS0FBSyxFQUFFLEtBQUssRUFBRSxVQUFVLEVBQUUsT0FBTyxFQUFFLE1BQU0scUJBQXFCLENBQUM7QUFDakYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sOENBQThDLENBQUM7QUFDaEYsT0FBTyxFQUFFLElBQUksRUFBRSxNQUFNLFdBQVcsQ0FBQztBQUNqQyxPQUFPLEVBQWlCLGNBQWMsRUFBRSxpQkFBaUIsRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLG1DQUFtQyxDQUFDO0FBQ3ZILE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxzQkFBc0Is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Q0FBZ0I7O0lBQ2hCLDZDQUFtQjs7SUFDbkIsbURBQXVCOztJQUN2QiwwQ0FBZTs7SUFDZiw4Q0FBMEM7O0lBQzFDLDhDQUF5Qjs7SUFDekIsa0RBQTBDOztJQUMxQyxpREFBc0I7O0lBQ3RCLG9EQUE4Qzs7SUFDOUMsbURBQTRDOztJQUM1Qyw4Q0FBa0I7O0lBQ2xCLGtEQUEwQjs7SUFDMUIsOENBQXlCOztJQUN6QixxREFBd0U7O0lBQ3hFLDhDQUFtQjs7SUFDbkIsaURBQXNDOztJQUN0QyxnREFBbUQ7O0lBQ25ELCtDQUFtQjs7SUFDbkIsZ0RBQW9COztJQUNwQixnREFBb0I7O0lBa0NwQiwwQ0FFQzs7SUFPRCwyREFFQzs7SUFpR0Qsb0RBQStCOztJQUUvQiwwQ0F3REM7O0lBRUQsNkNBOEJDOzs7OztJQUVELDJEQUtDOztJQUlELDJDQTZGQzs7SUFPRCxrREFtQkM7O0lBRUQsNkNBcURDOztJQUVELCtDQXVCQzs7SUFFRCwyQ0FLQzs7SUFFRCwwQ0FBc0I7O0lBa0J0QiwrQ0FLQzs7SUFFRCw0Q0FJQzs7Ozs7SUE5ZFcsc0NBQXVCOztJQUFFLDBDQUF3Qjs7Ozs7SUFDM0QsMENBQWdDOzs7OztJQUFFLGtEQUFzQzs7Ozs7SUFDeEUsNkRBQTREOzs7OztJQUM1RCwwQ0FBeUM7Ozs7O0lBQUUsOENBQWtDOzs7OztJQUM3RSx5Q0FBd0I7Ozs7O0lBQUUsOENBQTJCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlybWF0aW9uRGlhbG9nU2VydmljZSB9IGZyb20gJy4vLi4vY29uZmlybWF0aW9uLWRpYWxvZy9jb25maXJtYXRpb24tZGlhbG9nLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi8uLi9zZXJ2aWNlcy9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgRm9ybUdyb3VwLCBGb3JtQ29udHJvbCwgRm9ybUJ1aWxkZXIsIFZhbGlkYXRvcnMsIENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLy4uLy4uL3NlcnZpY2VzL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSVJlcXVlc3QsIEVGaWVsZHNUeXBlLCBJRGF0ZVByb3BlcnRpZXMsIElGaWVsZHNCYXNlUHJvcGVydGllcywgSURyb3Bkb3duUHJvcGVydGllcywgRU1ldGhvZCwgRUFjdGlvbiwgSUNoZWNrYm94UHJvcGVydGllcywgSUZvcm1VcGRhdGVFdmVudEZvcm1hdCwgSUNvZGVMb29rdXBQcm9wZXJ0aWVzIH0gZnJvbSAnLi8uLi8uLi9tb2RlbHMvc3RhcnR1cC9jb25maWd1cmF0aW9uLm1vZGVsJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBmb3J3YXJkUmVmLCBBZnRlclZpZXdJbml0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IE1hdFBhZ2luYXRvciwgTWF0VGFibGVEYXRhU291cmNlLCBNYXREaWFsb2csIE1BVF9ESUFMT0dfREFUQSwgTWF0U29ydCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsJztcclxuaW1wb3J0IHsgYW5pbWF0ZSwgc3RhdGUsIHN0eWxlLCB0cmFuc2l0aW9uLCB0cmlnZ2VyIH0gZnJvbSAnQGFuZ3VsYXIvYW5pbWF0aW9ucyc7XHJcbmltcG9ydCB7IENydWRUYWJsZVNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9jcnVkLXRhYmxlL2NydWQtdGFibGUuc2VydmljZSc7XHJcbmltcG9ydCB7IExpc3QgfSBmcm9tICdpbW11dGFibGUnO1xyXG5pbXBvcnQgeyBiYXNlQ29kZXNQYXRoLCBTZXJ2aWNlUmVxdWVzdCwgYmFzZUdyaWRTdGF0ZVBhdGgsIGJhc2VSZXNvdXJjZVBhdGggfSBmcm9tICcuLy4uLy4uL3NlcnZpY2UtcmVzb3VyY2UuY29uc3RhbnQnO1xyXG5pbXBvcnQgeyBIdHRwUGFyYW1zIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBFTG9va3VwVHlwZSwgTW9kZSwgR3JpZE1vZGUsIENvZGUgfSBmcm9tICcuLy4uLy4uL21vZGVscy9sb29rdXAvbG9va3VwJztcclxuaW1wb3J0IHsgQ3J1ZEdyaWRIZWxwZXIgfSBmcm9tICcuLy4uLy4uL2hlbHBlcnMvY3J1ZC1ncmlkL2NydWQtZ3JpZC1oZWxwZXInO1xyXG5pbXBvcnQgeyBIZWxwZXIgfSBmcm9tICcuLy4uLy4uL2hlbHBlcnMvZGF0ZS9oZWxwZXInO1xyXG5cclxuY29uc3QgUmVzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VUXHJcbn07XHJcblxyXG5jb25zdCBHcmlkU3RhdGVSZXF1ZXN0OiBJUmVxdWVzdCA9IHtcclxuICB1cmw6ICcnLFxyXG4gIG1ldGhvZHR5cGU6IEVNZXRob2QuR0VULFxyXG4gIHBhcmFtczogbmV3IEh0dHBQYXJhbXMoKS5zZXQoJ2dyaWRJZCcsICdjb2RlbG9va3VwdGV4dDEnKS5zZXQoJ3N0YXJ0JywgJzAnKVxyXG59O1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLWNydWQtdGFibGUnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9jcnVkLXRhYmxlLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9jcnVkLXRhYmxlLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbQ3J1ZFRhYmxlU2VydmljZSwge1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBBc3N1cmVDcnVkVGFibGVDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XSxcclxuICBhbmltYXRpb25zOiBbXHJcbiAgICB0cmlnZ2VyKCdkZXRhaWxFeHBhbmQnLCBbXHJcbiAgICAgIHN0YXRlKCdjb2xsYXBzZWQnLCBzdHlsZSh7IGhlaWdodDogJzBweCcsIG1pbkhlaWdodDogJzAnIH0pKSxcclxuICAgICAgc3RhdGUoJ2V4cGFuZGVkJywgc3R5bGUoeyBoZWlnaHQ6ICcqJyB9KSksXHJcbiAgICAgIHRyYW5zaXRpb24oJ2V4cGFuZGVkIDw9PiBjb2xsYXBzZWQnLCBhbmltYXRlKCcyMjVtcyBjdWJpYy1iZXppZXIoMC40LCAwLjAsIDAuMiwgMSknKSksXHJcbiAgICBdKSxcclxuICBdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgQXNzdXJlQ3J1ZFRhYmxlQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciwgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQElucHV0KCkgZGF0YTogYW55O1xyXG4gIEBJbnB1dCgpIGNvbHVtbnM6IGFueVxyXG4gIEBJbnB1dCgpIGVkaXRhYmxlQ29sdW1uczogTGlzdDxJRmllbGRzQmFzZVByb3BlcnRpZXM+O1xyXG4gIEBJbnB1dCgpIGRhdGVDb2x1bW5zOiBhbnk7XHJcbiAgQElucHV0KCkgcmVxdWlyZWRGaWVsZDogc3RyaW5nW107XHJcbiAgQElucHV0KCkgYWxsb3dwYWdpbmF0aW9uID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcGFnZVNpemVPcHRpb25zOiBbc3RyaW5nXTtcclxuICBASW5wdXQoKSBub3RpZmljYXRpb246IGFueTtcclxuICBASW5wdXQoKSBzZWFyY2hhYmxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG1heENoYXI6IG51bWJlcjtcclxuICBASW5wdXQoKSBzb3VyY2VSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBkZWxldGVSZXF1ZXN0OiBJUmVxdWVzdDtcclxuICBASW5wdXQoKSBlZGl0UmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgY3JlYXRlUmVxdWVzdDogSVJlcXVlc3Q7XHJcbiAgQElucHV0KCkgYWxsb3dzZXJ2ZXJTaWRlUmVxdWVzdCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzQWRkUmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBpc0VkaXRSZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlzRGVsZXRlUmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSB1bmlxdWVJZGVudGlmaWVyID0gJyc7XHJcbiAgQElucHV0KCkgcmVzb3VyY2U6IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH07XHJcbiAgQElucHV0KCkgZGF0YU5vZGVOYW1lOiBzdHJpbmc7XHJcblxyXG4gIC8vQ2hpbGQgdG8gUGFyZW50XHJcbiAgQE91dHB1dCgpIGFjdGlvbiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBjdXN0b21Db2x1bW5SZW5kZXJlciA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBmb3JtQ29udHJvbFVwZGF0ZXIgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgc3RhdGVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPENvZGU+KCk7XHJcbiAgXHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHN0YXRlKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuZGlzdHJpYnV0aW9uVmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzdGF0ZSh2YWx1ZSkge1xyXG4gICAgdGhpcy5kaXN0cmlidXRpb25WYWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy5zdGF0ZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIEBWaWV3Q2hpbGQoTWF0UGFnaW5hdG9yLCB7IHN0YXRpYzogZmFsc2UgfSkgcGFnaW5hdG9yOiBNYXRQYWdpbmF0b3I7XHJcbiAgQFZpZXdDaGlsZChNYXRTb3J0LCB7IHN0YXRpYzogZmFsc2UgfSkgc29ydDogTWF0U29ydDtcclxuICBcclxuICBwdWJsaWMgY3J1ZE9wZXJ0YWlvbkZvcm06IEZvcm1Hcm91cDtcclxuICBkaXNwbGF5ZWRDb2x1bW5zOiBzdHJpbmdbXSA9IG51bGw7XHJcbiAgZWRpdGFibGVGaWVsZHM6IExpc3Q8SUZpZWxkc0Jhc2VQcm9wZXJ0aWVzPiA9IExpc3QoKTtcclxuICBkYXRlRmllbGRzID0gW107XHJcbiAgcGFnaW5hdGlvbk9wdGlvbnMgPSBbXTtcclxuICBrOiBudW1iZXI7XHJcbiAgcm93RGF0YTogYW55O1xyXG4gIGlzU2VhcmNoYWJsZTogYm9vbGVhbjtcclxuICBzZWxlY3RlZFJvd0luZGV4OiBudW1iZXIgPSAtMTtcclxuICBtYXhDaGFyc0luQ29sdW1uOiBudW1iZXI7XHJcbiAgbWVzc2FnZTogc3RyaW5nO1xyXG4gIGlzRW5hYmxlZDogYm9vbGVhbjtcclxuICBleHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gIGxvYWRlZCA9IGZhbHNlO1xyXG4gIGRhdGFTb3VyY2UgPSBuZXcgTWF0VGFibGVEYXRhU291cmNlKG51bGwpO1xyXG4gIGZpZWxkc1R5cGUgPSBFRmllbGRzVHlwZTtcclxuICBnbG9iYWxSZXNvdXJjZTogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfTtcclxuICBpc1VuU2F2ZWREYXRhID0gZmFsc2U7XHJcbiAgZ3JpZFN0YXRlUmVxdWVzdDogSVJlcXVlc3QgPSBHcmlkU3RhdGVSZXF1ZXN0O1xyXG4gIHJlc291cmNlUmVxdWVzdDogSVJlcXVlc3QgPSBSZXNvdXJjZVJlcXVlc3Q7XHJcbiAgbG9va3VwTW9kZSA9IE1vZGU7XHJcbiAgR3JpZE1vZGVWYWx1ZXMgPSBHcmlkTW9kZTtcclxuICBsb29rdXBUeXBlID0gRUxvb2t1cFR5cGU7XHJcbiAgZGlzdHJpYnV0aW9uVmFsdWU6IENvZGUgPSB7IGlkOiAwLCBkZXNjOiAnJywgc2hvcnRDb2RlOiAnJywgdGFibGU6ICcnIH07XHJcbiAgaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gIG9iakRhdGFUb0VtaXQ6IElGb3JtVXBkYXRlRXZlbnRGb3JtYXQ7XHJcbiAgZmllbGRPcHRpb25zOiBMaXN0PElGaWVsZHNCYXNlUHJvcGVydGllcz4gPSBMaXN0KCk7XHJcbiAgdGFibGVIZWlnaHQ6c3RyaW5nO1xyXG4gIHNhdmVJY29uTmFtZTpzdHJpbmc7XHJcbiAgdW5pcXVlQ29sdW1uOnN0cmluZztcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBmYjogRm9ybUJ1aWxkZXIsIHB1YmxpYyBkaWFsb2c6IE1hdERpYWxvZyxcclxuICAgIHByaXZhdGUgaGVscGVyOiBDcnVkVGFibGVTZXJ2aWNlLCBwcml2YXRlIG1lc3NhZ2VTZXJ2aWNlOiBNZXNzYWdlU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlybWF0aW9uRGlhbG9nU2VydmljZTogQ29uZmlybWF0aW9uRGlhbG9nU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLCBwcml2YXRlIGNydWRIZWxwZXI6IENydWRHcmlkSGVscGVyLCBcclxuICAgIHByaXZhdGUgZWxSZWY6RWxlbWVudFJlZiwgcHJpdmF0ZSBkYXRlSGVscGVyIDogSGVscGVyKSB7XHJcblxyXG4gICAgbGV0IHVybCA9ICcnO1xyXG4gICAgbGV0IHNlcnZlciA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VHcmlkU3RhdGVQYXRoLnJlcGxhY2UoJ3tncmlkaWR9JywgJ2NvZGVsb29rdXB0ZXh0bmV3Jyk7XHJcbiAgICB0aGlzLmdyaWRTdGF0ZVJlcXVlc3QudXJsID0gdXJsO1xyXG5cclxuICAgIHVybCA9ICcnO1xyXG4gICAgc2VydmVyID0gdGhpcy5jb25maWcuZ2V0U2VydmVyKFNlcnZpY2VSZXF1ZXN0LlJFU09VUkNFU0VSVkVSLCB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlKTtcclxuICAgIHVybCA9IHNlcnZlciArICcvJyArIGJhc2VSZXNvdXJjZVBhdGgucmVwbGFjZSgne3BhZ2VpZH0nLCAnOTExMicpO1xyXG4gICAgdGhpcy5yZXNvdXJjZVJlcXVlc3QudXJsID0gdXJsO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzU2VhcmNoYWJsZSA9IHRoaXMuc2VhcmNoYWJsZTsgLy8gc2VhcmNoXHJcbiAgICB0aGlzLm1heENoYXJzSW5Db2x1bW4gPSB0aGlzLm1heENoYXI7IC8vIG1heGltdW0gY2hhcmF0Y3RlcnMgaW4gYSBjb2x1bW5cclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gW107XHJcbiAgICB0aGlzLmdsb2JhbFJlc291cmNlID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZTtcclxuICAgIHRoaXMuc2F2ZUljb25OYW1lID0gdGhpcy5jcmVhdGVSZXF1ZXN0ID8gJ3NhdmUnIDogJ2RvbmUnO1xyXG4gICAgdGhpcy51bmlxdWVDb2x1bW4gPSB0aGlzLnVuaXF1ZUlkZW50aWZpZXI7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2UucGFnaW5hdG9yID0gdGhpcy5wYWdpbmF0b3I7XHJcbiAgICB0aGlzLmRhdGFTb3VyY2Uuc29ydCA9IHRoaXMuc29ydDtcclxuICB9XHJcblxyXG4gIHJlbG9hZCA9ICgpID0+IHtcclxuICAgIHRoaXMuYmluZE9wdGlvbnMoKTtcclxuICB9XHJcblxyXG4gIC8vIFNlYXJjaFxyXG4gIGFwcGx5RmlsdGVyKGZpbHRlclZhbHVlOiBzdHJpbmcpIHtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5maWx0ZXIgPSBmaWx0ZXJWYWx1ZS50cmltKCkudG9Mb3dlckNhc2UoKTtcclxuICB9XHJcblxyXG4gIHNldERhdGFTb3VyY2VBdHRyaWJ1dGVzID0gKCkgPT4ge1xyXG4gICAgdGhpcy5kYXRhU291cmNlLnNvcnQgPSB0aGlzLnNvcnQ7XHJcbiAgfVxyXG5cclxuICBvcGVuRWRpdChyb3dEYXRhOiBhbnksIGk6IG51bWJlcikge1xyXG4gICAgdGhpcy5rID0gaTtcclxuICAgIHRoaXMuaGlnaGxpZ2h0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgY2xvc2VFZGl0KHJvd0RhdGE6IGFueSkge1xyXG4gICAgdGhpcy5rID0gLTE7XHJcbiAgICB0aGlzLnNlbGVjdGVkUm93SW5kZXggPSAtMTtcclxuICB9XHJcblxyXG4gIGZvcm1hdERhdGUoZGF0ZSkge1xyXG4gICAgdmFyIG1vbnRoTmFtZXMgPSBbXCJKYW51YXJ5XCIsIFwiRmVicnVhcnlcIiwgXCJNYXJjaFwiLCBcIkFwcmlsXCIsIFwiTWF5XCIsIFwiSnVuZVwiLCBcIkp1bHlcIiwgXCJBdWd1c3RcIiwgXCJTZXB0ZW1iZXJcIiwgXCJPY3RvYmVyXCIsIFwiTm92ZW1iZXJcIiwgXCJEZWNlbWJlclwiXTtcclxuICAgIHZhciBkYXkgPSBkYXRlLmdldERhdGUoKTtcclxuICAgIHZhciBtb250aEluZGV4ID0gZGF0ZS5nZXRNb250aCgpO1xyXG4gICAgdmFyIHllYXIgPSBkYXRlLmdldEZ1bGxZZWFyKCk7XHJcbiAgICByZXR1cm4geWVhciArICctJyArIFttb250aEluZGV4ICsgMV0gKyAnLScgKyBkYXk7XHJcbiAgfVxyXG5cclxuICBkb25lRWRpdChyb3dEYXRhOiBhbnkpIHtcclxuICAgIGZvciAobGV0IHByb3AgaW4gcm93RGF0YSkge1xyXG4gICAgICBpZiAocm93RGF0YVtwcm9wXSBpbnN0YW5jZW9mIERhdGUpIHtcclxuICAgICAgICByb3dEYXRhW3Byb3BdID0gdGhpcy5mb3JtYXREYXRlKHJvd0RhdGFbcHJvcF0pXHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJvd0RhdGFbXCJvcGVyYXRpb25cIl0gPSAndXBkYXRlZCc7XHJcbiAgICB0aGlzLmFjdGlvbi5lbWl0KHJvd0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgb3BlbkRpYWxvZyhyb3dEYXRhOiBhbnkpOiB2b2lkIHtcclxuXHJcbiAgICAvLyBjb25zdCBkaWFsb2dSZWYgPSB0aGlzLmRpYWxvZy5vcGVuKERpYWxvZ0NvbXBvbmVudCwge1xyXG4gICAgLy8gICB3aWR0aDogcm93RGF0YSA9PT0gJ2FkZCcgPyAnMzAwcHgnIDogJzI1MHB4JyxcclxuICAgIC8vICAgZGF0YTogcm93RGF0YSA9PT0gJ2FkZCcgPyB7ICdjb2x1bW5zJzogdGhpcy5jb2x1bW5zLCAnZGF0ZUZpZWxkcyc6IHRoaXMuZGF0ZUNvbHVtbnMgfSA6IHJvd0RhdGFcclxuICAgIC8vIH0pO1xyXG5cclxuICAgIC8vIGRpYWxvZ1JlZi5hZnRlckNsb3NlZCgpLnN1YnNjcmliZShyZXN1bHQgPT4ge1xyXG5cclxuICAgIC8vICAgaWYgKHJlc3VsdC5kYXRhICYmIHJlc3VsdC5kYXRhLm9wZXJhdGlvbiA9PT0gJ2RlbGV0ZWQnKSB7IC8vZG9uZURlbGV0ZVxyXG5cclxuICAgIC8vICAgICB0aGlzLmFjdGlvbi5lbWl0KHJlc3VsdC5kYXRhKTtcclxuICAgIC8vICAgICB0aGlzLnJlbW92ZUZyb21BcnJheShyZXN1bHQuZGF0YSlcclxuXHJcbiAgICAvLyAgICAgaWYgKHRoaXMubm90aWZpY2F0aW9uICYmIHRoaXMubm90aWZpY2F0aW9uLmxlbmd0aCA+IDApXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnModGhpcy5ub3RpZmljYXRpb25bMF0sIHRoaXMubm90aWZpY2F0aW9uWzFdKTtcclxuICAgIC8vICAgICBlbHNlXHJcbiAgICAvLyAgICAgICB0aGlzLlVJX25vdGlmaWNhdGlvbnMoJycsICdEZWxldGUgYWN0aW9uIGNvbXBsZXRlZCEnKTsvLyBkZWZhdWx0IGRlbGV0ZSBub3RpZmljYXRpb25cclxuICAgIC8vICAgfVxyXG5cclxuICAgIC8vICAgaWYgKHJlc3VsdC5kYXRhICYmIHJlc3VsdC5kYXRhLm9wZXJhdGlvbiA9PT0gJ2FkZGVkJykgeyAvL2RvbmVBZGRcclxuXHJcbiAgICAvLyAgICAgdGhpcy5hY3Rpb24uZW1pdChyZXN1bHQuZGF0YSk7XHJcblxyXG4gICAgLy8gICAgIGlmICh0aGlzLm5vdGlmaWNhdGlvbiAmJiB0aGlzLm5vdGlmaWNhdGlvbi5sZW5ndGggPiAwKVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKHRoaXMubm90aWZpY2F0aW9uWzBdLCB0aGlzLm5vdGlmaWNhdGlvblsxXSk7XHJcbiAgICAvLyAgICAgZWxzZVxyXG4gICAgLy8gICAgICAgdGhpcy5VSV9ub3RpZmljYXRpb25zKCcnLCAnQWRkIGFjdGlvbiBjb21wbGV0ZWQhJyk7Ly8gZGVmYXVsdCBhZGQgbm90aWZpY2F0aW9uXHJcbiAgICAvLyAgIH1cclxuICAgIC8vIH0pO1xyXG4gIH1cclxuXHJcbiAgcmVtb3ZlRnJvbUFycmF5KGVsZW1lbnRUb0JlRGVsZXRlZDogc3RyaW5nKSB7XHJcbiAgICBjb25zdCBpbmRleDogbnVtYmVyID0gdGhpcy5kYXRhLmluZGV4T2YoZWxlbWVudFRvQmVEZWxldGVkKTtcclxuICAgIGlmIChpbmRleCAhPT0gLTEpIHtcclxuICAgICAgdGhpcy5kYXRhLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gdGhpcy5kYXRhO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLy8gSGlnaGxpZ2h0IHJvdyBvbiBlZGl0IGNsaWNrXHJcbiAgaGlnaGxpZ2h0KHJvdykge1xyXG4gICAgdGhpcy5zZWxlY3RlZFJvd0luZGV4ID0gcm93LmlkO1xyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNwbGF5ZWRDb2x1bW5zID0gdGhpcy5jb2x1bW5zO1xyXG4gICAgdGhpcy5lZGl0YWJsZUZpZWxkcyA9IHRoaXMuZWRpdGFibGVDb2x1bW5zO1xyXG4gICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgaWYgKHRoaXMuc291cmNlUmVxdWVzdCkge1xyXG4gICAgICB0aGlzLmdldERhdGEoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZGF0YSA9IHZhbDtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4udGhpcy5kYXRhXTtcclxuICAgICAgdGhpcy5wYWdpbmF0aW9uT3B0aW9ucyA9IHRoaXMucGFnZVNpemVPcHRpb25zOyAvLyBwYWdlIHNpemUgb3B0aW9uc1xyXG4gICAgICB0aGlzLmxvYWRlZCA9IHRydWU7XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5maWVsZE9wdGlvbnMgPSB0aGlzLmVkaXRhYmxlQ29sdW1ucy5tYXAob2JqID0+ICh7Li4ub2JqfSkpO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHsgfVxyXG5cclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9XHJcblxyXG4gIGFkZFJvdyA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLmlzQWRkUmVxdWlyZWQpIHtcclxuICAgICAgXHJcbiAgICAgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gICAgICBpZiAoT2JqZWN0LmtleXModGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5jb250cm9scykubGVuZ3RoKSB7XHJcbiAgICAgICAgcmV0dXJuO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBsZXQgY3J1ZEZvcm1Nb2RlbCA9IHt9O1xyXG4gICAgICBjcnVkRm9ybU1vZGVsW3RoaXMudW5pcXVlSWRlbnRpZmllcl0gPSBcIlwiO1xyXG4gICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9uJyAmJiBjb2wudmlzaWJsZSAhPSBmYWxzZSkge1xyXG4gICAgICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpID09PSB0aGlzLnVuaXF1ZUlkZW50aWZpZXIudG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgICAgICBjcnVkRm9ybU1vZGVsW2NvbC52YWx1ZVByb3BlcnR5XSA9IDA7XHJcbiAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKDAsXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFtjb2wubmFtZV0gPSAnJztcclxuICAgICAgICAgICAgaWYgKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICAgICAgY3J1ZEZvcm1Nb2RlbFsoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLnZpZXdWYWx1ZV0gPSAnJztcclxuICAgICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLm9wdGlvbnMubGVuZ3RoIDwgMSA/ICcnIDogIChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcykub3B0aW9uc1swXS52YWx1ZSxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgICAgXHJcbiAgICAgICAgICAgICAgaWYoKGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzKS5pc0FwcGx5Q2hhbmdlRXZlbnQpe1xyXG4gICAgICAgICAgICAgICAgY29uc3QgY29udHJvbCA9IGNvbCBhcyBJRHJvcGRvd25Qcm9wZXJ0aWVzO1xyXG4gICAgICAgICAgICAgICAgY29uc3QgZm9ybUNvbnRyb2xVcGRhdGVyID0gdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXI7XHJcbiAgICAgICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmdldChjb2wubmFtZSkudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoZGF0YSkgPT4ge1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgICAgICAgICAgICAgICBmb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5DSEFOR0UsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgZGF0YSA6IGRhdGEsIGNvbnRyb2w6IGNvbnRyb2wsIGZvcm0gOiB0aGlzLmNydWRPcGVydGFpb25Gb3JtIH0pO1xyXG4gICAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgICAgfVxyXG5cclxuICAgICAgICAgICAgfWVsc2UgaWYoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuY2hlY2tib3gpe1xyXG4gICAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKChjb2wgYXMgSUNoZWNrYm94UHJvcGVydGllcykuY2hlY2tlZCxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgIH1lbHNlIGlmKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNvZGVMb29rdXApe1xyXG4gICAgICAgICAgICAgIGNydWRGb3JtTW9kZWxbY29sLm5hbWVdID0ge307XHJcbiAgICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2woY3J1ZEZvcm1Nb2RlbFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAgICAgKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCgnJyxcclxuICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLnJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0pO1xyXG4gICAgICBjb25zdCBkYXRhID0gdGhpcy5kYXRhU291cmNlLmRhdGE7XHJcbiAgICAgIGRhdGEudW5zaGlmdChjcnVkRm9ybU1vZGVsKTtcclxuXHJcbiAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gY3J1ZEZvcm1Nb2RlbDtcclxuICAgICAgdGhpcy5kYXRhU291cmNlLmRhdGEgPSBbLi4uZGF0YV07XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlRm9ybUhlaWdodCh0cnVlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICAgIH1cclxuICAgIHRoaXMuc2V0Rm9jdXMoKTtcclxuICB9XHJcbiAgXHJcbiAgZGVsZXRlUm93ID0gKHJvdykgPT4ge1xyXG4gICAgaWYodGhpcy5kZWxldGVSZXF1ZXN0KXtcclxuICAgICAgY29uc3Qgb3B0aW9ucyA9IHtcclxuICAgICAgICB0aXRsZTogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5kZWxldGVUaXRsZSxcclxuICAgICAgICBtZXNzYWdlOiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNvbmZpcm1EZWxldGVNc2csXHJcbiAgICAgICAgY2FuY2VsVGV4dDogdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5SZXNvdXJjZS5jYW5jZWxCdXR0b25UZXh0LFxyXG4gICAgICAgIGNvbmZpcm1UZXh0OiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlJlc291cmNlLmNvbmZpcm1UaXRsZVxyXG4gICAgICB9O1xyXG4gICAgICB0aGlzLmNvbmZpcm1hdGlvbkRpYWxvZ1NlcnZpY2UuY29uZmlybShvcHRpb25zKTtcclxuICAgICAgdGhpcy5jb25maXJtYXRpb25EaWFsb2dTZXJ2aWNlLmNvbmZpcm1lZCgpLnN1YnNjcmliZShjb25maXJtZWQgPT4ge1xyXG4gICAgICAgIGlmIChjb25maXJtZWQpIHtcclxuICAgICAgICAgIHRoaXMuaGVscGVyLmRlbGV0ZURhdGEodGhpcy5kZWxldGVSZXF1ZXN0LCB0aGlzLnVuaXF1ZUlkZW50aWZpZXIsIHJvdykuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgICBpZihyZXNwb25zZSA9PSB0cnVlKXtcclxuICAgICAgICAgICAgICB0aGlzLnJlbW92ZVJvd0Zyb21EYXRhU291cmNlKHJvdyk7XHJcbiAgICAgICAgICAgICAgdGhpcy5kYXRhID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgICAgICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgICAgICAgICB0aGlzLm1lc3NhZ2VTZXJ2aWNlLlN1Y2Nlc3ModGhpcy5yZXNvdXJjZS5kZWxldGVTdWNjZXNzKTtcclxuICAgICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihyZXNwb25zZSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgdGhpcy5yZW1vdmVSb3dGcm9tRGF0YVNvdXJjZShyb3cpO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZVRhYmxlSGVpZ2h0KHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGF0YVNvdXJjZS5kYXRhKTtcclxuICAgICAgLy8gQWZ0ZXIgRGVsZXRlIEV2ZW50IEVtaXR0ZXJcclxuICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdCh7YWN0aW9uIDogRUFjdGlvbi5ERUxFVEUsIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgZGF0YSA6IHJvd30pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSByZW1vdmVSb3dGcm9tRGF0YVNvdXJjZSA9IChyb3cpID0+IHtcclxuICAgIGNvbnN0IGluZGV4ID0gdGhpcy5kYXRhU291cmNlLmRhdGEuaW5kZXhPZihyb3cpO1xyXG4gICAgdGhpcy5kYXRhU291cmNlLmRhdGEuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YTtcclxuICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFdO1xyXG4gIH1cclxuXHJcbiAgb25DaGFuZ2UoZTpFdmVudCwgdmFsdWU6YW55KXsgIH1cclxuXHJcbiAgcm93c2F2ZSA9IChyb3cpID0+IHtcclxuICAgIGlmICh0aGlzLmNydWRPcGVydGFpb25Gb3JtLmludmFsaWQpIHtcclxuICAgICAgT2JqZWN0LnZhbHVlcyh0aGlzLmNydWRPcGVydGFpb25Gb3JtLmNvbnRyb2xzKS5mb3JFYWNoKGNvbnRyb2wgPT4ge1xyXG4gICAgICAgIGlmKGNvbnRyb2wuZXJyb3JzICYmIGNvbnRyb2wuZXJyb3JzLnJlcXVpcmVkKVxyXG4gICAgICAgICAgY29udHJvbC5tYXJrQXNUb3VjaGVkKCk7XHJcbiAgICAgIH0pO1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgICAvLyBCZWZvciBTYXZlIEV2ZW50IEVtaXR0ZXJcclxuICAgIGxldCBvYmpEYXRhVG9FbWl0IDogSUZvcm1VcGRhdGVFdmVudEZvcm1hdCAgPSB7XHJcbiAgICAgIGFjdGlvbiA6IEVBY3Rpb24uQkVGT1JFU0FWRSwgXHJcbiAgICAgIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgXHJcbiAgICAgIGRhdGEgOiB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmdldFJhd1ZhbHVlKCksIFxyXG4gICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOlwiXCJ9LFxyXG4gICAgICBmb3JtIDp0aGlzLmNydWRPcGVydGFpb25Gb3JtLFxyXG4gICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlQ29sdW1ucy5nZXQoMClcclxuICAgIH07IFxyXG5cclxuICAgIHRoaXMuZm9ybUNvbnRyb2xVcGRhdGVyLmVtaXQob2JqRGF0YVRvRW1pdCk7XHJcbiAgICBpZighb2JqRGF0YVRvRW1pdC5lcnJvci5pc0Vycm9yKXtcclxuICAgICAgaWYoIXRoaXMuaXNFZGl0Rm9ybSl7XHJcbiAgICAgICAgY29uc3QgbWluVW5pcXVlSWRlbnRpZmllciA9IE1hdGgubWluLmFwcGx5KG51bGwsIHRoaXMuZGF0YVNvdXJjZS5kYXRhLm1hcCgoZGF0YSk9PiBkYXRhW3RoaXMudW5pcXVlSWRlbnRpZmllcl0pKTtcclxuICAgICAgICBpZihtaW5VbmlxdWVJZGVudGlmaWVyIDwgMCl7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gbWluVW5pcXVlSWRlbnRpZmllciAtIDE7XHJcbiAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFt0aGlzLnVuaXF1ZUlkZW50aWZpZXJdID0gLTE7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICB0aGlzLmVkaXRhYmxlRmllbGRzLmZvckVhY2goKGNvbCkgPT4ge1xyXG4gICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPT0gJ2FjdGlvbicgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSAhPSB0aGlzLnVuaXF1ZUlkZW50aWZpZXIudG9Mb3dlckNhc2UoKSAmJiBjb2wudmlzaWJsZSAhPSBmYWxzZSkge1xyXG4gICAgICAgICAgbGV0IHJvdyA9IHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uZ2V0UmF3VmFsdWUoKTtcclxuICAgICAgICAgIGlmIChjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmRyb3Bkb3duKSB7XHJcbiAgICAgICAgICAgIGxldCBkcm9wZG93bkZpZWxkUHJvcCA9IChjb2wgYXMgSURyb3Bkb3duUHJvcGVydGllcyk7XHJcbiAgICAgICAgICAgIGxldCBmaWx0ZXJlZFJlY29yZCA9IChkcm9wZG93bkZpZWxkUHJvcC5vcHRpb25zIGFzIEFycmF5PHsgbGFiZWw6ICcnLCB2YWx1ZTogJycsIGljb25TcmM6ICcnIH0+KS5maWx0ZXIob3B0aW9uID0+IHsgcmV0dXJuIG9wdGlvbi52YWx1ZSA9PSByb3dbZHJvcGRvd25GaWVsZFByb3AubmFtZV0gfSk7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2Ryb3Bkb3duRmllbGRQcm9wLnZpZXdWYWx1ZV0gPSBmaWx0ZXJlZFJlY29yZC5sZW5ndGggPiAwID8gZmlsdGVyZWRSZWNvcmRbMF0ubGFiZWwgOiAnJztcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbZHJvcGRvd25GaWVsZFByb3AudmFsdWVQcm9wZXJ0eV0gPSByb3dbZHJvcGRvd25GaWVsZFByb3AudmFsdWVQcm9wZXJ0eV07XHJcbiAgICAgICAgICB9ZWxzZSBpZihjb2wuZmllbGRUeXBlID09IEVGaWVsZHNUeXBlLmNvZGVMb29rdXApe1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubGFiZWxdID0gcm93W2NvbC5uYW1lXS5zaG9ydENvZGUgKyBcIiBcIiArIHJvd1tjb2wubmFtZV0uZGVzYztcclxuICAgICAgICAgIH1lbHNlIGlmKGNvbC5maWVsZFR5cGUgPT0gRUZpZWxkc1R5cGUuZHhjRGF0ZSl7XHJcbiAgICAgICAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSA9IHRoaXMuZGF0ZUhlbHBlci5jb252ZXJ0RGF0ZVRvQ29udHJvbEZvcm1hdChyb3dbY29sLm5hbWVdLCAoY29sIGFzIElEYXRlUHJvcGVydGllcykuZm9ybWF0KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSByb3dbY29sLm5hbWVdO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICAgIFxyXG4gICAgICB0aGlzLmN1c3RvbUNvbHVtblJlbmRlcmVyLmVtaXQodGhpcy5leHBhbmRlZEVsZW1lbnQpO1xyXG4gICAgICBsZXQgc2VydmVyUmVxdWVzdDogSVJlcXVlc3QgPSB1bmRlZmluZWQ7XHJcbiAgICAgIGNvbnN0IGRhdGEgPSB0aGlzLmRhdGFTb3VyY2UuZGF0YTtcclxuICAgICAgaWYgKHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA+IC0xKSB7XHJcbiAgICAgICAgc2VydmVyUmVxdWVzdCA9IHRoaXMuZWRpdFJlcXVlc3Q7XHJcbiAgICAgICAgZGF0YVt0aGlzLnNlbGVjdGVkUm93SW5kZXhdID0gdGhpcy5leHBhbmRlZEVsZW1lbnQ7XHJcbiAgICAgIH1cclxuICAgICAgZWxzZSB7XHJcbiAgICAgICAgc2VydmVyUmVxdWVzdCA9IHRoaXMuY3JlYXRlUmVxdWVzdDtcclxuICAgICAgfVxyXG5cclxuICAgICAgaWYgKHNlcnZlclJlcXVlc3QgIT0gbnVsbCAmJiB0aGlzLmV4cGFuZGVkRWxlbWVudCkge1xyXG4gICAgICAgIGxldCBzZWxlY3RlZFJvd0luZGV4ID0gdGhpcy5zZWxlY3RlZFJvd0luZGV4OyBcclxuICAgICAgICB0aGlzLmhlbHBlci5zYXZlRGF0YShzZXJ2ZXJSZXF1ZXN0LCB0aGlzLmV4cGFuZGVkRWxlbWVudCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICAgICAgaWYgKHJlc3BvbnNlID09IHRydWUpIHtcclxuICAgICAgICAgICAgaWYgKHNlbGVjdGVkUm93SW5kZXggPiAtMSlcclxuICAgICAgICAgICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IGRhdGE7XHJcbiAgICAgICAgICAgIGVsc2UgdGhpcy5nZXREYXRhKCk7XHJcblxyXG4gICAgICAgICAgICBzZWxlY3RlZFJvd0luZGV4ID0gLTE7XHJcbiAgICAgICAgICAgIC8vIEFmdGVyIHNhdmUgRXZlbnQgRW1pdHRlclxyXG4gICAgICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHthY3Rpb24gOiBFQWN0aW9uLkFERCwgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVDb2x1bW5zLCBkYXRhIDogdGhpcy5leHBhbmRlZEVsZW1lbnR9KTtcclxuICAgICAgICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5TdWNjZXNzKHRoaXMucmVzb3VyY2Uuc2F2ZVN1Y2Nlc3MpO1xyXG4gICAgICAgICAgfWVsc2V7XHJcbiAgICAgICAgICAgIHRoaXMubWVzc2FnZVNlcnZpY2UuRXJyb3IocmVzcG9uc2UpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0pO1xyXG4gICAgICB9XHJcbiAgICAgIGVsc2Uge1xyXG4gICAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gZGF0YTtcclxuICAgICAgICAvLyBBZnRlciBzYXZlIEV2ZW50IEVtaXR0ZXJcclxuICAgICAgICB0aGlzLmZvcm1Db250cm9sVXBkYXRlci5lbWl0KHthY3Rpb24gOiBFQWN0aW9uLkFERCwgY29sdW1ucyA6IHRoaXMuZWRpdGFibGVDb2x1bW5zLCBkYXRhIDogdGhpcy5leHBhbmRlZEVsZW1lbnR9KTtcclxuICAgICAgICAvLyBGb3Igc2F2ZSBhbmQgY29udGludWUgZnV0dXJlIGltcGxlbWVudGF0aW9uXHJcbiAgICAgICAgLy90aGlzLmFkZFJvdygpO1xyXG4gICAgICB9XHJcbiAgICAgIC8vIGZvciBTYXZlXHJcbiAgICAgIHRoaXMuZXhwYW5kZWRFbGVtZW50ID0gbnVsbDtcclxuICAgICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKGRhdGEpO1xyXG4gICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgdGhpcy5tZXNzYWdlU2VydmljZS5FcnJvcihvYmpEYXRhVG9FbWl0LmVycm9yLm1zZyk7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gIH1cclxuXHJcbiAgLy8gVUkgdG9hc3Qgbm90aWZpY2F0aW9uc1xyXG4gIFVJX25vdGlmaWNhdGlvbnMoc3RhdHVzOiBzdHJpbmcsIG1lc3NhZ2U6IHN0cmluZykge1xyXG4gICAgdGhpcy5jbG9zZUVkaXQoJ1VJX25vdGlmaWNhdGlvbnMnKTtcclxuICB9XHJcblxyXG4gIGNsb3NlRXhwYW5kUm93ID0gKHJvdykgPT4ge1xyXG4gICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSBudWxsO1xyXG4gICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybSA9IHRoaXMuZmIuZ3JvdXAoe30pO1xyXG4gICAgaWYgKCF0aGlzLmlzRWRpdEZvcm0pIHtcclxuICAgICAgbGV0IGRhdGFEZWYgPSBbLi4udGhpcy5kYXRhU291cmNlLmRhdGFdO1xyXG4gICAgICBjb25zdCByb3dJZCA9IHJvd1t0aGlzLnVuaXF1ZUlkZW50aWZpZXJdO1xyXG4gICAgICBsZXQgaW5kZXggPSAtMTtcclxuICAgICAgZm9yIChsZXQgaSA9IDA7IGkgPCBkYXRhRGVmLmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgICAgaWYgKGRhdGFEZWZbaV1bdGhpcy51bmlxdWVJZGVudGlmaWVyXSA9PT0gcm93SWQpIHtcclxuICAgICAgICAgIGluZGV4ID0gaTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBkYXRhRGVmLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFEZWZdO1xyXG4gICAgfWVsc2V7XHJcbiAgICAgIHRoaXMuaXNFZGl0Rm9ybSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVGb3JtSGVpZ2h0KGZhbHNlLCB0aGlzLnRhYmxlSGVpZ2h0KTtcclxuICB9XHJcblxyXG4gIGV4cGFuZFJvdyA9IChpbmRleCwgcm93KSA9PiB7XHJcbiAgICBpZiAoT2JqZWN0LmtleXModGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5jb250cm9scykubGVuZ3RoKSB7XHJcbiAgICAgIGxldCBkYXRhRGVmID0gWy4uLnRoaXMuZGF0YVNvdXJjZS5kYXRhXTtcclxuICAgICAgZGF0YURlZi5zcGxpY2UoMCwgMSk7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLmRhdGFEZWZdO1xyXG4gICAgfVxyXG4gICAgdGhpcy5pc0VkaXRGb3JtID0gdHJ1ZTtcclxuICAgIHRoaXMuc2VsZWN0ZWRSb3dJbmRleCA9IHRoaXMuZGF0YVNvdXJjZS5maWx0ZXJlZERhdGEuaW5kZXhPZihyb3cpO1xyXG4gICAgdGhpcy5leHBhbmRlZEVsZW1lbnQgPSB0aGlzLmV4cGFuZGVkRWxlbWVudCA9PT0gcm93ID8gbnVsbCA6IHJvdztcclxuICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0gPSB0aGlzLmZiLmdyb3VwKHt9KTtcclxuICAgIGlmICghKHRoaXMuZXhwYW5kZWRFbGVtZW50ID09PSBudWxsKSkge1xyXG4gICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2wodGhpcy51bmlxdWVJZGVudGlmaWVyLCBuZXcgRm9ybUNvbnRyb2wocm93W3RoaXMudW5pcXVlSWRlbnRpZmllcl0pKTtcclxuXHJcbiAgICAgIHRoaXMuZWRpdGFibGVGaWVsZHMuZm9yRWFjaCgoY29sKSA9PiB7XHJcbiAgICAgICAgaWYgKGNvbCAmJiBjb2wubmFtZS50b0xvd2VyQ2FzZSgpICE9PSAnYWN0aW9uJyAgJiYgY29sLnZpc2libGUgIT0gZmFsc2UpIHtcclxuICAgICAgICAgIGlmIChjb2wgJiYgY29sLm5hbWUudG9Mb3dlckNhc2UoKSA9PT0gdGhpcy51bmlxdWVJZGVudGlmaWVyLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICAgICAgdGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLnZhbHVlUHJvcGVydHldID0gMDtcclxuICAgICAgICAgICAgdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5hZGRDb250cm9sKGNvbC5uYW1lLCBuZXcgRm9ybUNvbnRyb2wodGhpcy5leHBhbmRlZEVsZW1lbnRbY29sLm5hbWVdLFxyXG4gICAgICAgICAgICAgIChjb2wucmVxdWlyZWQgJiYgY29sLnJlcXVpcmVkID09IHRydWUpID8gVmFsaWRhdG9ycy5yZXF1aXJlZCA6IG51bGwpKTtcclxuICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgIGlmKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmNvZGVMb29rdXAgJiYgISh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gaW5zdGFuY2VvZiBPYmplY3QpKXtcclxuICAgICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB7IGlkOiBwYXJzZUludCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0pLCBzaG9ydENvZGU6IFwiXCIsIGRlc2M6IHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5sYWJlbF0sIGNvZGVUYWJsZTogXCJcIiwgcmVsYXRlZFNob3J0Q29kZTogXCJcIiB9IDtcclxuICAgICAgICAgICAgfWVsc2VcclxuICAgICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0gPSB0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV07XHJcblxyXG4gICAgICAgICAgICBpZiAoY29sLmZpZWxkVHlwZSA9PSB0aGlzLmZpZWxkc1R5cGUuZHJvcGRvd24pIHtcclxuICAgICAgICAgICAgICB0aGlzLmV4cGFuZGVkRWxlbWVudFsoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLnZpZXdWYWx1ZV0gPSB0aGlzLmV4cGFuZGVkRWxlbWVudFsoY29sIGFzIElEcm9wZG93blByb3BlcnRpZXMpLnZpZXdWYWx1ZV07XHJcbiAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIGlmKGNvbC5maWVsZFR5cGUgPT0gdGhpcy5maWVsZHNUeXBlLmR4Y0RhdGUpe1xyXG4gICAgICAgICAgICAgIGxldCBkYXRlID0gdGhpcy5kYXRlSGVscGVyLmNvbnZlcnREYXRlVG9Vc2VyRm9ybWF0KG5ldyBEYXRlKHRoaXMuZXhwYW5kZWRFbGVtZW50W2NvbC5uYW1lXSkpO1xyXG4gICAgICAgICAgICAgIHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0uYWRkQ29udHJvbChjb2wubmFtZSwgbmV3IEZvcm1Db250cm9sKGRhdGUsKGNvbC5yZXF1aXJlZCAmJiBjb2wucmVxdWlyZWQgPT0gdHJ1ZSkgPyBWYWxpZGF0b3JzLnJlcXVpcmVkIDogbnVsbCkpO1xyXG4gICAgICAgICAgICB9ZWxzZXtcclxuICAgICAgICAgICAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtLmFkZENvbnRyb2woY29sLm5hbWUsIG5ldyBGb3JtQ29udHJvbCh0aGlzLmV4cGFuZGVkRWxlbWVudFtjb2wubmFtZV0sXHJcbiAgICAgICAgICAgICAgICAoY29sLnJlcXVpcmVkICYmIGNvbC5yZXF1aXJlZCA9PSB0cnVlKSA/IFZhbGlkYXRvcnMucmVxdWlyZWQgOiBudWxsKSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pO1xyXG4gICAgICB0aGlzLnRhYmxlSGVpZ2h0ID0gdGhpcy5jcnVkSGVscGVyLmNhbGN1bGF0ZUZvcm1IZWlnaHQodHJ1ZSwgdGhpcy50YWJsZUhlaWdodCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKHRoaXMuY3J1ZE9wZXJ0YWlvbkZvcm0pO1xyXG4gICAgLy8gRWRpdCBFdmVudCBkaXNwYXRjaGVyXHJcbiAgICBsZXQgb2JqRGF0YVRvRW1pdCA6IElGb3JtVXBkYXRlRXZlbnRGb3JtYXQgID0ge1xyXG4gICAgICBhY3Rpb24gOiBFQWN0aW9uLkVESVQsIFxyXG4gICAgICBjb2x1bW5zIDogdGhpcy5lZGl0YWJsZUNvbHVtbnMsIFxyXG4gICAgICBkYXRhIDogdGhpcy5leHBhbmRlZEVsZW1lbnQsIFxyXG4gICAgICBlcnJvcjogeyBpc0Vycm9yOiBmYWxzZSwgbXNnOlwiXCJ9LFxyXG4gICAgICBmb3JtIDp0aGlzLmNydWRPcGVydGFpb25Gb3JtLFxyXG4gICAgICBjb250cm9sOiB0aGlzLmVkaXRhYmxlQ29sdW1ucy5nZXQoMClcclxuICAgIH07IFxyXG4gICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgIHRoaXMuc2V0Rm9jdXMoKTtcclxuICB9XHJcblxyXG4gIGJpbmRPcHRpb25zID0gKCkgPT4ge1xyXG4gICAgdGhpcy5kaXNwbGF5ZWRDb2x1bW5zID0gdGhpcy5jb2x1bW5zO1xyXG4gICAgLy90aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5lZGl0YWJsZUNvbHVtbnM7XHJcbiAgICB0aGlzLmVkaXRhYmxlRmllbGRzID0gdGhpcy5maWVsZE9wdGlvbnM7XHJcbiAgICB0aGlzLmNydWRPcGVydGFpb25Gb3JtID0gdGhpcy5mYi5ncm91cCh7fSk7XHJcblxyXG4gICAgaWYgKHRoaXMuc291cmNlUmVxdWVzdCkge1xyXG4gICAgICB0aGlzLmdldERhdGEoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuZGF0YVNvdXJjZS5kYXRhID0gWy4uLnRoaXMuZGF0YV07XHJcbiAgICAgIHRoaXMucGFnaW5hdGlvbk9wdGlvbnMgPSB0aGlzLnBhZ2VTaXplT3B0aW9uczsgLy8gcGFnZSBzaXplIG9wdGlvbnNcclxuICAgICAgdGhpcy5kYXRhU291cmNlLnBhZ2luYXRvciA9IHRoaXMucGFnaW5hdG9yOyAvLyBwYWdpbmF0aW9uXHJcbiAgICAgIHRoaXMubG9hZGVkID0gdHJ1ZTtcclxuICAgICAgdGhpcy50YWJsZUhlaWdodCA9IHRoaXMuY3J1ZEhlbHBlci5jYWxjdWxhdGVUYWJsZUhlaWdodCh0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLmRhdGFTb3VyY2UuZGF0YSk7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKHRoaXMuZGlzcGxheWVkQ29sdW1ucy5sZW5ndGggPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICAgIGlmICh0aGlzLmVkaXRhYmxlRmllbGRzLmNvdW50KCkgPT09IDApIHtcclxuICAgICAgLy8vLyBmdXR1cmUgSW1wbGVtZW50YXRpb25cclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldERhdGEgPSAoKSA9PiB7XHJcbiAgICB0aGlzLmhlbHBlci5nZXREYXRhKHRoaXMuc291cmNlUmVxdWVzdCkuc3Vic2NyaWJlKChyZXNwb25zZSkgPT4ge1xyXG4gICAgICB0aGlzLmRhdGFTb3VyY2UuZGF0YSA9IHJlc3BvbnNlLl9lbWJlZGRlZFt0aGlzLmRhdGFOb2RlTmFtZV07XHJcbiAgICAgIHRoaXMudGFibGVIZWlnaHQgPSB0aGlzLmNydWRIZWxwZXIuY2FsY3VsYXRlVGFibGVIZWlnaHQodGhpcy5kYXRhU291cmNlLmRhdGEpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXIgPSAoZGF0YSkgPT4geyB9XHJcblxyXG4gIHJlZ2lzdGVyRm9ybVZhbHVlQ2hhbmdlKGZvcm1Hcm91cDogRm9ybUdyb3VwKXtcclxuICAgIGlmKCF0aGlzLmNyZWF0ZVJlcXVlc3Qpe1xyXG4gICAgICBmb3JtR3JvdXAudmFsdWVDaGFuZ2VzLnN1YnNjcmliZSgoKSA9PiB7XHJcbiAgICAgICAgbGV0IG9iakRhdGFUb0VtaXQgOiBJRm9ybVVwZGF0ZUV2ZW50Rm9ybWF0ICA9IHtcclxuICAgICAgICAgIGFjdGlvbiA6IEVBY3Rpb24uRk9STURJUlRZLCBcclxuICAgICAgICAgIGNvbHVtbnMgOiB0aGlzLmVkaXRhYmxlQ29sdW1ucywgXHJcbiAgICAgICAgICBkYXRhIDogdGhpcy5jcnVkT3BlcnRhaW9uRm9ybS5nZXRSYXdWYWx1ZSgpLCBcclxuICAgICAgICAgIGVycm9yOiB7IGlzRXJyb3I6IGZhbHNlLCBtc2c6XCJcIn0sXHJcbiAgICAgICAgICBmb3JtIDp0aGlzLmNydWRPcGVydGFpb25Gb3JtLFxyXG4gICAgICAgICAgY29udHJvbDogdGhpcy5lZGl0YWJsZUNvbHVtbnMuZ2V0KDApXHJcbiAgICAgICAgfTsgXHJcbiAgICAgICAgdGhpcy5mb3JtQ29udHJvbFVwZGF0ZXIuZW1pdChvYmpEYXRhVG9FbWl0KTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBpc1RvU2hvd1JvdyA9IChpbmRleDogbnVtYmVyLCByb3c6IGFueSkgPT4ge1xyXG4gICAgaWYoIShyb3dbdGhpcy51bmlxdWVDb2x1bW5dKSl7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH1cclxuICAgIHJldHVybiB0cnVlO1xyXG4gIH1cclxuXHJcbiAgc2V0Rm9jdXMgPSAoKSA9PiB7XHJcbiAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgdGhpcy5lbFJlZi5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoJyNzYXZlQnRuJykuZm9jdXMoKTtcclxuICAgIH0sIDApO1xyXG4gIH1cclxuXHJcbn1cclxuIl19