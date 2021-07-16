import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GlobalMessageSectionComponent } from './global-message-section.component';

describe('GlobalMessageSectionComponent', () => {
  let component: GlobalMessageSectionComponent;
  let fixture: ComponentFixture<GlobalMessageSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GlobalMessageSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GlobalMessageSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
