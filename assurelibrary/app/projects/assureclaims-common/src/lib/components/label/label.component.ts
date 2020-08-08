import { RequiredFormat } from './../../models/startup/configuration.model';
import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { Component, OnInit, Input, OnChanges, SimpleChanges, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'assureclaims-common-label',
  templateUrl: './label.component.html',
  styleUrls: ['./label.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LabelComponent implements OnInit, OnChanges {
  @Input() text = '';
  @Input() id: string;
  @Input() required = false;

  requiredFormat = RequiredFormat.STAR;
  requiredFormatList = RequiredFormat;

  constructor(private changeDetecorRef: ChangeDetectorRef, private configService: ConfigurationsetupService) {
    this.requiredFormat =  this.configService.configservice !== undefined ? this.configService.configservice.REQUIRED : 0;
  }

  ngOnInit() {
  }

  ngOnChanges(change: SimpleChanges) {
    if (change.text !== undefined
      && (change.text.currentValue !== change.text.previousValue)) {
      this.changeDetecorRef.markForCheck();
    }
  }
}
