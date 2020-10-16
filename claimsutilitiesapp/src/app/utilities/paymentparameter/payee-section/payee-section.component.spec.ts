import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PayeeSectionComponent } from './payee-section.component';

describe('PayeeSectionComponent', () => {
  let component: PayeeSectionComponent;
  let fixture: ComponentFixture<PayeeSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PayeeSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PayeeSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
