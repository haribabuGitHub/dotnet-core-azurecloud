import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ClearCheckSectionComponent } from './clear-check-section.component';

describe('ClearCheckSectionComponent', () => {
  let component: ClearCheckSectionComponent;
  let fixture: ComponentFixture<ClearCheckSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ClearCheckSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ClearCheckSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
