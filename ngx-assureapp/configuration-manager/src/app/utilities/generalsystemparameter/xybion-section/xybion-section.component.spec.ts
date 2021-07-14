import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { XybionSectionComponent } from './xybion-section.component';

describe('XybionSectionComponent', () => {
  let component: XybionSectionComponent;
  let fixture: ComponentFixture<XybionSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ XybionSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(XybionSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
