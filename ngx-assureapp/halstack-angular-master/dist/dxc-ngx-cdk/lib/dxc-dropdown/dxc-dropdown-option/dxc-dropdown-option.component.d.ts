import { OnChanges } from "@angular/core";
import { DropdownService } from '../services/dropdown.service';
export declare class DxcDropdownOptionComponent implements OnChanges {
    private service;
    value: any;
    label: string;
    constructor(service: DropdownService);
    ngOnChanges(): void;
    selectedOption(): void;
}
