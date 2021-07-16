/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-upload.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, EventEmitter } from "@angular/core";
export class DxcUploadComponent {
    constructor() {
        this.files = [];
        this.uploadedFiles = [];
        this.newFile = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ngOnInit() { }
    /**
     * @return {?}
     */
    ngOnChanges() { }
    /**
     * @param {?} $event
     * @return {?}
     */
    addFiles($event) {
        /** @type {?} */
        const aux = this;
        Array.from($event).forEach((/**
         * @param {?} file
         * @return {?}
         */
        file => {
            this.getPreview(file);
        }));
    }
    /**
     * @param {?} file
     * @return {?}
     */
    getPreview(file) {
        /** @type {?} */
        const reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = (/**
         * @param {?} event
         * @return {?}
         */
        event => {
            if (!file.type.includes("image") || file.type.includes("image/svg")) {
                /** @type {?} */
                const fileToPush = {};
                fileToPush["status"] = "pending";
                fileToPush["fileData"] = file;
                fileToPush["image"] = null;
                this.files.push(fileToPush);
            }
            else {
                /** @type {?} */
                const fileToPush = {};
                fileToPush["status"] = "pending";
                fileToPush["fileData"] = file;
                fileToPush["image"] = event.target["result"];
                this.files.push(fileToPush);
            }
        });
    }
    /**
     * @return {?}
     */
    getFilesToUpload() {
        /** @type {?} */
        const aux = this;
        return this.files
            .filter((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            return file.status === "pending";
        }))
            .map((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            /** @type {?} */
            const fileInfo = {};
            fileInfo["name"] = file.fileData.name;
            fileInfo["format"] = file.fileData.type;
            fileInfo["image"] = file.image;
            fileInfo["removeFile"] = (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                const index = aux.files.indexOf(file, 0);
                if (index > -1) {
                    aux.files.splice(index, 1);
                }
            });
            return fileInfo;
        }));
    }
    /**
     * @return {?}
     */
    getUploadedFiles() {
        /** @type {?} */
        const aux = this;
        this.uploadedFiles = this.files
            .filter((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            return file.status !== "pending";
        }))
            .map((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            /** @type {?} */
            const fileInfo = {};
            fileInfo["name"] = file.fileData.name;
            fileInfo["format"] = file.fileData.type;
            fileInfo["status"] = file.status;
            fileInfo["errorMessage"] = file.errorMessage;
            return fileInfo;
        }));
    }
    /**
     * @return {?}
     */
    getSuccessfullyUploadedFiles() {
        return this.files.filter((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            return file.status === "success";
        })).length;
    }
    /**
     * @return {?}
     */
    toUploadVisibility() {
        /** @type {?} */
        const pending = this.files.filter((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            return file.status === "pending";
        }));
        if (pending.length === 0) {
            return true;
        }
        else {
            return false;
        }
    }
    /**
     * @return {?}
     */
    uploadedVisibility() {
        /** @type {?} */
        const pending = this.files.filter((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            return file.status !== "pending";
        }));
        if (pending.length === 0) {
            return false;
        }
        else {
            return true;
        }
    }
    /**
     * @return {?}
     */
    handleUpload() {
        /** @type {?} */
        const aux = this;
        this.files.forEach((/**
         * @param {?} file
         * @return {?}
         */
        file => {
            if (file.status === "pending") {
                file.status = "processing";
                this.uploadCallback(file)
                    .then((/**
                 * @return {?}
                 */
                () => {
                    file.status = "success";
                    aux.getUploadedFiles();
                }))
                    .catch((/**
                 * @param {?} err
                 * @return {?}
                 */
                err => {
                    file.status = "error";
                    file.errorMessage = err;
                    aux.getUploadedFiles();
                }))
                    .finally();
                this.getUploadedFiles();
            }
        }));
    }
}
DxcUploadComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-upload",
                template: "<dxc-transactions\r\n  *ngIf=\"uploadedVisibility()\"\r\n  [successfulCount]=\"getSuccessfullyUploadedFiles()\"\r\n  [filesSummary]=\"uploadedFiles\"\r\n></dxc-transactions>\r\n<dxc-drag-and-drop\r\n  *ngIf=\"toUploadVisibility()\"\r\n  [summaryVisible]=\"uploadedVisibility()\"\r\n  (onAddFile)=\"addFiles($event)\"\r\n></dxc-drag-and-drop>\r\n<dxc-files-to-upload\r\n  data-testid=\"filesToUpload\"\r\n  *ngIf=\"!toUploadVisibility()\"\r\n  [summaryVisible]=\"uploadedVisibility()\"\r\n  [filesToUpload]=\"getFilesToUpload()\"\r\n  (onAddFile)=\"addFiles($event)\"\r\n  (upload)=\"handleUpload()\"\r\n></dxc-files-to-upload>\r\n",
                styles: [":host{box-shadow:0 3px 6px #00000029;width:100%;border-radius:4px;height:400px;display:flex}"]
            }] }
];
DxcUploadComponent.propDecorators = {
    uploadCallback: [{ type: Input }]
};
if (false) {
    /**
     * @type {?}
     * @private
     */
    DxcUploadComponent.prototype.files;
    /** @type {?} */
    DxcUploadComponent.prototype.uploadedFiles;
    /** @type {?} */
    DxcUploadComponent.prototype.newFile;
    /** @type {?} */
    DxcUploadComponent.prototype.uploadCallback;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy11cGxvYWQuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBRUwsWUFBWSxFQUNiLE1BQU0sZUFBZSxDQUFDO0FBT3ZCLE1BQU0sT0FBTyxrQkFBa0I7SUFML0I7UUFNVSxVQUFLLEdBQUcsRUFBRSxDQUFDO1FBRWxCLGtCQUFhLEdBQUcsRUFBRSxDQUFDO1FBRXBCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO0lBMEhwQyxDQUFDOzs7O0lBdEhRLFFBQVEsS0FBSSxDQUFDOzs7O0lBRWIsV0FBVyxLQUFVLENBQUM7Ozs7O0lBRTdCLFFBQVEsQ0FBQyxNQUFNOztjQUNQLEdBQUcsR0FBRyxJQUFJO1FBQ2hCLEtBQUssQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUMsT0FBTzs7OztRQUFDLElBQUksQ0FBQyxFQUFFO1lBQ2hDLElBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLENBQUM7UUFDeEIsQ0FBQyxFQUFDLENBQUM7SUFDTCxDQUFDOzs7OztJQUVELFVBQVUsQ0FBQyxJQUFJOztjQUNQLE1BQU0sR0FBRyxJQUFJLFVBQVUsRUFBRTtRQUMvQixNQUFNLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxDQUFDO1FBQzNCLE1BQU0sQ0FBQyxNQUFNOzs7O1FBQUcsS0FBSyxDQUFDLEVBQUU7WUFDdEIsSUFBSSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLE9BQU8sQ0FBQyxJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLFdBQVcsQ0FBQyxFQUFFOztzQkFDN0QsVUFBVSxHQUFHLEVBQUU7Z0JBQ3JCLFVBQVUsQ0FBQyxRQUFRLENBQUMsR0FBRyxTQUFTLENBQUM7Z0JBQ2pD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ekI7UUFDSCxDQUFDLEVBQUMsQ0FBQztJQUNMLENBQUM7OztZQW5JRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLFlBQVk7Z0JBQ3RCLGtvQkFBMEM7O2FBRTNDOzs7NkJBUUUsS0FBSzs7Ozs7OztJQU5OLG1DQUFtQjs7SUFFbEIsMkNBQW1COztJQUVwQixxQ0FBa0M7O0lBRWxDLDRDQUF5QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBFdmVudEVtaXR0ZXJcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXVwbG9hZFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXVwbG9hZC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtdXBsb2FkLmNvbXBvbmVudC5zY3NzXCJdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNVcGxvYWRDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIHByaXZhdGUgZmlsZXMgPSBbXTtcclxuXHJcbiAgIHVwbG9hZGVkRmlsZXMgPSBbXTtcclxuXHJcbiAgbmV3RmlsZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdXBsb2FkQ2FsbGJhY2s6IEZ1bmN0aW9uO1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7fVxyXG5cclxuICBhZGRGaWxlcygkZXZlbnQpIHtcclxuICAgIGNvbnN0IGF1eCA9IHRoaXM7XHJcbiAgICBBcnJheS5mcm9tKCRldmVudCkuZm9yRWFjaChmaWxlID0+IHtcclxuICAgICAgdGhpcy5nZXRQcmV2aWV3KGZpbGUpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRQcmV2aWV3KGZpbGUpIHtcclxuICAgIGNvbnN0IHJlYWRlciA9IG5ldyBGaWxlUmVhZGVyKCk7XHJcbiAgICByZWFkZXIucmVhZEFzRGF0YVVSTChmaWxlKTtcclxuICAgIHJlYWRlci5vbmxvYWQgPSBldmVudCA9PiB7XHJcbiAgICAgIGlmICghZmlsZS50eXBlLmluY2x1ZGVzKFwiaW1hZ2VcIikgfHwgZmlsZS50eXBlLmluY2x1ZGVzKFwiaW1hZ2Uvc3ZnXCIpKSB7XHJcbiAgICAgICAgY29uc3QgZmlsZVRvUHVzaCA9IHt9O1xyXG4gICAgICAgIGZpbGVUb1B1c2hbXCJzdGF0dXNcIl0gPSBcInBlbmRpbmdcIjtcclxuICAgICAgICBmaWxlVG9QdXNoW1wiZmlsZURhdGFcIl0gPSBmaWxlO1xyXG4gICAgICAgIGZpbGVUb1B1c2hbXCJpbWFnZVwiXSA9IG51bGw7XHJcbiAgICAgICAgdGhpcy5maWxlcy5wdXNoKGZpbGVUb1B1c2gpO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIGNvbnN0IGZpbGVUb1B1c2ggPSB7fTtcclxuICAgICAgICBmaWxlVG9QdXNoW1wic3RhdHVzXCJdID0gXCJwZW5kaW5nXCI7XHJcbiAgICAgICAgZmlsZVRvUHVzaFtcImZpbGVEYXRhXCJdID0gZmlsZTtcclxuICAgICAgICBmaWxlVG9QdXNoW1wiaW1hZ2VcIl0gPSBldmVudC50YXJnZXRbXCJyZXN1bHRcIl07XHJcbiAgICAgICAgdGhpcy5maWxlcy5wdXNoKGZpbGVUb1B1c2gpO1xyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgZ2V0RmlsZXNUb1VwbG9hZCgpIHtcclxuICAgIGNvbnN0IGF1eCA9IHRoaXM7XHJcbiAgICByZXR1cm4gdGhpcy5maWxlc1xyXG4gICAgICAuZmlsdGVyKGZ1bmN0aW9uKGZpbGUpIHtcclxuICAgICAgICByZXR1cm4gZmlsZS5zdGF0dXMgPT09IFwicGVuZGluZ1wiO1xyXG4gICAgICB9KVxyXG4gICAgICAubWFwKGZ1bmN0aW9uKGZpbGUpIHtcclxuICAgICAgICBjb25zdCBmaWxlSW5mbyA9IHt9O1xyXG4gICAgICAgIGZpbGVJbmZvW1wibmFtZVwiXSA9IGZpbGUuZmlsZURhdGEubmFtZTtcclxuICAgICAgICBmaWxlSW5mb1tcImZvcm1hdFwiXSA9IGZpbGUuZmlsZURhdGEudHlwZTtcclxuICAgICAgICBmaWxlSW5mb1tcImltYWdlXCJdID0gZmlsZS5pbWFnZTtcclxuICAgICAgICBmaWxlSW5mb1tcInJlbW92ZUZpbGVcIl0gPSBmdW5jdGlvbigpIHtcclxuICAgICAgICAgIGNvbnN0IGluZGV4ID0gYXV4LmZpbGVzLmluZGV4T2YoZmlsZSwgMCk7XHJcbiAgICAgICAgICBpZiAoaW5kZXggPiAtMSkge1xyXG4gICAgICAgICAgICBhdXguZmlsZXMuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9O1xyXG4gICAgICAgIHJldHVybiBmaWxlSW5mbztcclxuICAgICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRVcGxvYWRlZEZpbGVzKCkge1xyXG4gICAgY29uc3QgYXV4ID0gdGhpcztcclxuICAgIHRoaXMudXBsb2FkZWRGaWxlcyA9IHRoaXMuZmlsZXNcclxuICAgICAgLmZpbHRlcihmdW5jdGlvbihmaWxlKSB7XHJcbiAgICAgICAgcmV0dXJuIGZpbGUuc3RhdHVzICE9PSBcInBlbmRpbmdcIjtcclxuICAgICAgfSlcclxuICAgICAgLm1hcChmdW5jdGlvbihmaWxlKSB7XHJcbiAgICAgICAgY29uc3QgZmlsZUluZm8gPSB7fTtcclxuICAgICAgICBmaWxlSW5mb1tcIm5hbWVcIl0gPSBmaWxlLmZpbGVEYXRhLm5hbWU7XHJcbiAgICAgICAgZmlsZUluZm9bXCJmb3JtYXRcIl0gPSBmaWxlLmZpbGVEYXRhLnR5cGU7XHJcbiAgICAgICAgZmlsZUluZm9bXCJzdGF0dXNcIl0gPSBmaWxlLnN0YXR1cztcclxuICAgICAgICBmaWxlSW5mb1tcImVycm9yTWVzc2FnZVwiXSA9IGZpbGUuZXJyb3JNZXNzYWdlO1xyXG4gICAgICAgIHJldHVybiBmaWxlSW5mbztcclxuICAgICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRTdWNjZXNzZnVsbHlVcGxvYWRlZEZpbGVzKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuZmlsZXMuZmlsdGVyKGZ1bmN0aW9uKGZpbGUpIHtcclxuICAgICAgcmV0dXJuIGZpbGUuc3RhdHVzID09PSBcInN1Y2Nlc3NcIjtcclxuICAgIH0pLmxlbmd0aDtcclxuICB9XHJcblxyXG4gIHRvVXBsb2FkVmlzaWJpbGl0eSgpIHtcclxuICAgIGNvbnN0IHBlbmRpbmcgPSB0aGlzLmZpbGVzLmZpbHRlcihmdW5jdGlvbihmaWxlKSB7XHJcbiAgICAgIHJldHVybiBmaWxlLnN0YXR1cyA9PT0gXCJwZW5kaW5nXCI7XHJcbiAgICB9KTtcclxuXHJcbiAgICBpZiAocGVuZGluZy5sZW5ndGggPT09IDApIHtcclxuICAgICAgcmV0dXJuIHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICB1cGxvYWRlZFZpc2liaWxpdHkoKSB7XHJcbiAgICBjb25zdCBwZW5kaW5nID0gdGhpcy5maWxlcy5maWx0ZXIoZnVuY3Rpb24oZmlsZSkge1xyXG4gICAgICByZXR1cm4gZmlsZS5zdGF0dXMgIT09IFwicGVuZGluZ1wiO1xyXG4gICAgfSk7XHJcblxyXG4gICAgaWYgKHBlbmRpbmcubGVuZ3RoID09PSAwKSB7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiB0cnVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgaGFuZGxlVXBsb2FkKCkge1xyXG4gICAgY29uc3QgYXV4ID0gdGhpcztcclxuICAgIHRoaXMuZmlsZXMuZm9yRWFjaChmaWxlID0+IHtcclxuICAgICAgaWYgKGZpbGUuc3RhdHVzID09PSBcInBlbmRpbmdcIikge1xyXG4gICAgICAgIGZpbGUuc3RhdHVzID0gXCJwcm9jZXNzaW5nXCI7XHJcbiAgICAgICAgdGhpcy51cGxvYWRDYWxsYmFjayhmaWxlKVxyXG4gICAgICAgICAgLnRoZW4oKCkgPT4ge1xyXG4gICAgICAgICAgICBmaWxlLnN0YXR1cyA9IFwic3VjY2Vzc1wiO1xyXG4gICAgICAgICAgICBhdXguZ2V0VXBsb2FkZWRGaWxlcygpXHJcbiAgICAgICAgICB9KVxyXG4gICAgICAgICAgLmNhdGNoKGVyciA9PiB7XHJcbiAgICAgICAgICAgIGZpbGUuc3RhdHVzID0gXCJlcnJvclwiO1xyXG4gICAgICAgICAgICBmaWxlLmVycm9yTWVzc2FnZSA9IGVycjtcclxuICAgICAgICAgICAgYXV4LmdldFVwbG9hZGVkRmlsZXMoKVxyXG4gICAgICAgICAgfSlcclxuICAgICAgICAgIC5maW5hbGx5KCk7XHJcbiAgICAgICAgdGhpcy5nZXRVcGxvYWRlZEZpbGVzKCk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxufVxyXG4iXX0=