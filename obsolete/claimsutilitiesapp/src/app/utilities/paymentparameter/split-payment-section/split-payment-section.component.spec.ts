import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SplitPaymentSectionComponent } from './split-payment-section.component';

describe('SplitPaymentSectionComponent', () => {
  let component: SplitPaymentSectionComponent;
  let fixture: ComponentFixture<SplitPaymentSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SplitPaymentSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SplitPaymentSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
