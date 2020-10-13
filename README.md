
# Assure Claims Dev  ## 

### Access ### #

We can access or clone AssureClaimsDev repository via HTTPS or SSH url..

* HTTPS - Create Personal Access Token and copy in system for usage as github password. Your DXC global
shortname will be github username to connect with AssureClaimsDev repository via HTTPS path, git@github.dxc.com:insurance/AssureClaimsDev.git.
* SSH - Create [SSH key in local] (https://help.github.com/enterprise/2.6/user/articles/generating-a-new-ssh-key-and-adding-it-to-the-ssh-agent/) and add the same in github to connect with  Assure Claims Dev repository via SSH path, git@github.dxc.com:insurance/AssureClaimsDev.git


### Initial Setup ###

Clone the repository to your computer :

 
```

    $ git clone git@github.dxc.com:insurance/AssureClaimsDev.git
	
```


### Branching ###

You will initially be on the master branch, but we don't want any direct development there. All development work will be merged by feature branch and pull request will be assigned to Assure Claims lead. The new feature branch created for JIRA RMA-123 should have naming convention as 'feature/RMA-123'.


```
 
 Create a new feature branch, with name as per JIRA number,

	$ git pull
	$ git checkout -b feature/RMA-123

 If feature branch already exist, then use checkout to switch to that branch,

    $ git pull
	$ git checkout --track feature/RMA-123

```

(The checkout command can also be used in order to access a someone else branch or switching back to master branch)

### Coding ###

Once you have switched to appropriate branch, then you'll code like normal in your local. When you're done with your task, you'll need to commit and push.
   
```

    $ git status
    $ git add <path of changed files or --all>
    $ git commit -m "<commit message>"
    $ git push -u origin feature/RMA-1233
```

*"git status"* will show you what files have changed in order to determine what you need to include with the *"git add"* command. The *"commit message"* above should have JIRA number and minimum description like "RMA-123 invoice column added". Please also feel free to make frequent commits. If your task can be broken down into smaller sub-tasks, every time you complete a different task would be a good opportunity to commit, and any time you want to share you're work in progress, or if you're completed, you'll want to push. 

### Completed Task ###

Once you're ready to have your task/bug merged back in with the master branch, please submit a [pull request](https://www.atlassian.com/git/tutorials/making-a-pull-request/how-it-works) for your branch, and assign it to a reviewer / senior developer.

### Review and Merge ###

Once the review process has concluded, the pull request will be completed and the code will be merged back into master of AssureClaimsDev repository. At this point, please mark your task/bug resolved/completed, and once the next build is deployed, be prepared to assign the task/bug to the QA team.

### Contact/Issues ###

If you encounter any issues, please work with a senior developer to resolve them
