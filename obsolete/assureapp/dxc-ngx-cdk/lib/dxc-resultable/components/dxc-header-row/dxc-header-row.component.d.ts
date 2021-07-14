import { SortService } from '../../services/sort.service';
export declare class DxcHeaderRowComponent {
    private sortService;
    columnName: string;
    isSortable: boolean;
    defaultSort: string;
    ascSort: string;
    descSort: string;
    state: string;
    parentClassName: any;
    constructor(sortService: SortService);
    ngAfterViewInit(): void;
    /** Set style for sort header */
    private setStyle;
    /** Paint icon for sorting depending on header state (up for asc, down for desc and default) */
    setSortIcon(): void;
}
