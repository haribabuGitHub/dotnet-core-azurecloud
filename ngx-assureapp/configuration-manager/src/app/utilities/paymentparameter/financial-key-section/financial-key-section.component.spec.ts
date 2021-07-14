import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { FinancialKeySectionComponent } from './financial-key-section.component';

describe('FinancialKeySectionComponent', () => {
  let component: FinancialKeySectionComponent;
  let fixture: ComponentFixture<FinancialKeySectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ FinancialKeySectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(FinancialKeySectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
