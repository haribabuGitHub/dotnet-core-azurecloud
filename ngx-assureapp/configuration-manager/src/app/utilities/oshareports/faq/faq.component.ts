import {
  MessageService,
  ConfigurationsetupService,
  
} from '@dxc-technology/halstack-angular';
import {
  OshareportsService
} from './../helper.service'
import {
  FormGroup,
  FormBuilder,
  FormControl
} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router'
import {
  Component,
  OnInit
} from '@angular/core';

import {
  Subscription
} from 'rxjs';
import { take } from 'rxjs/operators';

@Component({
  selector: 'app-faq',
  templateUrl: './faq.component.html',
  styleUrls: ['./faq.component.scss'],
  providers: [OshareportsService]
})
export class FAQComponent implements OnInit {
  FAQForm: FormGroup;
  message: { [key: string]: string };
  resources: any;
  reportType: any;
  elem:any;
  ttback: string = 'back';
  resourceSubscription: Subscription;
  osharFaqPageId = 1007;

  constructor(private helper: OshareportsService, private route: ActivatedRoute, private router: Router, private config: ConfigurationsetupService, private fb: FormBuilder) {

    this.route.queryParamMap.subscribe((params) => {
      this.reportType = params.get('reportType');
      
    });
  }

  ngOnInit() {  
    this.FAQForm = this.fb.group({
      
    });

    this.resourceSubscription = this.helper.getResource(this.osharFaqPageId).pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
       this.message = {
         ttlback: this.resources.ttlback.description,
        
      }
    });
  }
  
  ngOnDestroy() {
    this.resourceSubscription.unsubscribe();
  }

  backScreen = () => {
	 if(this.reportType == 'oshaavailablereport')
	 {
		this.router.navigate(['utilities/' + 'oshaavailablereport']); 
	 }	
     else
	 {
		this.router.navigate(['utilities/' + 'oshareportqueue']);
	 }		 
   
  }

}
