import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { TaskManagerSectionComponent } from './task-manager-section.component';

describe('TaskManagerSectionComponent', () => {
  let component: TaskManagerSectionComponent;
  let fixture: ComponentFixture<TaskManagerSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ TaskManagerSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(TaskManagerSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
