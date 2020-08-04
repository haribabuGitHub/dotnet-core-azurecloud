/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-upload/dxc-upload.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, EventEmitter } from "@angular/core";
var DxcUploadComponent = /** @class */ (function () {
    function DxcUploadComponent() {
        this.files = [];
        this.uploadedFiles = [];
        this.newFile = new EventEmitter();
    }
    /**
     * @return {?}
     */
    DxcUploadComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () { };
    /**
     * @return {?}
     */
    DxcUploadComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () { };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcUploadComponent.prototype.addFiles = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        var _this = this;
        /** @type {?} */
        var aux = this;
        Array.from($event).forEach((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            _this.getPreview(file);
        }));
    };
    /**
     * @param {?} file
     * @return {?}
     */
    DxcUploadComponent.prototype.getPreview = /**
     * @param {?} file
     * @return {?}
     */
    function (file) {
        var _this = this;
        /** @type {?} */
        var reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = (/**
         * @param {?} event
         * @return {?}
         */
        function (event) {
            if (!file.type.includes("image") || file.type.includes("image/svg")) {
                /** @type {?} */
                var fileToPush = {};
                fileToPush["status"] = "pending";
                fileToPush["fileData"] = file;
                fileToPush["image"] = null;
                _this.files.push(fileToPush);
            }
            else {
                /** @type {?} */
                var fileToPush = {};
                fileToPush["status"] = "pending";
                fileToPush["fileData"] = file;
                fileToPush["image"] = event.target["result"];
                _this.files.push(fileToPush);
            }
        });
    };
    /**
     * @return {?}
     */
    DxcUploadComponent.prototype.getFilesToUpload = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var aux = this;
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
            var fileInfo = {};
            fileInfo["name"] = file.fileData.name;
            fileInfo["format"] = file.fileData.type;
            fileInfo["image"] = file.image;
            fileInfo["removeFile"] = (/**
             * @return {?}
             */
            function () {
                /** @type {?} */
                var index = aux.files.indexOf(file, 0);
                if (index > -1) {
                    aux.files.splice(index, 1);
                }
            });
            return fileInfo;
        }));
    };
    /**
     * @return {?}
     */
    DxcUploadComponent.prototype.getUploadedFiles = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var aux = this;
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
            var fileInfo = {};
            fileInfo["name"] = file.fileData.name;
            fileInfo["format"] = file.fileData.type;
            fileInfo["status"] = file.status;
            fileInfo["errorMessage"] = file.errorMessage;
            return fileInfo;
        }));
    };
    /**
     * @return {?}
     */
    DxcUploadComponent.prototype.getSuccessfullyUploadedFiles = /**
     * @return {?}
     */
    function () {
        return this.files.filter((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            return file.status === "success";
        })).length;
    };
    /**
     * @return {?}
     */
    DxcUploadComponent.prototype.toUploadVisibility = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var pending = this.files.filter((/**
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
    };
    /**
     * @return {?}
     */
    DxcUploadComponent.prototype.uploadedVisibility = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var pending = this.files.filter((/**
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
    };
    /**
     * @return {?}
     */
    DxcUploadComponent.prototype.handleUpload = /**
     * @return {?}
     */
    function () {
        var _this = this;
        /** @type {?} */
        var aux = this;
        this.files.forEach((/**
         * @param {?} file
         * @return {?}
         */
        function (file) {
            if (file.status === "pending") {
                file.status = "processing";
                _this.uploadCallback(file)
                    .then((/**
                 * @return {?}
                 */
                function () {
                    file.status = "success";
                    aux.getUploadedFiles();
                }))
                    .catch((/**
                 * @param {?} err
                 * @return {?}
                 */
                function (err) {
                    file.status = "error";
                    file.errorMessage = err;
                    aux.getUploadedFiles();
                }))
                    .finally();
                _this.getUploadedFiles();
            }
        }));
    };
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
    return DxcUploadComponent;
}());
export { DxcUploadComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdXBsb2FkL2R4Yy11cGxvYWQuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBRUwsWUFBWSxFQUNiLE1BQU0sZUFBZSxDQUFDO0FBRXZCO0lBQUE7UUFNVSxVQUFLLEdBQUcsRUFBRSxDQUFDO1FBRWxCLGtCQUFhLEdBQUcsRUFBRSxDQUFDO1FBRXBCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO0lBMEhwQyxDQUFDOzs7O0lBdEhRLHFDQUFROzs7SUFBZixjQUFtQixDQUFDOzs7O0lBRWIsd0NBQVc7OztJQUFsQixjQUE0QixDQUFDOzs7OztJQUU3QixxQ0FBUTs7OztJQUFSLFVBQVMsTUFBTTtRQUFmLGlCQUtDOztZQUpPLEdBQUcsR0FBRyxJQUFJO1FBQ2hCLEtBQUssQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUMsT0FBTzs7OztRQUFDLFVBQUEsSUFBSTtZQUM3QixLQUFJLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQyxDQUFDO1FBQ3hCLENBQUMsRUFBQyxDQUFDO0lBQ0wsQ0FBQzs7Ozs7SUFFRCx1Q0FBVTs7OztJQUFWLFVBQVcsSUFBSTtRQUFmLGlCQWtCQzs7WUFqQk8sTUFBTSxHQUFHLElBQUksVUFBVSxFQUFFO1FBQy9CLE1BQU0sQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLENBQUM7UUFDM0IsTUFBTSxDQUFDLE1BQU07Ozs7UUFBRyxVQUFBLEtBQUs7WUFDbkIsSUFBSSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLE9BQU8sQ0FBQyxJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLFdBQVcsQ0FBQyxFQUFFOztvQkFDN0QsVUFBVSxHQUFHLEVBQUU7Z0JBQ3JCLFVBQVUsQ0FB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QkFDeEIsQ0FBQyxFQUFDO3FCQUNELE9BQU8sRUFBRSxDQUFDO2dCQUNiLEtBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO2FBQ3pCO1FBQ0gsQ0FBQyxFQUFDLENBQUM7SUFDTCxDQUFDOztnQkFuSUYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxZQUFZO29CQUN0Qixrb0JBQTBDOztpQkFFM0M7OztpQ0FRRSxLQUFLOztJQXdIUix5QkFBQztDQUFBLEFBcElELElBb0lDO1NBL0hZLGtCQUFrQjs7Ozs7O0lBQzdCLG1DQUFtQjs7SUFFbEIsMkNBQW1COztJQUVwQixxQ0FBa0M7O0lBRWxDLDRDQUF5QyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBFdmVudEVtaXR0ZXJcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXVwbG9hZFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXVwbG9hZC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtdXBsb2FkLmNvbXBvbmVudC5zY3NzXCJdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNVcGxvYWRDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIHByaXZhdGUgZmlsZXMgPSBbXTtcclxuXHJcbiAgIHVwbG9hZGVkRmlsZXMgPSBbXTtcclxuXHJcbiAgbmV3RmlsZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdXBsb2FkQ2FsbGJhY2s6IEZ1bmN0aW9uO1xyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7fVxyXG5cclxuICBhZGRGaWxlcygkZXZlbnQpIHtcclxuICAgIGNvbnN0IGF1eCA9IHRoaXM7XHJcbiAgICBBcnJheS5mcm9tKCRldmVudCkuZm9yRWFjaChmaWxlID0+IHtcclxuICAgICAgdGhpcy5nZXRQcmV2aWV3KGZpbGUpO1xyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRQcmV2aWV3KGZpbGUpIHtcclxuICAgIGNvbnN0IHJlYWRlciA9IG5ldyBGaWxlUmVhZGVyKCk7XHJcbiAgICByZWFkZXIucmVhZEFzRGF0YVVSTChmaWxlKTtcclxuICAgIHJlYWRlci5vbmxvYWQgPSBldmVudCA9PiB7XHJcbiAgICAgIGlmICghZmlsZS50eXBlLmluY2x1ZGVzKFwiaW1hZ2VcIikgfHwgZmlsZS50eXBlLmluY2x1ZGVzKFwiaW1hZ2Uvc3ZnXCIpKSB7XHJcbiAgICAgICAgY29uc3QgZmlsZVRvUHVzaCA9IHt9O1xyXG4gICAgICAgIGZpbGVUb1B1c2hbXCJzdGF0dXNcIl0gPSBcInBlbmRpbmdcIjtcclxuICAgICAgICBmaWxlVG9QdXNoW1wiZmlsZURhdGFcIl0gPSBmaWxlO1xyXG4gICAgICAgIGZpbGVUb1B1c2hbXCJpbWFnZVwiXSA9IG51bGw7XHJcbiAgICAgICAgdGhpcy5maWxlcy5wdXNoKGZpbGVUb1B1c2gpO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIGNvbnN0IGZpbGVUb1B1c2ggPSB7fTtcclxuICAgICAgICBmaWxlVG9QdXNoW1wic3RhdHVzXCJdID0gXCJwZW5kaW5nXCI7XHJcbiAgICAgICAgZmlsZVRvUHVzaFtcImZpbGVEYXRhXCJdID0gZmlsZTtcclxuICAgICAgICBmaWxlVG9QdXNoW1wiaW1hZ2VcIl0gPSBldmVudC50YXJnZXRbXCJyZXN1bHRcIl07XHJcbiAgICAgICAgdGhpcy5maWxlcy5wdXNoKGZpbGVUb1B1c2gpO1xyXG4gICAgICB9XHJcbiAgICB9O1xyXG4gIH1cclxuXHJcbiAgZ2V0RmlsZXNUb1VwbG9hZCgpIHtcclxuICAgIGNvbnN0IGF1eCA9IHRoaXM7XHJcbiAgICByZXR1cm4gdGhpcy5maWxlc1xyXG4gICAgICAuZmlsdGVyKGZ1bmN0aW9uKGZpbGUpIHtcclxuICAgICAgICByZXR1cm4gZmlsZS5zdGF0dXMgPT09IFwicGVuZGluZ1wiO1xyXG4gICAgICB9KVxyXG4gICAgICAubWFwKGZ1bmN0aW9uKGZpbGUpIHtcclxuICAgICAgICBjb25zdCBmaWxlSW5mbyA9IHt9O1xyXG4gICAgICAgIGZpbGVJbmZvW1wibmFtZVwiXSA9IGZpbGUuZmlsZURhdGEubmFtZTtcclxuICAgICAgICBmaWxlSW5mb1tcImZvcm1hdFwiXSA9IGZpbGUuZmlsZURhdGEudHlwZTtcclxuICAgICAgICBmaWxlSW5mb1tcImltYWdlXCJdID0gZmlsZS5pbWFnZTtcclxuICAgICAgICBmaWxlSW5mb1tcInJlbW92ZUZpbGVcIl0gPSBmdW5jdGlvbigpIHtcclxuICAgICAgICAgIGNvbnN0IGluZGV4ID0gYXV4LmZpbGVzLmluZGV4T2YoZmlsZSwgMCk7XHJcbiAgICAgICAgICBpZiAoaW5kZXggPiAtMSkge1xyXG4gICAgICAgICAgICBhdXguZmlsZXMuc3BsaWNlKGluZGV4LCAxKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9O1xyXG4gICAgICAgIHJldHVybiBmaWxlSW5mbztcclxuICAgICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRVcGxvYWRlZEZpbGVzKCkge1xyXG4gICAgY29uc3QgYXV4ID0gdGhpcztcclxuICAgIHRoaXMudXBsb2FkZWRGaWxlcyA9IHRoaXMuZmlsZXNcclxuICAgICAgLmZpbHRlcihmdW5jdGlvbihmaWxlKSB7XHJcbiAgICAgICAgcmV0dXJuIGZpbGUuc3RhdHVzICE9PSBcInBlbmRpbmdcIjtcclxuICAgICAgfSlcclxuICAgICAgLm1hcChmdW5jdGlvbihmaWxlKSB7XHJcbiAgICAgICAgY29uc3QgZmlsZUluZm8gPSB7fTtcclxuICAgICAgICBmaWxlSW5mb1tcIm5hbWVcIl0gPSBmaWxlLmZpbGVEYXRhLm5hbWU7XHJcbiAgICAgICAgZmlsZUluZm9bXCJmb3JtYXRcIl0gPSBmaWxlLmZpbGVEYXRhLnR5cGU7XHJcbiAgICAgICAgZmlsZUluZm9bXCJzdGF0dXNcIl0gPSBmaWxlLnN0YXR1cztcclxuICAgICAgICBmaWxlSW5mb1tcImVycm9yTWVzc2FnZVwiXSA9IGZpbGUuZXJyb3JNZXNzYWdlO1xyXG4gICAgICAgIHJldHVybiBmaWxlSW5mbztcclxuICAgICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRTdWNjZXNzZnVsbHlVcGxvYWRlZEZpbGVzKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuZmlsZXMuZmlsdGVyKGZ1bmN0aW9uKGZpbGUpIHtcclxuICAgICAgcmV0dXJuIGZpbGUuc3RhdHVzID09PSBcInN1Y2Nlc3NcIjtcclxuICAgIH0pLmxlbmd0aDtcclxuICB9XHJcblxyXG4gIHRvVXBsb2FkVmlzaWJpbGl0eSgpIHtcclxuICAgIGNvbnN0IHBlbmRpbmcgPSB0aGlzLmZpbGVzLmZpbHRlcihmdW5jdGlvbihmaWxlKSB7XHJcbiAgICAgIHJldHVybiBmaWxlLnN0YXR1cyA9PT0gXCJwZW5kaW5nXCI7XHJcbiAgICB9KTtcclxuXHJcbiAgICBpZiAocGVuZGluZy5sZW5ndGggPT09IDApIHtcclxuICAgICAgcmV0dXJuIHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICB1cGxvYWRlZFZpc2liaWxpdHkoKSB7XHJcbiAgICBjb25zdCBwZW5kaW5nID0gdGhpcy5maWxlcy5maWx0ZXIoZnVuY3Rpb24oZmlsZSkge1xyXG4gICAgICByZXR1cm4gZmlsZS5zdGF0dXMgIT09IFwicGVuZGluZ1wiO1xyXG4gICAgfSk7XHJcblxyXG4gICAgaWYgKHBlbmRpbmcubGVuZ3RoID09PSAwKSB7XHJcbiAgICAgIHJldHVybiBmYWxzZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiB0cnVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgaGFuZGxlVXBsb2FkKCkge1xyXG4gICAgY29uc3QgYXV4ID0gdGhpcztcclxuICAgIHRoaXMuZmlsZXMuZm9yRWFjaChmaWxlID0+IHtcclxuICAgICAgaWYgKGZpbGUuc3RhdHVzID09PSBcInBlbmRpbmdcIikge1xyXG4gICAgICAgIGZpbGUuc3RhdHVzID0gXCJwcm9jZXNzaW5nXCI7XHJcbiAgICAgICAgdGhpcy51cGxvYWRDYWxsYmFjayhmaWxlKVxyXG4gICAgICAgICAgLnRoZW4oKCkgPT4ge1xyXG4gICAgICAgICAgICBmaWxlLnN0YXR1cyA9IFwic3VjY2Vzc1wiO1xyXG4gICAgICAgICAgICBhdXguZ2V0VXBsb2FkZWRGaWxlcygpXHJcbiAgICAgICAgICB9KVxyXG4gICAgICAgICAgLmNhdGNoKGVyciA9PiB7XHJcbiAgICAgICAgICAgIGZpbGUuc3RhdHVzID0gXCJlcnJvclwiO1xyXG4gICAgICAgICAgICBmaWxlLmVycm9yTWVzc2FnZSA9IGVycjtcclxuICAgICAgICAgICAgYXV4LmdldFVwbG9hZGVkRmlsZXMoKVxyXG4gICAgICAgICAgfSlcclxuICAgICAgICAgIC5maW5hbGx5KCk7XHJcbiAgICAgICAgdGhpcy5nZXRVcGxvYWRlZEZpbGVzKCk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxufVxyXG4iXX0=