import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EobSectionComponent } from './eob-section.component';

describe('EobSectionComponent', () => {
  let component: EobSectionComponent;
  let fixture: ComponentFixture<EobSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EobSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EobSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
