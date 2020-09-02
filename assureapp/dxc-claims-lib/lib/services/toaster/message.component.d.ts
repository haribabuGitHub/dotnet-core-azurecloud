import { Toast, ToastrService, ToastPackage } from 'ngx-toastr';
export declare class MessageToast extends Toast {
    protected toastrService: ToastrService;
    toastPackage: ToastPackage;
    undoString: string;
    constructor(toastrService: ToastrService, toastPackage: ToastPackage);
    action(event: Event): boolean;
}
