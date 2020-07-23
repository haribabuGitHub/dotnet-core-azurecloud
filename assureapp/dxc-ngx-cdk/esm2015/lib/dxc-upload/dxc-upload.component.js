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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXVwbG9hZC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXVwbG9hZC9keGMtdXBsb2FkLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUVMLFlBQVksRUFDYixNQUFNLGVBQWUsQ0FBQztBQU92QixNQUFNLE9BQU8sa0JBQWtCO0lBTC9CO1FBTVUsVUFBSyxHQUFHLEVBQUUsQ0FBQztRQUVsQixrQkFBYSxHQUFHLEVBQUUsQ0FBQztRQUVwQixZQUFPLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztJQTBIcEMsQ0FBQzs7OztJQXRIUSxRQUFRLEtBQUksQ0FBQzs7OztJQUViLFdBQVcsS0FBVSxDQUFDOzs7OztJQUU3QixRQUFRLENBQUMsTUFBTTs7Y0FDUCxHQUFHLEdBQUcsSUFBSTtRQUNoQixLQUFLLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDLE9BQU87Ozs7UUFBQyxJQUFJLENBQUMsRUFBRTtZQUNoQyxJQUFJLENBQUMsVUFBVSxDQUFDLElBQUksQ0FBQyxDQUFDO1FBQ3hCLENBQUMsRUFBQyxDQUFDO0lBQ0wsQ0FBQzs7Ozs7SUFFRCxVQUFVLENBQUMsSUFBSTs7Y0FDUCxNQUFNLEdBQUcsSUFBSSxVQUFVLEVBQUU7UUFDL0IsTUFBTSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsQ0FBQztRQUMzQixNQUFNLENBQUMsTUFBTTs7OztRQUFHLEtBQUssQ0FBQyxFQUFFO1lBQ3RCLElBQUksQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLFFBQVEsQ0FBQyxPQUFPLENBQUMsSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLFFBQVEsQ0FBQyxXQUFXLENBQUMsRUFBRTs7c0JBQzdELFVBQVUsR0FBRyxFQUFFO2dCQUNyQixVQUFVLENBQUMsUUFBUSxDQUFDLEdBQUcsU0FBUyxDQUFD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QUFDO2FBQ3pCO1FBQ0gsQ0FBQyxFQUFDLENBQUM7SUFDTCxDQUFDOzs7WUFuSUYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxZQUFZO2dCQUN0Qixrb0JBQTBDOzthQUUzQzs7OzZCQVFFLEtBQUs7Ozs7Ozs7SUFOTixtQ0FBbUI7O0lBRWxCLDJDQUFtQjs7SUFFcEIscUNBQWtDOztJQUVsQyw0Q0FBeUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPbkNoYW5nZXMsXHJcbiAgRXZlbnRFbWl0dGVyXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy11cGxvYWRcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy11cGxvYWQuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXVwbG9hZC5jb21wb25lbnQuc2Nzc1wiXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVXBsb2FkQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBwcml2YXRlIGZpbGVzID0gW107XHJcblxyXG4gICB1cGxvYWRlZEZpbGVzID0gW107XHJcblxyXG4gIG5ld0ZpbGUgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHVwbG9hZENhbGxiYWNrOiBGdW5jdGlvbjtcclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge31cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKCk6IHZvaWQge31cclxuXHJcbiAgYWRkRmlsZXMoJGV2ZW50KSB7XHJcbiAgICBjb25zdCBhdXggPSB0aGlzO1xyXG4gICAgQXJyYXkuZnJvbSgkZXZlbnQpLmZvckVhY2goZmlsZSA9PiB7XHJcbiAgICAgIHRoaXMuZ2V0UHJldmlldyhmaWxlKTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ2V0UHJldmlldyhmaWxlKSB7XHJcbiAgICBjb25zdCByZWFkZXIgPSBuZXcgRmlsZVJlYWRlcigpO1xyXG4gICAgcmVhZGVyLnJlYWRBc0RhdGFVUkwoZmlsZSk7XHJcbiAgICByZWFkZXIub25sb2FkID0gZXZlbnQgPT4ge1xyXG4gICAgICBpZiAoIWZpbGUudHlwZS5pbmNsdWRlcyhcImltYWdlXCIpIHx8IGZpbGUudHlwZS5pbmNsdWRlcyhcImltYWdlL3N2Z1wiKSkge1xyXG4gICAgICAgIGNvbnN0IGZpbGVUb1B1c2ggPSB7fTtcclxuICAgICAgICBmaWxlVG9QdXNoW1wic3RhdHVzXCJdID0gXCJwZW5kaW5nXCI7XHJcbiAgICAgICAgZmlsZVRvUHVzaFtcImZpbGVEYXRhXCJdID0gZmlsZTtcclxuICAgICAgICBmaWxlVG9QdXNoW1wiaW1hZ2VcIl0gPSBudWxsO1xyXG4gICAgICAgIHRoaXMuZmlsZXMucHVzaChmaWxlVG9QdXNoKTtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICBjb25zdCBmaWxlVG9QdXNoID0ge307XHJcbiAgICAgICAgZmlsZVRvUHVzaFtcInN0YXR1c1wiXSA9IFwicGVuZGluZ1wiO1xyXG4gICAgICAgIGZpbGVUb1B1c2hbXCJmaWxlRGF0YVwiXSA9IGZpbGU7XHJcbiAgICAgICAgZmlsZVRvUHVzaFtcImltYWdlXCJdID0gZXZlbnQudGFyZ2V0W1wicmVzdWx0XCJdO1xyXG4gICAgICAgIHRoaXMuZmlsZXMucHVzaChmaWxlVG9QdXNoKTtcclxuICAgICAgfVxyXG4gICAgfTtcclxuICB9XHJcblxyXG4gIGdldEZpbGVzVG9VcGxvYWQoKSB7XHJcbiAgICBjb25zdCBhdXggPSB0aGlzO1xyXG4gICAgcmV0dXJuIHRoaXMuZmlsZXNcclxuICAgICAgLmZpbHRlcihmdW5jdGlvbihmaWxlKSB7XHJcbiAgICAgICAgcmV0dXJuIGZpbGUuc3RhdHVzID09PSBcInBlbmRpbmdcIjtcclxuICAgICAgfSlcclxuICAgICAgLm1hcChmdW5jdGlvbihmaWxlKSB7XHJcbiAgICAgICAgY29uc3QgZmlsZUluZm8gPSB7fTtcclxuICAgICAgICBmaWxlSW5mb1tcIm5hbWVcIl0gPSBmaWxlLmZpbGVEYXRhLm5hbWU7XHJcbiAgICAgICAgZmlsZUluZm9bXCJmb3JtYXRcIl0gPSBmaWxlLmZpbGVEYXRhLnR5cGU7XHJcbiAgICAgICAgZmlsZUluZm9bXCJpbWFnZVwiXSA9IGZpbGUuaW1hZ2U7XHJcbiAgICAgICAgZmlsZUluZm9bXCJyZW1vdmVGaWxlXCJdID0gZnVuY3Rpb24oKSB7XHJcbiAgICAgICAgICBjb25zdCBpbmRleCA9IGF1eC5maWxlcy5pbmRleE9mKGZpbGUsIDApO1xyXG4gICAgICAgICAgaWYgKGluZGV4ID4gLTEpIHtcclxuICAgICAgICAgICAgYXV4LmZpbGVzLnNwbGljZShpbmRleCwgMSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfTtcclxuICAgICAgICByZXR1cm4gZmlsZUluZm87XHJcbiAgICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ2V0VXBsb2FkZWRGaWxlcygpIHtcclxuICAgIGNvbnN0IGF1eCA9IHRoaXM7XHJcbiAgICB0aGlzLnVwbG9hZGVkRmlsZXMgPSB0aGlzLmZpbGVzXHJcbiAgICAgIC5maWx0ZXIoZnVuY3Rpb24oZmlsZSkge1xyXG4gICAgICAgIHJldHVybiBmaWxlLnN0YXR1cyAhPT0gXCJwZW5kaW5nXCI7XHJcbiAgICAgIH0pXHJcbiAgICAgIC5tYXAoZnVuY3Rpb24oZmlsZSkge1xyXG4gICAgICAgIGNvbnN0IGZpbGVJbmZvID0ge307XHJcbiAgICAgICAgZmlsZUluZm9bXCJuYW1lXCJdID0gZmlsZS5maWxlRGF0YS5uYW1lO1xyXG4gICAgICAgIGZpbGVJbmZvW1wiZm9ybWF0XCJdID0gZmlsZS5maWxlRGF0YS50eXBlO1xyXG4gICAgICAgIGZpbGVJbmZvW1wic3RhdHVzXCJdID0gZmlsZS5zdGF0dXM7XHJcbiAgICAgICAgZmlsZUluZm9bXCJlcnJvck1lc3NhZ2VcIl0gPSBmaWxlLmVycm9yTWVzc2FnZTtcclxuICAgICAgICByZXR1cm4gZmlsZUluZm87XHJcbiAgICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ2V0U3VjY2Vzc2Z1bGx5VXBsb2FkZWRGaWxlcygpIHtcclxuICAgIHJldHVybiB0aGlzLmZpbGVzLmZpbHRlcihmdW5jdGlvbihmaWxlKSB7XHJcbiAgICAgIHJldHVybiBmaWxlLnN0YXR1cyA9PT0gXCJzdWNjZXNzXCI7XHJcbiAgICB9KS5sZW5ndGg7XHJcbiAgfVxyXG5cclxuICB0b1VwbG9hZFZpc2liaWxpdHkoKSB7XHJcbiAgICBjb25zdCBwZW5kaW5nID0gdGhpcy5maWxlcy5maWx0ZXIoZnVuY3Rpb24oZmlsZSkge1xyXG4gICAgICByZXR1cm4gZmlsZS5zdGF0dXMgPT09IFwicGVuZGluZ1wiO1xyXG4gICAgfSk7XHJcblxyXG4gICAgaWYgKHBlbmRpbmcubGVuZ3RoID09PSAwKSB7XHJcbiAgICAgIHJldHVybiB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGZhbHNlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgdXBsb2FkZWRWaXNpYmlsaXR5KCkge1xyXG4gICAgY29uc3QgcGVuZGluZyA9IHRoaXMuZmlsZXMuZmlsdGVyKGZ1bmN0aW9uKGZpbGUpIHtcclxuICAgICAgcmV0dXJuIGZpbGUuc3RhdHVzICE9PSBcInBlbmRpbmdcIjtcclxuICAgIH0pO1xyXG5cclxuICAgIGlmIChwZW5kaW5nLmxlbmd0aCA9PT0gMCkge1xyXG4gICAgICByZXR1cm4gZmFsc2U7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gdHJ1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGhhbmRsZVVwbG9hZCgpIHtcclxuICAgIGNvbnN0IGF1eCA9IHRoaXM7XHJcbiAgICB0aGlzLmZpbGVzLmZvckVhY2goZmlsZSA9PiB7XHJcbiAgICAgIGlmIChmaWxlLnN0YXR1cyA9PT0gXCJwZW5kaW5nXCIpIHtcclxuICAgICAgICBmaWxlLnN0YXR1cyA9IFwicHJvY2Vzc2luZ1wiO1xyXG4gICAgICAgIHRoaXMudXBsb2FkQ2FsbGJhY2soZmlsZSlcclxuICAgICAgICAgIC50aGVuKCgpID0+IHtcclxuICAgICAgICAgICAgZmlsZS5zdGF0dXMgPSBcInN1Y2Nlc3NcIjtcclxuICAgICAgICAgICAgYXV4LmdldFVwbG9hZGVkRmlsZXMoKVxyXG4gICAgICAgICAgfSlcclxuICAgICAgICAgIC5jYXRjaChlcnIgPT4ge1xyXG4gICAgICAgICAgICBmaWxlLnN0YXR1cyA9IFwiZXJyb3JcIjtcclxuICAgICAgICAgICAgZmlsZS5lcnJvck1lc3NhZ2UgPSBlcnI7XHJcbiAgICAgICAgICAgIGF1eC5nZXRVcGxvYWRlZEZpbGVzKClcclxuICAgICAgICAgIH0pXHJcbiAgICAgICAgICAuZmluYWxseSgpO1xyXG4gICAgICAgIHRoaXMuZ2V0VXBsb2FkZWRGaWxlcygpO1xyXG4gICAgICB9XHJcbiAgICB9KTtcclxuICB9XHJcbn1cclxuIl19