import { ToastrService } from 'ngx-toastr';
export declare class MessageService {
    private toastr;
    constructor(toastr: ToastrService);
    Success(message: string, header?: string): void;
    Error(message: string, header?: string): void;
    Warning(message: string, header?: string): void;
    Info(message: string, header?: string): void;
    private Custom;
}
