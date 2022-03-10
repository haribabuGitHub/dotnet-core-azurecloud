import { BehaviorSubject } from "rxjs";
import { IEvent } from "src/app/shared/models/app-models";
import { TaskManagerHelperService } from "../helper.service";
import { BesSchedulerService } from "../services/bes-scheduler.service";
import { ClaimDeletionService } from "../services/claim-deletion.service";
import { MiscNecService } from "../services/misc-nec.service";
import {MessageService } from '@dxc-technology/halstack-angular';
export const ServiceProvider = new BehaviorSubject<IEvent>(null);

export class ServiceBuilder {
    constructor(private helper: TaskManagerHelperService,private messageService:MessageService){

    }
    public _taskName = new BehaviorSubject<string>('');
 
    public set taskName(value: string) {
        this._taskName.next(value);
        let serviceObject = null;
        switch (value.toLowerCase()) {
            case '1099-miscandnec':
                serviceObject = new MiscNecService(this.helper,this.messageService);
                break;
            case 'claimdeletiontool':
                serviceObject = new ClaimDeletionService();
                break;
                case 'besscheduler':
                serviceObject = new BesSchedulerService(this.helper);
                break;
        }
        ServiceProvider.next(serviceObject);
    }
}
